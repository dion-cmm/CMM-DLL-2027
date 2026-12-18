using System;
using System.Data;

namespace CMM
{

    public class Vendor
    {
        #region
        //****************************************************************************************************************
        public int MasterTableID = 128;
        //****************************************************************************************************************

        public int VendorID = 0;
        public string VendorName = "";
        public bool ShowOnResearchPlanner = false; //fid 6118 - djr 10.16.19
        public bool AllowSalesOrderAlerts = false;
        public string DateAdded = "";
        public string AddedBy = "";

        //for rendering 1.20.26
        public CMM.FieldDataRendering FieldDataRendering = null;

        #endregion

        #region
        public Vendor(int vendorID)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;

            try
            {
                
                data.StoredProcedure = "Vendor_Process";
                data.AddParam("@Type", "vendor-information");
                data.AddParam("@VendorID", vendorID);
                dt = data.GetData(true, "Vendor()");

                foreach (DataRow row in dt.Rows)
                {
                    this.LoadRecord(row);

                    break;
                }
            }
            catch (Exception ex)
            {

                Log log = new Log("Vendor()", Functions.WebsiteRootLocation());
                log.AddNote("VendorID", vendorID);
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
        public Vendor()
        {

        }
        #endregion

        #region
        public void LoadRecord(DataRow row)
        {
            try
            {
                this.VendorID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "VendorID"));
                this.VendorName = DatabaseConnect.DataRowField(row, "VendorName");
                this.DateAdded = DatabaseConnect.DataRowField(row, "DateAdded");
                this.AddedBy = DatabaseConnect.DataRowField(row, "AddedBy");
                this.ShowOnResearchPlanner = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "ShowOnResearchPlanner"));
                this.AllowSalesOrderAlerts = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "AllowSalesOrderAlerts"));
            }
            catch (Exception ex)
            {
                
                Log log = new Log("Vendor.LoadRecord", Functions.WebsiteRootLocation());
                log.AddNote("Error", ex.Message);
                log.sendEmail = true;
                log.ErrorLog();
                
            }
        }

         //++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++             
        public void Update(string fieldName, object fieldValue, bool trackChanges = false)
        {          
            CMM.Data.UpdateField(this.MasterTableID, fieldName, this.VendorID, fieldValue, trackChanges);
        }
        public static string Update(int vendorID, string fieldName, object fieldValue, bool trackChanges = false)
        {
            Vendor vendor = new Vendor(vendorID);
            vendor.Update(fieldName, fieldValue, trackChanges);
            return CMM.JSON.jsonWrite(true, "success");

        }
        //++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++             
        
        public string Add()
        {

            if (string.IsNullOrEmpty(this.VendorName))
            {
                return CMM.JSON.jsonWrite(false, "You need to enter a name for the Vendor");
            }

            DatabaseConnect data = new DatabaseConnect();
            try
            {
                
                data.StoredProcedure = "Vendor_Process";
                data.AddParam("@Type", "vendor-add");
                data.AddParam("@VendorName", this.VendorName);
                data.AddParam("@UserName", Functions.CurrentUser());
                this.VendorID = data.NewID(true);
            }
            catch (Exception ex)
            {

                Log log = new Log("Vendor.Add", Functions.WebsiteRootLocation());
                log.AddNote("Error", ex.Message);
                log.sendEmail = true;
                log.ErrorLog();
                
                return CMM.JSON.jsonWrite(false, "There was a problem: " + ex.Message);
            }
            finally
            {
                data.Dispose();
            }

            if (this.VendorID > 0)
            {
                return CMM.JSON.jsonWrite(true, this.VendorID.ToString());
            }
            else
            {
                return CMM.JSON.jsonWrite(false, "There was a problem Adding Vendor"); 
            }


        }
        
        public static DropDownData[] DropDownList(Vendor[] vendorList, string headerRow = "")
        {

            if (vendorList == null)
            {
                vendorList = Vendor.List();
            }

            CMM.DropDownData[] dropDownList = new CMM.DropDownData[0];
            int recordCounter = 0;

            if (vendorList != null)
            {
                dropDownList = new CMM.DropDownData[vendorList.Length + 1];
                dropDownList[recordCounter] = new CMM.DropDownData();
                dropDownList[recordCounter].DropDownValue = "0";
                if (string.IsNullOrEmpty(headerRow))
                {
                    headerRow = "-- Vendor --";
                }

                dropDownList[recordCounter].DropDownDescription = headerRow;

                for (int counter = 0; counter < vendorList.Length; counter++)
                {
                    recordCounter++;
                    dropDownList[recordCounter] = new CMM.DropDownData();
                    dropDownList[recordCounter].DropDownValue = vendorList[counter].VendorID.ToString();
                    dropDownList[recordCounter].DropDownDescription = vendorList[counter].VendorName;
                }
            }
            


            return dropDownList;
        }
        public static DropDownData[] DropDown(string headerRow = "")
        {
            Vendor[] vendorList = Vendor.List();
            return DropDownList(vendorList, headerRow);            
        }
        public static string Remove(int vendorID)
        {
            Vendor vendor =  new Vendor(vendorID);
            return vendor.Remove();
        }
         public string Remove()
        {
            DatabaseConnect data = new DatabaseConnect();

            if (this.VendorID == 0)
            {
                return CMM.JSON.jsonWrite(false, "Can't remove this vendor");
            }
            try
            {
                
                data.StoredProcedure = "Vendor_Process";
                data.AddParam("@Type", "vendor-remove");
                data.AddParam("@VendorID", this.VendorID);
                data.AddParam("@UserName", Functions.CurrentUser());
                data.Execute(true);
            }
            catch (Exception ex)
            {
                return CMM.JSON.jsonWrite(false, "There was a problem: " + ex.Message);
            }
            finally
            {
                data.Dispose();
            }

            return CMM.JSON.jsonWrite(true, "success");
        }
        public string Link(string caption = "")
        {
            if (!string.IsNullOrEmpty(caption))
            {
                return CMM.Links.Vendor(this.VendorID, caption);
            }
            else
            {
                return CMM.Links.Vendor(this.VendorID, this.VendorName);
            }
        }       
        public static Vendor[] List()
        {

            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            int rowCounter = 0;
            Vendor[] list = null;

            try
            {
                
                data.StoredProcedure = "Vendor_Process";
                data.AddParam("@Type", "vendor-list");
                dt = data.GetData(true, "Vendor.List");

                list = new Vendor[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    list[rowCounter] = new Vendor();

                    list[rowCounter].LoadRecord(row);
                    rowCounter++;
                }
            }
            catch (Exception ex)
            {

                Log log = new Log("Vendor.List", Functions.WebsiteRootLocation());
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
        public static Vendor[] Search(string searchText)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            Vendor[] list = null;
            int counter = 0;
            int searchNumber = 0;

            if (Functions.cmm_isNumeric(searchText))
            {
                searchNumber = Functions.cmm_cint(searchText);
                searchText = "";
            }

            try
            {
                
                data.StoredProcedure = "Vendor_Process";
                data.AddParam("@Type", "vendor-search");
                data.AddParam("@SearchText", searchText);
                data.AddParam("@SearchNumber", searchNumber);
                dt = data.GetData(true, "Project.Search");
                list = new Vendor[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    list[counter] = new Vendor();
                    list[counter].LoadRecord(row);
                    counter++;
                }
            }
            catch
            {

            }
            finally
            {
                data.Dispose();
            }

            return list;

        }

        #endregion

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
                fieldID = AdminField.GetFieldID(this.MasterTableID, fieldName, this.FieldDataRendering.AdminFieldList);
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
            string fieldValue = CMM.AdminField.GetRenderFieldValueDION(this, this.FieldDataRendering, this.VendorID, fieldID);

            //***************************************************************
            // Return the value
            //***************************************************************
            return fieldValue;
        }
        #endregion
        //***************************************************************
        //***************************************************************
    } //class Vendor
}   //namespcae CMM