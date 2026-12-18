using System;
using System.Data;
using System.Drawing;

namespace CMM
{
    public class AdminColor
    {
        /*************************************************************************/
        public const int MasterTableID = 291;
        /*************************************************************************/

        /*************************************************************************/
        public int ColorID = 0;
        public string ColorName = "";
        public int ColorRed = 0;
        public int ColorGreen = 0;
        public int ColorBlue = 0;
        //dion_delete public string ExcelStyleName = "";

        //dion_delete public int FontColorRed = 0;
        //dion_delete public int FontColorGreen = 0;
        //dion_delete public int FontColorBlue = 0;
        //dion_delete public string FontColorHex = "";
        //dion_delete public bool FontBold = false;
        //dion_delete public int FontSize = 11;
        //dion_delete public string FontName = "Century Gothic";

        //dion_delete public int HorizontalAlignment = 1; //1=left, 2=center, 3= right

        //not a db filed
        public string ColorRGB = "";
        public string ColorHex = "";

        //dion_delete public string ColorHEXPick = ""; //this isn't a db field but used to pick the color
        //dion_delete public System.Drawing.Color Color = new Color();

        public string LastUsed = "";
        public int TimesUsed = 0;

        /*-------------------------------*/
        public string DateAdded = "";
        public string AddedBy = "";
        public string DateRemoved = "";
        public string RemovedBy = "";

        //for rendering 1.20.26
        public CMM.FieldDataRendering FieldDataRendering = null;

        /*************************************************************************/

        /*************************************************************************/
        public AdminColor(int colorID)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;

