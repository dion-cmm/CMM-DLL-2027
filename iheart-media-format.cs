using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;

namespace CMM
{
    public class IHeartMediaFormat
    {
        /*************************************************************************/
        public const int MasterTableID = 510;
        /*************************************************************************/

        /*************************************************************************/
        public int IHeartMediaFormatID = 0;
        public string IHeartMediaFormatName = "";
        public string DateAdded = "";
        public string AddedBy = "";
        public string DateRemoved = "";
        public string RemovedBy = "";

        //for rendering 1.20.26
        public CMM.FieldDataRendering FieldDataRendering = null;

        /*************************************************************************/
        public IHeartMediaFormat()
        {
        }
        public IHeartMediaFormat(int iheartmediaFormatID)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            string localFunction = "IHeartMediaFormat(int)";
            try
            {

                data.StoredProcedure = "IHeartMediaFormat_Process";
                data.AddParam("@Type", "iheartmedia-format-information");
                data.AddParam("@IHeartMediaFormatID", iheartmediaFormatID);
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
            string localFunction = "IHeartMediaFormat.LoadRecord(" + function + ")";
            try
            {
                this.IHeartMediaFormatID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "IHeartMediaFormatID", localFunction));
                this.IHeartMediaFormatName = DatabaseConnect.DataRowField(row, "IHeartMediaFormatName", localFunction);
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
            CMM.Data.UpdateField(IHeartMediaFormat.MasterTableID, fieldName, this.IHeartMediaFormatID, fieldValue);
        }
        public static void Update(int iheartmediaFormatID, string fieldName, object fieldValue, bool trackChanges = false)
        {
            IHeartMediaFormat iheartmediaFormat = new IHeartMediaFormat(iheartmediaFormatID);
            iheartmediaFormat.Update(fieldName, fieldValue, trackChanges);
        }
        public string Add()
        {
            DatabaseConnect data = new DatabaseConnect();

            try
            {

                data.StoredProcedure = "IHeartMediaFormat_Process";
                data.AddParam("@Type", "iheartmedia-format-add");
                data.AddParam("@IHeartMediaFormatName", this.IHeartMediaFormatName);
                data.AddParam("@UserName", Functions.CurrentUser());
                this.IHeartMediaFormatID = data.NewID(true);
            }
            catch (Exception ex)
            {
                return CMM.JSON.jsonWrite(false, "There was a problem: " + ex.Message);
            }
            finally
            {
                data.Dispose();
            }

            return CMM.JSON.jsonWrite(true, this.IHeartMediaFormatID.ToString());
        }
        public string Remove()
        {
            this.Update("DateRemoved", "getdate()");
            this.Update("RemovedBy", Functions.CurrentUser());
            return CMM.JSON.jsonWrite(true, this.IHeartMediaFormatID.ToString());
        }
        public static string Remove(int iheartmediaFormatID)
        {
            IHeartMediaFormat iheartmediaFormat = new IHeartMediaFormat(iheartmediaFormatID);
            return iheartmediaFormat.Remove();
        }
        /*************************************************************************/

        /*************************************************************************/
        public string Link(string caption = "")
        {
            if (!string.IsNullOrEmpty(caption))
            {
                return CMM.Links.IHeartMediaFormat(this.IHeartMediaFormatID, caption);
            }
            else
            {
                return CMM.Links.IHeartMediaFormat(this.IHeartMediaFormatID, this.IHeartMediaFormatName);
            }
            
        }
        public static CMM.IHeartMediaFormat Find(IHeartMediaFormat[] iHeartMediaFormat, int iHeartMediaFormatID)
        {
            CMM.IHeartMediaFormat format = new IHeartMediaFormat();
            format.IHeartMediaFormatName = "N/A";

            for (int counter = 0; counter < iHeartMediaFormat.Length; counter++)
            {
                CMM.IHeartMediaFormat checkFormat = iHeartMediaFormat[counter];
                if (checkFormat.IHeartMediaFormatID == iHeartMediaFormatID)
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
                fieldID = AdminField.GetFieldID(CMM.IHeartMediaFormat.MasterTableID, fieldName, this.FieldDataRendering.AdminFieldList);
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
            string fieldValue = CMM.AdminField.GetRenderFieldValueDION(this, this.FieldDataRendering, this.IHeartMediaFormatID, fieldID);

            //***************************************************************
            // Return the value
            //***************************************************************
            return fieldValue;
        }
        #endregion
        //***************************************************************
        //***************************************************************
        public static IHeartMediaFormat[] List()
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            IHeartMediaFormat[] list = null;
            int counter = 0;
            string localFunction = "IHeartMediaFormat.List()";

            try
            {

                data.StoredProcedure = "IHeartMediaFormat_Process";
                data.AddParam("@Type", "iheartmedia-format-list");
                dt = data.GetData(true, localFunction);
                list = new IHeartMediaFormat[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    list[counter] = new IHeartMediaFormat();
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
        public static DropDownData[] DropDownList(IHeartMediaFormat[] list = null, string headerText = "")
        {
            DropDownData[] dropDownList = null;
            int recordCounter = 0;
            if (list == null)
            {
                list = IHeartMediaFormat.List();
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
                IHeartMediaFormat iheartmediaFormat = list[counter];
                dropDownList[recordCounter] = new DropDownData();
                dropDownList[recordCounter].DropDownValue = iheartmediaFormat.IHeartMediaFormatID.ToString();
                dropDownList[recordCounter].DropDownDescription = iheartmediaFormat.IHeartMediaFormatName;
                recordCounter++;
            }

            return dropDownList;

        }

        /*************************************************************************/
    }
}
