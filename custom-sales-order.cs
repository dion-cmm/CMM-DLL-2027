using System;
using System.Data;
namespace CMM
{
    public class CustomSalesOrder
    {
        /************************************************************************************************/
        public const int MasterTableID = 306;

        public int CustomSalesOrderID = 0;
        public int PersonnelID = 0;
        public int ProjectTypeID = 0;
        

        //Additional Options (non-db)
        public CustomSalesOrder[] FieldList = null;
       
        /************************************************************************************************/

        /************************************************************************************************/
        public CustomSalesOrder() { }
        public CustomSalesOrder(int customSalesOrderID)
        {
            this.Load(customSalesOrderID);
        }
        public CustomSalesOrder(int projectTypeID, int personnelID)
        {
            string localFunction = "CustomSalesOrder.Load()";

            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;            

            try
            {

                data.StoredProcedure = "CustomSalesOrder_Process";
                data.AddParam("@Type", "custom-sales-order-information-by-project-type-personnel");
                data.AddParam("@ProjectTypeID", projectTypeID);
                data.AddParam("@PersonnelID", personnelID);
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
        private void Load(int customSalesOrderID)
        {
            string localFunction = "CustomSalesOrder.Load()";

            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;

            try
            {

                data.StoredProcedure = "CustomSalesOrder_Process";
                data.AddParam("@Type", "custom-sales-order-information");
                data.AddParam("@CustomSalesOrderID", customSalesOrderID);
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
                log.AddNote("CustomSalesOrderID", customSalesOrderID);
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
            try
            {
                this.CustomSalesOrderID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "CustomSalesOrderID", function));
                this.PersonnelID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "PersonnelID", function));
                this.ProjectTypeID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "ProjectTypeID", function));
            }
            catch (Exception ex)
            {
                Log log = new Log(function, Functions.WebsiteRootLocation());
                log.AddNote("Error", ex.Message);
                log.sendEmail = true;
                log.ErrorLog();
                
            }
        }
        /************************************************************************************************/

        /************************************************************************************************/
        public void Update(string fieldName, object fieldValue, bool trackChanges = false)
        {
            CMM.Data.UpdateField(CustomSalesOrder.MasterTableID, fieldName, this.CustomSalesOrderID, fieldValue);
        }
        public static void Update(int customSalesOrderID, string fieldName, object fieldValue, bool trackChanges = false)
        {
            CustomSalesOrder customSalesOrder = new CustomSalesOrder(customSalesOrderID);
            customSalesOrder.Update(fieldName, fieldValue, trackChanges);
        }
        public void Add()
        {
            DatabaseConnect data = new DatabaseConnect();
            try
            {

                data.StoredProcedure = "CustomSalesOrder_Process";
                data.AddParam("@Type", "custom-sales-order-add");
                data.AddParam("@PersonnelID", this.PersonnelID);
                this.CustomSalesOrderID = Functions.cmm_cint(data.NewID(true));
            }
            catch (Exception ex)
            {

                Log log = new Log("CustomSalesOrder.Add()", Functions.WebsiteRootLocation());
                log.AddNote("Error", ex.Message);
                log.sendEmail = true;
                log.ErrorLog();
                
            }
            finally
            {
                data.Dispose();
            }

        }
        public string AddProcess()
        {            
            //check to make sure everything is valid
            #region
            if (this.PersonnelID == 0)
            {
                return JSON.jsonWrite(false, "Couldn't get User ID");
            }

            if (this.ProjectTypeID == 0)
            {
                return JSON.jsonWrite(false, "Need To Select Project Type");
            }
            #endregion

            //try and add the record
            this.Add();

            //check if we got an ID
            if (this.CustomSalesOrderID == 0)
            {
                return JSON.jsonWrite(false, "Problem adding the record");
            }

            this.Update("ProjectTypeID", this.ProjectTypeID);

            //so to start off, we are going to have a default # of rows
            int numRows = CMM.Functions.cmm_cint(CMM.GlobalSettings.GetValue(108));

            for (int rowCounter = 1; rowCounter <= numRows; rowCounter++)
            {
                CustomSalesOrderField customSalesOrderField = new CustomSalesOrderField();
                customSalesOrderField.CustomSalesOrderID = this.CustomSalesOrderID;
                customSalesOrderField.RowNumber = rowCounter;
                customSalesOrderField.AddProcess();
            }

            CustomSalesOrderField.ReOrder(this.CustomSalesOrderID);

            //return the id
            return JSON.jsonWrite(true, this.CustomSalesOrderID.ToString());            

        }
        public static string Remove(int customSalesOrderID)
        {

            DatabaseConnect data = new DatabaseConnect();
            try
            {

                data.StoredProcedure = "CustomSalesOrder_Process";
                data.AddParam("@Type", "custom-sales-order-remove");
                data.AddParam("@CustomSalesOrderID", customSalesOrderID);
                data.Execute();
            }
            catch (Exception ex)
            {

                Log log = new Log("CustomSalesOrder.Remove()", Functions.WebsiteRootLocation());
                log.AddNote("Error", ex.Message);
                log.sendEmail = true;
                log.ErrorLog();
                
            }
            finally
            {
                data.Dispose();
            }

            return JSON.jsonWrite(true, "");

        }
         public string Remove()
        {
            return Remove(this.CustomSalesOrderID);
        }
        /************************************************************************************************/

        /************************************************************************************************/
        public static CustomSalesOrder[] List(int personnelID)
        {
            string localFunction = "CustomSalesOrder.List";
            CustomSalesOrder[] list = new CustomSalesOrder[0];
            DatabaseConnect data = new DatabaseConnect();
            System.Data.DataTable dt = null;
            int counter = 0;

            try
            {

                data.StoredProcedure = "CustomSalesOrder_Process";
                data.AddParam("@Type", "custom-sales-order-list");
                data.AddParam("@PersonnelID", personnelID);
                dt = data.GetData(true, localFunction);
                list = new CustomSalesOrder[dt.Rows.Count];
                foreach (DataRow row in dt.Rows)
                {
                    list[counter] = new CustomSalesOrder();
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
        /************************************************************************************************/

        /************************************************************************************************/
        /************************************************************************************************/
        public class CustomSalesOrderField
        {
            /************************************************************************************************/
            public const int MasterTableID = 307;

            public int CustomSalesOrderFieldID = 0;
            public int CustomSalesOrderID = 0;
            public int RowNumber = 0;
            public int Column1FieldID = 0;
            public int Column1WidgetID = 0;
            public int Column2FieldID = 0;
            public int Column2WidgetID = 0;
            public int Column3FieldID = 0;
            public int Column3WidgetID = 0;
            /************************************************************************************************/

            /************************************************************************************************/
            public CustomSalesOrderField() { }
            public CustomSalesOrderField(int customSalesOrderFieldID)
            {
                this.Load(customSalesOrderFieldID);
            }
            public CustomSalesOrderField(int customSalesOrderID, int rowNumber)
            {
                string localFunction = "CustomSalesOrderField.Load()";
                DatabaseConnect data = new DatabaseConnect();
                DataTable dt = null;

                try
                {

                    data.StoredProcedure = "CustomSalesOrder_Process";
                    data.AddParam("@Type", "custom-sales-order-field-information-by-row");
                    data.AddParam("@CustomSalesOrderID", customSalesOrderID);
                    data.AddParam("@RowNumber", rowNumber);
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
                    log.AddNote("customSalesOrderID", customSalesOrderID);
                    log.AddNote("RowNumber", rowNumber);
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
        
            private void Load(int customSalesOrderFieldID)
            {
                string localFunction = "CustomSalesOrderField.Load()";
                DatabaseConnect data = new DatabaseConnect();
                DataTable dt = null;

                try
                {

                    data.StoredProcedure = "CustomSalesOrder_Process";
                    data.AddParam("@Type", "custom-sales-order-field-information");
                    data.AddParam("@CustomSalesOrderFieldID", customSalesOrderFieldID);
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
                    log.AddNote("CustomSalesOrderFieldID", customSalesOrderFieldID);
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
                try
                {
                    this.CustomSalesOrderFieldID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "CustomSalesOrderFieldID", function));
                    this.CustomSalesOrderID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "CustomSalesOrderID", function));
                    this.RowNumber = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "RowNumber", function));
                    this.Column1FieldID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "Column1FieldID", function));
                    this.Column1WidgetID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "Column1WidgetID", function));
                    this.Column2FieldID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "Column2FieldID", function));
                    this.Column2WidgetID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "Column2WidgetID", function));
                    this.Column3FieldID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "Column3FieldID", function));
                    this.Column3WidgetID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "Column3WidgetID", function));
                }
                catch (Exception ex)
                {
                    Log log = new Log(function, Functions.WebsiteRootLocation());
                    log.AddNote("Error", ex.Message);
                    log.sendEmail = true;
                    log.ErrorLog();
                    
                }
            }
            /************************************************************************************************/

            /************************************************************************************************/            
            public void Update(string fieldName, object fieldValue, bool trackChanges = false)
            {
                string fieldLabel = fieldName;

                CMM.Data.UpdateField(CustomSalesOrderField.MasterTableID, fieldName, this.CustomSalesOrderFieldID, fieldValue);
            }
            public static void Update(int customSalesOrderFieldID, string fieldName, object fieldValue, bool trackChanges = false)
            {
                CustomSalesOrderField customSalesOrderField = new CustomSalesOrderField(customSalesOrderFieldID);
                customSalesOrderField.Update(fieldName, fieldValue, trackChanges);
            }
            public void Add()
            {
                string localFunction = "CustomSalesOrderField.Add";
                DatabaseConnect data = new DatabaseConnect();
                try
                {

                    data.StoredProcedure = "CustomSalesOrder_Process";
                    data.AddParam("@Type", "custom-sales-order-field-add");
                    data.AddParam("@CustomSalesOrderID", this.CustomSalesOrderID);
                    this.CustomSalesOrderFieldID = Functions.cmm_cint(data.NewID(true));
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
                    data.Dispose();
                }

            }
            public string AddProcess()
            {
                //validate
                #region
                if (this.CustomSalesOrderID == 0)
                {
                    return JSON.jsonWrite(false, "Couldn't get Custom Sales Order ID");
                }                
                #endregion

                //now add the record
                this.Add();

                //make sure we got the record added
                if (this.CustomSalesOrderFieldID == 0)
                {
                    return JSON.jsonWrite(false, "There was a problem adding the field");
                }

                //let's update
                this.Update("RowNumber", this.RowNumber);

                //return the record id
                return JSON.jsonWrite(true, this.CustomSalesOrderFieldID.ToString());

            }
            public static string Remove(int customSalesOrderFieldID)
            {
                CustomSalesOrderField customSalesOrderField = new CustomSalesOrderField(customSalesOrderFieldID);
                return customSalesOrderField.Remove();
            }
             public string Remove()
            {
                string localFunction = "CustomSalesOrderField.Remove()";
                DatabaseConnect data = new DatabaseConnect();

                try
                {

                    data.StoredProcedure = "CustomSalesOrder_Process";
                    data.AddParam("@Type", "custom-sales-order-field-remove");
                    data.AddParam("@CustomSalesOrderFieldID", this.CustomSalesOrderFieldID);
                    data.Execute();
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
                    data.Dispose();
                }
                
                return JSON.jsonWrite(true, "");

            }
            public static void ReOrder(int customSalesOrderID)
            {
                string localFunction = "CustomSalesOrderField.ReOrder()";

                DatabaseConnect data = new DatabaseConnect();
                try
                {

                    data.StoredProcedure = "CustomSalesOrder_Process";
                    data.AddParam("@Type", "custom-sales-order-field-reorder");
                    data.AddParam("@CustomSalesOrderID", customSalesOrderID);
                    data.Execute();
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
                    data.Dispose();
                }
            }
            public void ReOrder()
            {
                ReOrder(this.CustomSalesOrderID);
            }

            /************************************************************************************************/
            
            public static void RowAdd(int customSalesOrderID, int rowNumber)
            {

                //first we need to update the current rows to 1+
                string localFunction = "CustomSalesOrderField.AddRowNumber";
                DatabaseConnect data = new DatabaseConnect();
                try
                {

                    data.StoredProcedure = "CustomSalesOrder_Process";
                    data.AddParam("@Type", "custom-sales-order-field-add-row");
                    data.AddParam("@CustomSalesOrderID", customSalesOrderID);
                    data.AddParam("@RowNumber", rowNumber);
                    data.Execute();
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
                    data.Dispose();
                }


                //now add the new row
                CustomSalesOrderField customSalesOrderField = new CustomSalesOrderField();
                customSalesOrderField.CustomSalesOrderID = customSalesOrderID;
                customSalesOrderField.RowNumber = rowNumber;
                customSalesOrderField.AddProcess();

                //now re-order just in case
                CustomSalesOrderField.ReOrder(customSalesOrderID);

            }
            public static void FieldAdd(int customSalesOrderID, int rowNumber, int columnNumber, int fieldID, int widgetID)
            {

                
                //now add the new row
                CustomSalesOrderField customSalesOrderField = new CustomSalesOrderField(customSalesOrderID, rowNumber);
                switch (columnNumber)
                {
                    case 1:
                        customSalesOrderField.Update("Column1FieldID", fieldID);
                        customSalesOrderField.Update("Column1WidgetID", widgetID);
                        break;
                    case 2:
                        customSalesOrderField.Update("Column2FieldID", fieldID);
                        customSalesOrderField.Update("Column2WidgetID", widgetID);
                        break;
                    case 3:
                        customSalesOrderField.Update("Column3FieldID", fieldID);
                        customSalesOrderField.Update("Column3WidgetID", widgetID);
                        break;
                }

            }
            public static void RowRemove(int customSalesOrderID, int rowNumber)
            {

                //first we need to update the current rows to 1+
                string localFunction = "CustomSalesOrderField.RowRemove";
                DatabaseConnect data = new DatabaseConnect();
                try
                {

                    data.StoredProcedure = "CustomSalesOrder_Process";
                    data.AddParam("@Type", "custom-sales-order-field-remove-row");
                    data.AddParam("@CustomSalesOrderID", customSalesOrderID);
                    data.AddParam("@RowNumber", rowNumber);
                    data.Execute();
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
                    data.Dispose();
                }
               
                //now re-order just in case
                CustomSalesOrderField.ReOrder(customSalesOrderID);

            }
            /************************************************************************************************/

            /************************************************************************************************/
            public static CustomSalesOrderField[] List(int customSalesOrderID)
            {
                string localFunction = "CustomSalesOrderField.List";
                CustomSalesOrderField[] list = new CustomSalesOrderField[0];
                DatabaseConnect data = new DatabaseConnect();
                System.Data.DataTable dt = null;
                int counter = 0;

                try
                {

                    data.StoredProcedure = "CustomSalesOrder_Process";
                    data.AddParam("@Type", "custom-sales-order-field-list");
                    data.AddParam("@CustomSalesOrderID", customSalesOrderID);
                    dt = data.GetData(true, localFunction);
                    list = new CustomSalesOrderField[dt.Rows.Count];
                    foreach (DataRow row in dt.Rows)
                    {
                        list[counter] = new CustomSalesOrderField();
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
            /************************************************************************************************/

            /************************************************************************************************/
             public string RenderRow(SalesOrder salesOrder, Project project)
            {
                string returnRowData = "";
                AdminField adminField;
                Widget widget = null;
                int numAllowableColumnms = 3;

                returnRowData = "<div class=\"row\">";

                if (this.Column1FieldID > 0)
                {
                    adminField = new AdminField(this.Column1FieldID);
                    switch (adminField.NumColumnSpan)
                    {
                        case 1:
                            returnRowData += "<div class=\"col-12\">";
                            numAllowableColumnms = numAllowableColumnms - adminField.NumColumnSpan;
                            break;
                        case 2:
                            returnRowData += "<div class=\"col-12\">";
                            numAllowableColumnms = numAllowableColumnms - adminField.NumColumnSpan;
                            break;
                        case 3:
                            returnRowData += "<div class=\"col-12\">";
                            numAllowableColumnms = numAllowableColumnms - adminField.NumColumnSpan;
                            break;
                        default: //in case it's not one of the above
                            adminField.Update("NumColumnSpan", 1);
                            returnRowData += "<div class=\"col-12\">";
                            numAllowableColumnms = numAllowableColumnms - 1;
                            break;
                    }
                    returnRowData += CMM.AdminField.GetRenderFieldValue(salesOrder.SalesOrderID, adminField.FieldID);
                    returnRowData += "</div>";
                }

                if (this.Column1WidgetID > 0)
                {
                    widget = new Widget(this.Column1WidgetID);
                    returnRowData += "<div class=\"col-12\">";
                    returnRowData += widget.WidgetName;
                    returnRowData += "</div>";
                    numAllowableColumnms = 0;

                }

                if ((this.Column2FieldID > 0) && (numAllowableColumnms > 0))
                {
                    adminField = new AdminField(this.Column2FieldID);
                    switch (adminField.NumColumnSpan)
                    {
                        case 1:
                            returnRowData += "<div class=\"col-12\">";
                            numAllowableColumnms = numAllowableColumnms - adminField.NumColumnSpan;
                            break;
                        case 2:
                            returnRowData += "<div class=\"col-12\">";
                            numAllowableColumnms = numAllowableColumnms - adminField.NumColumnSpan;
                            break;
                        case 3:
                            returnRowData += "<div class=\"col-12\">";
                            numAllowableColumnms = numAllowableColumnms - adminField.NumColumnSpan;
                            break;
                        default: //in case it's not one of the above
                            adminField.Update("NumColumnSpan", 1);
                            returnRowData += "<div class=\"col-12\">";
                            numAllowableColumnms = numAllowableColumnms - 1;
                            break;
                    }
                    returnRowData += CMM.AdminField.GetRenderFieldValue(salesOrder.SalesOrderID, adminField.FieldID);
                    returnRowData += "</div>";
                }
                
                if ((this.Column3FieldID > 0)&& (numAllowableColumnms > 0))
                {
                    adminField = new AdminField(this.Column3FieldID);
                    switch (adminField.NumColumnSpan)
                    {
                        case 1:
                            returnRowData += "<div class=\"col-12\">";
                            numAllowableColumnms = numAllowableColumnms - adminField.NumColumnSpan;
                            break;
                        case 2:
                            returnRowData += "<div class=\"col-12\">";
                            numAllowableColumnms = numAllowableColumnms - adminField.NumColumnSpan;
                            break;
                        case 3:
                            returnRowData += "<div class=\"col-12\">";
                            numAllowableColumnms = numAllowableColumnms - adminField.NumColumnSpan;
                            break;
                        default: //in case it's not one of the above
                            adminField.Update("NumColumnSpan", 1);
                            returnRowData += "<div class=\"col-12\">";
                            numAllowableColumnms = numAllowableColumnms - 1;
                            break;
                    }
                    returnRowData += CMM.AdminField.GetRenderFieldValue(salesOrder.SalesOrderID, adminField.FieldID);
                    returnRowData += "</div>";
                }
                
                returnRowData += "</div>"; //class=row

                return returnRowData;
            }

            /************************************************************************************************/

        }

    }


}
