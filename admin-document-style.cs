using System;
using System.Data;
using System.Drawing;

namespace CMM
{
    public class AdminDocumentStyle
    {
        /*************************************************************************/
        public const int MasterTableID = 644;
        /*************************************************************************/

        /*************************************************************************/
        public int AdminDocumentStyleID = 0;
        public string AdminDocumentStyleName = "";
        public bool AllowWord = false;
        public bool AllowExcel = false;
        public int FontSize = 0;
        public bool FontBold = false;
        public bool FontItalics = false;
        public bool FontUnderline = false;
        public int TextAlignment = 0;
        public bool HasBorder = false;
        public int FillAdminColorID = 0;
        public int FontAdminColorID = 0;

        /*-------------------------------*/
        public string LastUsed = "";
        public int TimesUsed = 0;

        /*-------------------------------*/
        /* this is per report builder */
        /*-------------------------------*/
        public bool ReportUsed = false;

        /*-------------------------------*/
        public string DateAdded = "";
        public string AddedBy = "";
        public string DateRemoved = "";
        public string RemovedBy = "";

        //for rendering 1.20.26
        public CMM.FieldDataRendering FieldDataRendering = null;

        /*************************************************************************/

        /*************************************************************************/
        /* INITIALIZERS */
        /*************************************************************************/
        #region
        public AdminDocumentStyle()
        {
        }
        public AdminDocumentStyle(int adminDocumentStyleID)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            string localFunction = "AdminDocumentStyle(int)";
            try
            {
                data.StoredProcedure = "AdminDocumentStyle_Process";
                data.AddParam("@Type", "admin-document-style-information");
                data.AddParam("@AdminDocumentStyleID", adminDocumentStyleID);
                dt = data.GetData(true, localFunction);

                foreach (DataRow row in dt.Rows)
                {
                    this.LoadRecord(row);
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
        public AdminDocumentStyle(string adminDocumentStyleName)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            string localFunction = "AdminDocumentStyle(int)";

            try
            {

                data.StoredProcedure = "AdminDocumentStyle_Process";
                data.AddParam("@Type", "admin-document-style-information-by-name");
                data.AddParam("@AdminDocumentStyleName", adminDocumentStyleName);
                dt = data.GetData(true, localFunction);

                foreach (DataRow row in dt.Rows)
                {
                    this.LoadRecord(row);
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
       
        public void LoadRecord(DataRow row)
        {
            try
            {
                this.AdminDocumentStyleID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "AdminDocumentStyleID"));
                this.AdminDocumentStyleName = DatabaseConnect.DataRowField(row, "AdminDocumentStyleName");
                this.AllowWord = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "AllowWord"));
                this.AllowExcel = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "AllowExcel"));
                this.FontSize = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "FontSize"));
                this.FontBold = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "FontBold"));
                this.FontItalics = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "FontItalics"));
                this.HasBorder = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "HasBorder"));
                this.FontUnderline = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "FontUnderline"));
                this.TextAlignment = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "TextAlignment"));

                this.FillAdminColorID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "FillAdminColorID"));
                this.FontAdminColorID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "FontAdminColorID"));

                this.LastUsed = DatabaseConnect.DataRowField(row, "LastUsed");
                this.TimesUsed = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "TimesUsed"));

                this.DateAdded = DatabaseConnect.DataRowField(row, "DateAdded");
                this.AddedBy = DatabaseConnect.DataRowField(row, "AddedBy");
                this.DateRemoved = DatabaseConnect.DataRowField(row, "DateRemoved");
                this.RemovedBy = DatabaseConnect.DataRowField(row, "RemovedBy");
            }
            catch (Exception ex)
            {
                Log log = new Log("AdminDocumentStyle.LoadRecord", Functions.WebsiteRootLocation());
                log.AddNote("Error", ex.Message);
                log.sendEmail = true;
                log.ErrorLog();

            }
        }
        #endregion
        /*************************************************************************/

        /*************************************************************************/
        /* UPDATE/REMOVE/ADD */
        /*************************************************************************/
        #region
        public void Update(string fieldName, object fieldValue, bool trackChanges = false)
        {
            CMM.Data.UpdateField(AdminDocumentStyle.MasterTableID, fieldName, this.AdminDocumentStyleID, fieldValue);
        }
        public static void Update(int adminDocumentStyleID, string fieldName, object fieldValue, bool trackChanges = false)
        {
            AdminDocumentStyle record = new AdminDocumentStyle(adminDocumentStyleID);
            record.Update(fieldName, fieldValue, trackChanges);
        }
        public string Add()
        {
            DatabaseConnect data = new DatabaseConnect();

            if (string.IsNullOrEmpty(this.AdminDocumentStyleName))
            {
                return CMM.JSON.jsonWrite(false, "You need to enter a Style Name");
            }
            try
            {

                data.StoredProcedure = "AdminDocumentStyle_Process";
                data.AddParam("@Type", "admin-document-style-add");
                data.AddParam("@AdminDocumentStyleName", this.AdminDocumentStyleName);
                data.AddParam("@UserName", Functions.CurrentUser());
                this.AdminDocumentStyleID = data.NewID(true);
            }
            catch (Exception ex)
            {
                return CMM.JSON.jsonWrite(false, "There was a problem: " + ex.Message);
            }
            finally
            {
                data.Dispose();
            }

            if (this.AdminDocumentStyleID > 0)
            {                
                return CMM.JSON.jsonWrite(true, this.AdminDocumentStyleID.ToString());
            }
            else
            {
                return CMM.JSON.jsonWrite(false, "There was a problem Adding Style");
            }

        }
        public static string Remove(int adminDocumentStyleID)
        {
            CMM.AdminDocumentStyle record = new CMM.AdminDocumentStyle(adminDocumentStyleID);
            return record.Remove();
        }
        public string Remove()
        {
            DatabaseConnect data = new DatabaseConnect();

            if (this.AdminDocumentStyleID == 0)
            {
                return CMM.JSON.jsonWrite(false, "Can't remove this color");
            }

            this.Update("DateRemoved", "getdate()");
            this.Update("RemovedBy", Functions.CurrentUser());

            return CMM.JSON.jsonWrite(true, "success");
        }
        #endregion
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
                fieldID = AdminField.GetFieldID(CMM.AdminDocumentStyle.MasterTableID, fieldName, this.FieldDataRendering.AdminFieldList);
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
            string fieldValue = CMM.AdminField.GetRenderFieldValueDION(this, this.FieldDataRendering, this.AdminDocumentStyleID, fieldID);

            //***************************************************************
            // Return the value
            //***************************************************************
            return fieldValue;
        }
        #endregion
        //***************************************************************
        //***************************************************************

        /*************************************************************************/
        /* LIST * /
        /*************************************************************************/
        public static AdminDocumentStyle[] List()
        {
            string localFunction = "AdminDocumentStyle.List";
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            AdminDocumentStyle[] list = null;
            int counter = 0;

            try
            {

                data.StoredProcedure = "AdminDocumentStyle_Process";
                data.AddParam("@Type", "admin-document-style-list");
                dt = data.GetData(true, localFunction);
                list = new AdminDocumentStyle[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    //*****************************************************
                    //call the function to load the data into the fields
                    //*****************************************************
                    AdminDocumentStyle page = new AdminDocumentStyle();
                    page.LoadRecord(row);
                    list[counter] = page;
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
        public string Link(string caption = "", bool showHref = true, bool newPage = false)
        {
            if (!string.IsNullOrEmpty(caption))
            {
                return CMM.Links.AdminDocumentStyle(this.AdminDocumentStyleID, caption, showHref, newPage);
            }
            else
            {
                return CMM.Links.AdminDocumentStyle(this.AdminDocumentStyleID, this.AdminDocumentStyleName, showHref, newPage);
            }
        }

        /*************************************************************************/
        /*  * /
        /*************************************************************************/
        public static string CreateExample(string styleName, bool includeFontSize = true)
        {
            //used on intrnaet
            CMM.AdminDocumentStyle adminDocumentStyle = new CMM.AdminDocumentStyle(styleName);

            return adminDocumentStyle.CreateExample(includeFontSize);

        }
        public static string CreateExample(int adminDocumentStyleID, bool includeFontSize = true)
        {
            CMM.AdminDocumentStyle adminDocumentStyle = new AdminDocumentStyle(adminDocumentStyleID);
            return adminDocumentStyle.CreateExample(includeFontSize);

        }
        public string CreateExample(bool includeFontSize = true)
        {

            CMM.AdminColor fontColor = new CMM.AdminColor(this.FontAdminColorID);
            CMM.AdminColor fillColor = new AdminColor(this.FillAdminColorID);


            string colorStyle = " color: " + fontColor.ColorHex + "; ";
            string backgroungColorStyle = " background-color: " + fillColor.ColorHex + "; ";
            string fontSize = "";
            string fontBold = "";
            string fontItalics = "";
            string fontUnderline = "";
            string fontBorder = "";

            if (includeFontSize)
            {
                fontSize = " font-size: " + this.FontSize + "px; ";
            }
            else
            {
                fontSize = " font-size: 12px; ";
            }
            if (this.FontBold)
            {
                fontBold = " font-weight: bold; ";
            }

            if (this.FontItalics)
            {
                fontItalics = " font-style: italic; ";
            }

            if (this.FontUnderline)
            {
                fontUnderline = " text-decoration-line: underline; ";
            }

            if(this.HasBorder)
            {
                fontBorder = " border: thin solid black; ";
            }
            string createExample = "<span style=\"" + colorStyle + backgroungColorStyle + fontSize + fontBold + fontItalics + fontUnderline + fontBorder + "; padding: 10px\">THE EXAMPLE</span>";


            return createExample;
        }
    }

}