            try
            {

                data.StoredProcedure = "AdminColor_Process";
                data.AddParam("@Type", "admin-color-information");
                data.AddParam("@ColorID", colorID);
                dt = data.GetData(true, "AdminColor.Load(colorID)");

                foreach (DataRow row in dt.Rows)
                {
                    this.LoadRecord(row);
                    break;
                }
            }
            catch (Exception ex)
            {
                Log log = new Log("AdminColor.Load(colorID)", Functions.WebsiteRootLocation());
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
        public AdminColor(string colorName)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;

            try
            {

                data.StoredProcedure = "AdminColor_Process";
                data.AddParam("@Type", "admin-color-information-by-name");
                data.AddParam("@ColorName", colorName);
                dt = data.GetData(true, "AdminColor.Load(colorID)");

                foreach (DataRow row in dt.Rows)
                {
                    //*****************************************************
                    //call the function to load the data into the fields
                    //*****************************************************
                    this.LoadRecord(row);
                    break;
                }
            }
            catch (Exception ex)
            {
                Log log = new Log("AdminColor.Load(colorID)", Functions.WebsiteRootLocation());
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
        public AdminColor()
        {
        }
        private void LoadRecord(DataRow row)
        {
            try
            {
                this.ColorID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "ColorID"));
                this.ColorName = DatabaseConnect.DataRowField(row, "ColorName");
                this.DateAdded = DatabaseConnect.DataRowField(row, "DateAdded");
                this.AddedBy = DatabaseConnect.DataRowField(row, "AddedBy");
                this.DateRemoved = DatabaseConnect.DataRowField(row, "DateRemoved");
                this.RemovedBy = DatabaseConnect.DataRowField(row, "RemovedBy");

                this.ColorRed = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "ColorRed"));
                this.ColorGreen = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "ColorGreen"));
                this.ColorBlue = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "ColorBlue"));


                //generate, not DATABASE
                this.ColorRGB = "(" + this.ColorRed + "," + this.ColorGreen + "," + this.ColorBlue + ")";
                System.Drawing.Color rgbColor = AdminColor.ColorFromRGB(this.ColorRed, this.ColorGreen, this.ColorBlue);
                this.ColorHex = System.Drawing.ColorTranslator.ToHtml(rgbColor);

                //dion_delete this.FontColorHex = DatabaseConnect.DataRowField(row, "FontColorHex");
                //dion_delete this.FontColorRed = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "FontColorRed"));
                //dion_delete this.FontColorGreen = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "FontColorGreen"));
                //dion_delete .FontColorBlue = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "FontColorBlue"));

                //dion_delete this.HorizontalAlignment = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "HorizontalAlignment"));
                //dion_delete this.FontBold = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "FontBold"));
                //dion_delete this.FontSize = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "FontSize"));
                //dion_delete this.FontName = DatabaseConnect.DataRowField(row, "FontName");

                this.LastUsed = DatabaseConnect.DataRowField(row, "LastUsed");
                this.TimesUsed = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "TimesUsed"));
            }
            catch (Exception ex)
            {
                Log log = new Log("AdminColor.LoadRecord", Functions.WebsiteRootLocation());
                log.AddNote("Error", ex.Message);
                log.sendEmail = true;
                log.ErrorLog();

            }
        }
        /*************************************************************************/

        /*************************************************************************/
        public void Update(string fieldName, object fieldValue, bool trackChanges = false)
        {
            CMM.Data.UpdateField(AdminColor.MasterTableID, fieldName, this.ColorID, fieldValue);
        }
        public static void Update(int colorID, string fieldName, object fieldValue, bool trackChanges = false)
        {
            AdminColor color = new AdminColor(colorID);
            color.Update(fieldName, fieldValue, trackChanges);

            //reload
            color = new AdminColor(colorID);

      

        }
        public string Add()
        {
            DatabaseConnect data = new DatabaseConnect();

            if (string.IsNullOrEmpty(this.ColorName))
            {
                return CMM.JSON.jsonWrite(false, "You need to enter a Style Name");
            }

            try
            {

                data.StoredProcedure = "AdminColor_Process";
                data.AddParam("@Type", "admin-color-add");
                data.AddParam("@ColorName", this.ColorName);
                data.AddParam("@UserName", Functions.CurrentUser());
                this.ColorID = data.NewID(true);
            }
            catch (Exception ex)
            {
                return CMM.JSON.jsonWrite(false, "There was a problem: " + ex.Message);
            }
            finally
            {
                data.Dispose();
            }

            if (this.ColorID > 0)
            {
                
                this.Update("ColorRed", this.ColorRed);
                this.Update("ColorGreen", this.ColorGreen);
                this.Update("ColorBlue", this.ColorBlue);
                return CMM.JSON.jsonWrite(true, this.ColorID.ToString());
            }
            else
            {
                return CMM.JSON.jsonWrite(false, "There was a problem Adding Color");
            }

        }
        public static string Remove(int colorID)
        {
            CMM.AdminColor color = new CMM.AdminColor(colorID);
            return color.Remove();
        }
        public string Remove()
        {
            DatabaseConnect data = new DatabaseConnect();

            if (this.ColorID == 0)
            {
                return CMM.JSON.jsonWrite(false, "Can't remove this color");
            }

            this.Update("DateRemoved", "getdate()");
            this.Update("RemovedBy", Functions.CurrentUser());

            return CMM.JSON.jsonWrite(true, "success");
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
                fieldID = AdminField.GetFieldID(CMM.AdminColor.MasterTableID, fieldName, this.FieldDataRendering.AdminFieldList);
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
            string fieldValue = CMM.AdminField.GetRenderFieldValueDION(this, this.FieldDataRendering, this.ColorID, fieldID);

            //***************************************************************
            // Return the value
            //***************************************************************
            return fieldValue;
        }
        #endregion
        //***************************************************************
        //***************************************************************
        /*************************************************************************/
        public static AdminColor[] List()
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            AdminColor[] list = null;
            int counter = 0;

            try
            {

                data.StoredProcedure = "AdminColor_Process";
                data.AddParam("@Type", "admin-color-list");
                dt = data.GetData(true, "AdminPages.List");
                list = new AdminColor[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    //dionx ? page? instead of color
                    AdminColor page = new AdminColor();
                    page.LoadRecord(row);
                    list[counter] = page;
                    counter++;
                }
            }
            catch (Exception ex)
            {
                Log log = new Log("AdminPages.List", Functions.WebsiteRootLocation());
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
                return CMM.Links.AdminColor(this.ColorID, caption, showHref, newPage);
            }
            else
            {
                return CMM.Links.AdminColor(this.ColorID, this.ColorName, showHref, newPage);
            }
        }
        public static AdminColor[] DION_DELETE_ExcelList()
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            AdminColor[] list = null;
            int counter = 0;
            string localFunction = "AdminColor.ExcelList";

            try
            {

                data.StoredProcedure = "AdminColor_Process";
                data.AddParam("@Type", "admin-color-list-excel");
                dt = data.GetData(true, localFunction);
                list = new AdminColor[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    AdminColor page = new AdminColor();
                    page.LoadRecord(row);
                    list[counter] = page;
                    counter++;
                }
            }
            catch (Exception ex)
            {
                Log log = new Log("AdminPages.List", Functions.WebsiteRootLocation());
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
        public static AdminDocumentStyle[] AdminDocumentStyleList(int colorID)
        {

            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            AdminDocumentStyle[] list = null;
            int counter = 0;
            string localFunction = "AdminColor.AdminDocumentStyleList()";
            try
            {

                data.StoredProcedure = "AdminColor_Process";
                data.AddParam("@Type", "admin-color-document-styles-used-list");
                data.AddParam("@ColorID", colorID);
                dt = data.GetData(true, localFunction);
                list = new AdminDocumentStyle[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    AdminDocumentStyle style = new AdminDocumentStyle();
                    style.LoadRecord(row);
                    list[counter] = style;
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

        public static DropDownData[] DropDownList()
        {

            CMM.AdminColor[] theList = CMM.AdminColor.List();

            DropDownData[] dropDownList = new CMM.DropDownData[theList.Length];


            for (int counter = 0; counter < theList.Length; counter++)
            {
                CMM.AdminColor adminColor = theList[counter];
                dropDownList[counter] = new CMM.DropDownData();
                dropDownList[counter].DropDownValue = adminColor.ColorID.ToString();
                dropDownList[counter].DropDownDescription = adminColor.ColorName + " " + adminColor.ColorRGB;
            }

            return dropDownList;

        }
        public static System.Drawing.Color ColorFromRGB(int red, int green, int blue)
        {
            System.Drawing.Color color = Color.FromArgb(red, green, blue);
            return color;
        }

        public static System.Drawing.Color ColorFromHex(string hexValue)
        {
            hexValue = Functions.cmm_replace(hexValue, "#", "");
            int decValue = Convert.ToInt32(hexValue, 16);
            Color color = Color.FromArgb(decValue);            
            return color;
        }
        /*************************************************************************/

        /*************************************************************************/
        public static string CreateFontExample(int adminColorID)
        {
            CMM.AdminColor adminColor = new CMM.AdminColor(adminColorID);
            return adminColor.CreateFontExample();            
        }
        public string CreateFontExample()
        {
            string fontExample = "<span style=\"color: " + this.ColorHex + "\">FONT EXAMPLE</span>";
            return fontExample;
        }
        public static string CreateBackgroundExample(int adminColorID)
        {
            CMM.AdminColor adminColor = new CMM.AdminColor(adminColorID);
            return adminColor.CreateBackgroundExample();
        }
        public string CreateBackgroundExample()
        {
            string fontExample = "<span style=\"background-color: " + this.ColorHex + "\">&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;</span>";
            return fontExample;
        }
    }

}
