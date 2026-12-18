using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;

namespace CMM
{
    public class ActOneFormat
    {
        /*************************************************************************/
        public const int MasterTableID = 511;
        /*************************************************************************/

        /*************************************************************************/
        public int ActOneFormatID = 0;
        public string ActOneFormatName = "";
        public string DateAdded = "";
        public string AddedBy = "";
        public string DateRemoved = "";
        public string RemovedBy = "";

        //for field rendering
        public CMM.FieldDataRendering FieldDataRendering = null;

        /*************************************************************************/
        public ActOneFormat()
        {
        }
        public ActOneFormat(int actoneFormatID)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            string localFunction = "ActOneFormat(int)";
            try
            {

                data.StoredProcedure = "ActOneFormat_Process";
                data.AddParam("@Type", "actone-format-information");
                data.AddParam("@ActOneFormatID", actoneFormatID);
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
            string localFunction = "ActOneFormat.LoadRecord(" + function + ")";
            try
            {
                this.ActOneFormatID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "ActOneFormatID", localFunction));
                this.ActOneFormatName = DatabaseConnect.DataRowField(row, "ActOneFormatName", localFunction);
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
            CMM.Data.UpdateField(ActOneFormat.MasterTableID, fieldName, this.ActOneFormatID, fieldValue);
        }
        public static void Update(int actoneFormatID, string fieldName, object fieldValue, bool trackChanges = false)
        {
            ActOneFormat actoneFormat = new ActOneFormat(actoneFormatID);
            actoneFormat.Update(fieldName, fieldValue, trackChanges);
        }
        public string Add()
        {
            DatabaseConnect data = new DatabaseConnect();

            try
            {

                data.StoredProcedure = "ActOneFormat_Process";
                data.AddParam("@Type", "actone-format-add");
                data.AddParam("@ActOneFormatName", this.ActOneFormatName);
                data.AddParam("@UserName", Functions.CurrentUser());
                this.ActOneFormatID = data.NewID(true);
            }
            catch (Exception ex)
            {
                return CMM.JSON.jsonWrite(false, "There was a problem: " + ex.Message);
            }
            finally
            {
                data.Dispose();
            }

            return CMM.JSON.jsonWrite(true, this.ActOneFormatID.ToString());
        }
        public string Remove()
        {
            this.Update("DateRemoved", "getdate()");
            this.Update("RemovedBy", Functions.CurrentUser());
            return CMM.JSON.jsonWrite(true, this.ActOneFormatID.ToString());
        }
        public static string Remove(int actoneFormatID)
        {
            ActOneFormat actoneFormat = new ActOneFormat(actoneFormatID);
            return actoneFormat.Remove();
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
                fieldID = AdminField.GetFieldID(ActOneFormat.MasterTableID, fieldName, this.FieldDataRendering.AdminFieldList);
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
            string renderedValue = CMM.AdminField.GetRenderFieldValueDION(this, this.FieldDataRendering, this.ActOneFormatID, fieldID);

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
                return CMM.Links.ActOneFormat(this.ActOneFormatID, caption);
            }
            else
            {
                return CMM.Links.ActOneFormat(this.ActOneFormatID, this.ActOneFormatName);
            }
            
        }

        public static CMM.ActOneFormat Find(ActOneFormat[] formatList, int actOneFormatID)
        {
            CMM.ActOneFormat format = new ActOneFormat();
            format.ActOneFormatName = "N/A";

            for (int counter = 0; counter < formatList.Length; counter++)
            {
                CMM.ActOneFormat checkFormat = formatList[counter];
                if (checkFormat.ActOneFormatID == actOneFormatID)
                {
                    return checkFormat;
                }
            }

            return format;
        }

        public static ActOneFormat[] List()
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            ActOneFormat[] list = null;
            int counter = 0;
            string localFunction = "ActOneFormat.List()";

            try
            {

                data.StoredProcedure = "ActOneFormat_Process";
                data.AddParam("@Type", "actone-format-list");
                dt = data.GetData(true, localFunction);
                list = new ActOneFormat[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    list[counter] = new ActOneFormat();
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
        public static DropDownData[] DropDownList(ActOneFormat[] list = null, string headerText = "")
        {
            DropDownData[] dropDownList = null;
            int recordCounter = 0;
            if (list == null)
            {
                list = ActOneFormat.List();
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
                ActOneFormat actoneFormat = list[counter];
                dropDownList[recordCounter] = new DropDownData();
                dropDownList[recordCounter].DropDownValue = actoneFormat.ActOneFormatID.ToString();
                dropDownList[recordCounter].DropDownDescription = actoneFormat.ActOneFormatName;
                recordCounter++;
            }

            return dropDownList;

        }


        /*************************************************************************/
    }
}
