using System;
using System.Data;
namespace CMM
{
    public class CustomReport
    {
        /************************************************************************************************/
        public const int MasterTableID = 297;
        /************************************************************************************************/

        /************************************************************************************************/
        public int CustomReportID = 0;
        public int PersonnelID = 0;
         public string ReportName = "";
        public bool AllowDeepDives = false;
         public string DateAdded = "";
         public string DateRemoved = "";

        //Additional Options (non-db)
        public CustomReportField[] FieldList = null;
        public CustomReportFilter[] FilterList = null;

        /************************************************************************************************/

        /************************************************************************************************/
        public CustomReport() { }
        public CustomReport(int customReportID, bool loadAll = false)
        {
            this.Load(customReportID, loadAll);
        }
        private void Load(int customReportID, bool loadAll = false)
        {
            string localFunction = "CustomReport.Load()";

            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;

            try
            {

                data.StoredProcedure = "CustomReport_Process";
                data.AddParam("@Type", "custom-report-information");
                data.AddParam("@CustomReportID", customReportID);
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
                log.AddNote("CustomReportID", customReportID);
                log.AddNote("Error", ex.Message);
                log.sendEmail = true;
                log.ErrorLog();
                
            }
            finally
            {
                dt.Dispose();
                data.Dispose();
            }
            if (loadAll)
            {
                this.FieldList = CustomReportField.List(this.CustomReportID);
                this.FilterList = CustomReportFilter.List(this.CustomReportID);
            }
        }
        public void LoadRecord(DataRow row, string function)
        {
            try
            {
                this.CustomReportID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "CustomReportID", function));
                this.PersonnelID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "PersonnelID", function));
                this.ReportName = DatabaseConnect.DataRowField(row, "ReportName", function);
                this.DateAdded = DatabaseConnect.DataRowField(row, "DateAdded", function);
                this.DateRemoved = DatabaseConnect.DataRowField(row, "DateRemoved", function);
                this.AllowDeepDives = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "AllowDeepDives", function));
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
            CMM.Data.UpdateField(CustomReport.MasterTableID, fieldName, this.CustomReportID, fieldValue);
        }
        public static void Update(int customReportID, string fieldName, object fieldValue, bool trackChanges = false)
        {
            CustomReport customReport = new CustomReport(customReportID);
            customReport.Update(fieldName, fieldValue, trackChanges);
        }
        public void Add()
        {
            DatabaseConnect data = new DatabaseConnect();
            try
            {

                data.StoredProcedure = "CustomReport_Process";
                data.AddParam("@Type", "custom-report-add");
                data.AddParam("@PersonnelID", this.PersonnelID);
                this.CustomReportID = Functions.cmm_cint(data.NewID(true));
            }
            catch (Exception ex)
            {

                Log log = new Log("Alerts.AlertsUserSetting.Add()", Functions.WebsiteRootLocation());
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

            if (string.IsNullOrEmpty(this.ReportName))
            {
                return JSON.jsonWrite(false, "Need To Enter Report Name");
            }
            #endregion

            //try and add the record
            this.Add();

            //check if we got an ID
            if (this.CustomReportID == 0)
            {
                return JSON.jsonWrite(false, "Problem adding the Report");
            }

            //otherwise we are good, so update
            this.Update("ReportName", this.ReportName);
            this.Update("AllowDeepDives", Functions.CBoolToNumber(this.AllowDeepDives));

            //return the id
            return JSON.jsonWrite(true, this.CustomReportID.ToString());





        }
        public static string Remove(int customReportID)
        {

            CustomReport customReport = new CustomReport(customReportID);
            DatabaseConnect data = new DatabaseConnect();
            try
            {

                data.StoredProcedure = "CustomReport_Process";
                data.AddParam("@Type", "custom-report-remove");
                data.AddParam("@CustomReportID", customReportID);
                data.Execute();
            }
            catch (Exception ex)
            {

                Log log = new Log("Alerts.AlertsUserSetting.Add()", Functions.WebsiteRootLocation());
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
            return Remove(this.CustomReportID);
        }
        /************************************************************************************************/

        /************************************************************************************************/
        public static CustomReport[] List(int personnelID)
        {
            string localFunction = "CustomReport.List";
            CustomReport[] list = new CustomReport[0];
            DatabaseConnect data = new DatabaseConnect();
            System.Data.DataTable dt = null;
            int counter = 0;

            try
            {

                data.StoredProcedure = "CustomReport_Process";
                data.AddParam("@Type", "custom-report-list");
                data.AddParam("@PersonnelID", personnelID);
                dt = data.GetData(true, localFunction);
                list = new CustomReport[dt.Rows.Count];
                foreach (DataRow row in dt.Rows)
                {
                    list[counter] = new CustomReport();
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
        public static int CopyReport(int customReportID) 
        {
            //load everytghing
            return 0;
        }
        public static AdminField[] FilterOutCurrentFields(int customReportID, AdminField[] adminFieldLst)
        {
            CustomReportField[] customReportFieldList = CustomReportField.List(customReportID);

            for (int counter = 0; counter < customReportFieldList.Length; counter++)
            {
                CustomReportField customReportField = customReportFieldList[counter];

                for (int fieldCounter = 0; fieldCounter < adminFieldLst.Length; fieldCounter++ )
                {
                    AdminField adminField = adminFieldLst[fieldCounter];
                    if (adminField.FieldID == customReportField.FieldID)
                    {
                        adminField.FilterRecord = true;
                    }
                }
            }

             adminFieldLst = Array.FindAll(adminFieldLst, x => x.FilterRecord == false);
            return adminFieldLst;

        }
        /************************************************************************************************/

        /************************************************************************************************/
        public static SalesOrder[] GetInitialSalesOrderList(bool allowDeepDives = false)
        {
            string localFunction = "CustomReport.GetInitialSalesOrderList";
            SalesOrder[] list = new SalesOrder[0];
            DatabaseConnect data = new DatabaseConnect();
            System.Data.DataTable dt = null;
            int counter = 0;

            try
            {

                data.StoredProcedure = "CustomReport_Process";
                data.AddParam("@Type", "custom-report-initial-sales-order-list");
                data.AddParam("@AllowDeepDives", Functions.CBoolToNumber(allowDeepDives));
                dt = data.GetData(true, localFunction);
                list = new SalesOrder[dt.Rows.Count];
                foreach (DataRow row in dt.Rows)
                {
                    list[counter] = new SalesOrder();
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
        public static bool FilterValidDate(object fieldValue, object checkValue, string operatorType)
        {
            bool filterValid = false;
            int dateDiff = 0;

            string dateFieldValue = Functions.cmm_date(fieldValue);
            string dateCheckValue = Functions.cmm_date(checkValue);



            switch (operatorType)
            {
                case "=":
                    if (dateFieldValue == dateCheckValue)
                    {
                        return true;
                    }
                    break;
                case "!=":
                   if (dateFieldValue != dateCheckValue)
                    {
                        return true;
                    }
                    break;
                case "Blank":
                    if (string.IsNullOrEmpty(dateFieldValue))
                    {
                        return true;
                    }
                    break;
                case "Today":
                    dateCheckValue = CMM.Functions.Today();
                    if (dateFieldValue == dateCheckValue)
                    {
                        return true;
                    }
                    break;
                case "DaysInFuture":
                    if (!Functions.IsDate(dateFieldValue))
                    {
                        return false;
                    }
                    dateDiff = Functions.cmm_dateDiff(dateFieldValue, CMM.Functions.Today());
                    if (dateDiff >= Functions.cmm_cint(checkValue))
                    {
                        return true;
                    }
                    break;
                case "DaysInPast":
                    if (!Functions.IsDate(dateFieldValue))
                    {
                        return false;
                    }
                    dateDiff = Functions.cmm_dateDiff(CMM.Functions.Today(), dateFieldValue);
                    if (dateDiff >= Functions.cmm_cint(checkValue))
                    {
                        return true;
                    }
                    break;
                case "Not Blank":
                    if (!string.IsNullOrEmpty(dateFieldValue))
                    {
                        return true;
                    }
                    break;
                case ">=":
                    if (!Functions.IsDate(dateFieldValue))
                    {
                        return false;
                    }
                    dateDiff = Functions.cmm_dateDiff(dateFieldValue, dateCheckValue);
                    if (dateDiff >= 0)
                    {
                        return true;
                    }
                    break;
                case ">":
                    if (!Functions.IsDate(dateFieldValue))
                    {
                        return false;
                    }
                    dateDiff = Functions.cmm_dateDiff(dateFieldValue, dateCheckValue);
                    if (dateDiff > 0)
                    {
                        return true;
                    }

                    break;
                case "<=":
                    if (!Functions.IsDate(dateFieldValue))
                    {
                        return false;
                    }
                    dateDiff = Functions.cmm_dateDiff(dateFieldValue, dateCheckValue);
                    if (dateDiff <= 0)
                    {
                        return true;
                    }
                    break;
                case "<":
                    if (!Functions.IsDate(dateFieldValue))
                    {
                        return false;
                    }
                    dateDiff = Functions.cmm_dateDiff(dateFieldValue, dateCheckValue);
                    if (dateDiff<  0)
                    {
                        return true;
                    }

                    break;
            }

            return filterValid;
        }
        public static bool FilterValidNumber(object fieldValue, object checkValue, string operatorType)
        {
            if (!Functions.cmm_isNumeric(fieldValue.ToString()))
            {
                return false;
            }

            if (!Functions.cmm_isNumeric(checkValue.ToString()))
            {
                return false;
            }

            double numberFieldValue = Functions.cmm_csng(fieldValue);
            double numberCheckValue = Functions.cmm_csng(checkValue);

            switch (operatorType)
            {
                case "=":
                    if (numberFieldValue == numberCheckValue)
                    {
                        return true;
                    }
                    break;
                case "!=":
                    if (numberFieldValue != numberCheckValue)
                    {
                        return true;
                    }
                    break;
                case ">=":
                    if (numberFieldValue >= numberCheckValue)
                    {
                        return true;
                    }
                    break;
                case "<=":
                    if (numberFieldValue <= numberCheckValue)
                    {
                        return true;
                    }
                    break;
                case ">":
                    if (numberFieldValue > numberCheckValue)
                    {
                        return true;
                    }
                    break;
                case "<":
                    if (numberFieldValue < numberCheckValue)
                    {
                        return true;
                    }
                    break;
            }

            return false;            
        }
        public static bool FilterValidText(object fieldValue, object checkValue, string operatorType)
        {
            string lowerCaseFieldValue = CMM.Functions.LowerCase(fieldValue);
            string lowerCaseCheckValue = CMM.Functions.LowerCase(checkValue);

            switch (Functions.LowerCase(operatorType))
            {
                case "blank":
                    if (string.IsNullOrEmpty(lowerCaseFieldValue))                    
                    {
                        return true;
                    }
                    break;
                case "=":
                    if (lowerCaseFieldValue == lowerCaseCheckValue)
                    {
                        return true;
                    }
                    break;
                case "!=":
                    if (lowerCaseFieldValue != lowerCaseCheckValue)
                    {
                        return true;
                    }
                    break;
                case "contains":
                    if (Functions.cmm_stringExists(lowerCaseFieldValue, lowerCaseCheckValue))
                    {
                        return true;
                    }                  
                    break;
                case "does not contain":
                    if (!Functions.cmm_stringExists(lowerCaseFieldValue, lowerCaseCheckValue))
                    {
                        return true;
                    }
                    break;                
            }

            return false;
        }
        public static bool FilterValidLinked(object fieldValue, object checkValue, string operatorType)
        {
            if (!Functions.cmm_isNumeric(fieldValue.ToString()))
            {
                return false;
            }

            if (!Functions.cmm_isNumeric(checkValue.ToString()))
            {
                return false;
            }

            double numberFieldValue = Functions.cmm_csng(fieldValue);
            double numberCheckValue = Functions.cmm_csng(checkValue);

            switch (operatorType)
            {
                case "=":
                    if (numberFieldValue == numberCheckValue)
                    {
                        return true;
                    }
                    break;
                case "!=":
                    if (numberFieldValue != numberCheckValue)
                    {
                        return true;
                    }
                    break;
                case ">=":
                    if (numberFieldValue >= numberCheckValue)
                    {
                        return true;
                    }
                    break;
                case "<=":
                    if (numberFieldValue <= numberCheckValue)
                    {
                        return true;
                    }
                    break;
                case ">":
                    if (numberFieldValue > numberCheckValue)
                    {
                        return true;
                    }
                    break;
                case "<":
                    if (numberFieldValue < numberCheckValue)
                    {
                        return true;
                    }
                    break;
            }

            return false;
        }

        public static string GetFieldValue(SalesOrder salesOrder, AdminField field)
        {
            string fieldValue = "";
            switch (field.TableID)
            {
                case 5: //Market
                    fieldValue = AdminField.GetFieldData(salesOrder.MarketID, field.FieldID, true);
                   break;
                case 16: //SalesOrder
                    fieldValue = AdminField.GetFieldData(salesOrder.SalesOrderID, field.FieldID, true);                    
                    break;
                case 1: //Project
                    salesOrder.LoadProjects();

                    if (salesOrder.projectList.Length > 0)
                    {
                        fieldValue = AdminField.GetFieldData(salesOrder.projectList[0].ProjectID, field.FieldID, true);
                    }                                   
                    break;
                case 9://station
                    fieldValue = AdminField.GetFieldData(salesOrder.StationID, field.FieldID, true);
                    break;
                case 17: //format
                    fieldValue = AdminField.GetFieldData(salesOrder.FormatID, field.FieldID, true);
                    break;
                case 39://projectype
                    fieldValue = AdminField.GetFieldData(salesOrder.ProjectTypeID, field.FieldID, true);
                    break;
                case 242://Years
                    fieldValue = salesOrder.SalesOrderYear.ToString();
                    break;
            }

            return fieldValue;
        }
        public static SalesOrder[] CreateReport(int customReportID)
        {
            CustomReport customReport = new CustomReport(customReportID);
            CustomReportField[] fieldList = CustomReportField.List(customReport.CustomReportID);
            CustomReportFilter[] filterList = CustomReportFilter.List(customReport.CustomReportID);
            AdminField[] adminFieldList = AdminField.List(0);
            Market[] marketList = Market.ListWithProjects();
            Station[] stationList = Station.ListWithProjects();
            ProjectType[] projectTypeList = ProjectType.List();
            Format[] formatList = Format.ListWithProjects();

            //get the initial salesorder list to start the process
            SalesOrder[] salesOrderList = GetInitialSalesOrderList(customReport.AllowDeepDives);


            for (int salesOrderCounter = 0; salesOrderCounter < salesOrderList.Length; salesOrderCounter++)
            {
                SalesOrder salesOrder = salesOrderList[salesOrderCounter];
                salesOrder.FilterRecord = false;
                salesOrder.TagFormat(formatList);
                salesOrder.TagMarket(marketList);
              //  salesOrder.TagProjecType(projectTypeList);
                salesOrder.TagStation(stationList);

                for (int filterCounter = 0; filterCounter < filterList.Length; filterCounter++)
                {
                    CustomReportFilter filter = filterList[filterCounter];
                    filter.FilterValid = true;

                    for (int filterOptionCounter = 0; filterOptionCounter < filter.FilterOptionList.Length; filterOptionCounter++)
                    {
                        CustomReportFilterOption filterOption = filter.FilterOptionList[filterOptionCounter];
                        CustomReportField customReportField = new CustomReportField(filterOption.CustomReportFieldID);

                        //let's find the field
                        AdminField field = AdminField.Find(adminFieldList, customReportField.FieldID);
                        AdminFieldType adminFieldType = new AdminFieldType(field.FieldTypeID);

                        //get the value of the field from the sales order
                        string fieldValue = "";
                        switch (field.TableID)
                        {
                            case 5: //Market
                                if (adminFieldType.AdminDataTypeID == 4) //linked Table
                                {
                                    fieldValue = salesOrder.SalesOrderID.ToString();
                                    adminFieldType.AdminDataTypeID = 1;
                                }
                                else
                                {
                                    fieldValue = Data.GetData(field.TableID, field.FieldName, salesOrder.MarketID);
                                }
                                break;
                            case 16: //SalesOrder
                                fieldValue = AdminField.GetFieldValue(salesOrder, field.FieldName);
                                break;
                            case 1: //Project
                                salesOrder.LoadProjects();
                                if (adminFieldType.AdminDataTypeID == 4) //linked Table
                                {
                                    fieldValue = salesOrder.SalesOrderID.ToString();
                                    adminFieldType.AdminDataTypeID = 1;
                                }
                                else
                                {
                                    if (salesOrder.projectList.Length > 0)
                                    {
                                        fieldValue = Data.GetData(field.TableID, field.FieldName, salesOrder.projectList[0].ProjectID);
                                    }
                                }
                                break;
                            case 9://station
                                if (adminFieldType.AdminDataTypeID == 4) //linked Table
                                {
                                    fieldValue = salesOrder.StationID.ToString();
                                    adminFieldType.AdminDataTypeID = 1;
                                }
                                else
                                {
                                    fieldValue = Data.GetData(field.TableID, field.FieldName, salesOrder.StationID);
                                }
                                break;
                            case 17: //format
                                if (adminFieldType.AdminDataTypeID == 4) //linked Table
                                {
                                    fieldValue = salesOrder.FormatID.ToString();
                                    adminFieldType.AdminDataTypeID = 1;
                                }
                                else
                                {
                                    fieldValue = Data.GetData(field.TableID, field.FieldName, salesOrder.FormatID);
                                }
                                break;
                            case 39://projectype
                                if (adminFieldType.AdminDataTypeID == 4) //linked Table
                                {
                                    fieldValue = salesOrder.ProjectTypeID.ToString();
                                    adminFieldType.AdminDataTypeID = 1;
                                }
                                else
                                {
                                    fieldValue = Data.GetData(field.TableID, field.FieldName, salesOrder.ProjectTypeID);
                                }                                                              
                                break;
                            case 242://Years
                                fieldValue = salesOrder.SalesOrderYear.ToString();                                    
                                break;
                        }
                        

                        bool optionValid = false;
                        switch (adminFieldType.AdminDataTypeID)
                        {
                            case 1: //number                           
                                optionValid = FilterValidNumber(fieldValue, filterOption.FilterValue, filterOption.Operator);
                                break;
                            case 2: //text
                                optionValid = FilterValidNumber(fieldValue, filterOption.FilterValue, filterOption.Operator);
                                break;
                            case 3: //date
                                optionValid = FilterValidDate(fieldValue, filterOption.FilterValue, filterOption.Operator);
                                break;
                            case 4: //linked table
                                optionValid = FilterValidNumber(fieldValue, filterOption.FilterValue, filterOption.Operator);
                                break;

                        }

                        //if at any time one of the options is not valid
                        //then the current filter isn't valide
                        if (!optionValid)
                        {
                            filter.FilterValid = false;
                            break; //don't need to compare anymore
                        }
                    }

                    //if the current filter is valid, then the sales order is valid
                    //and we no longer need to check the other filters (OR logic)
                    if (filter.FilterValid)
                    {
                        salesOrder.FilterRecord = true;
                        break; //we don't need to do anything else for this sales Order

                    }
                }
            }

            //filter out all the bad (keeep the good) you should have your list
            salesOrderList = Array.FindAll(salesOrderList, x => x.FilterRecord == true);


            //get the report
            // CustomReport
            return salesOrderList;

        }
        /************************************************************************************************/

        /************************************************************************************************/
        /************************************************************************************************/
        public class CustomReportField
        {
            /************************************************************************************************/
            public const int MasterTableID = 300;

            public int CustomReportFieldID = 0;
            public int CustomReportID = 0;
            public int FieldID = 0;
            public int ShowOrder = 0;            
            /************************************************************************************************/

            /************************************************************************************************/
            public CustomReportField() { }
            public CustomReportField(int customReportFieldID)
            {
                this.Load(customReportFieldID);
            }
            private void Load(int customReportFieldID)
            {
                string localFunction = "CustomReportFields.Load()";
                DatabaseConnect data = new DatabaseConnect();
                DataTable dt = null;

                try
                {

                    data.StoredProcedure = "CustomReport_Process";
                    data.AddParam("@Type", "custom-report-field-information");
                    data.AddParam("@CustomReportFieldID", customReportFieldID);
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
                    log.AddNote("CustomReportFieldID", customReportFieldID);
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
                    this.CustomReportFieldID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "CustomReportFieldID", function));
                    this.CustomReportID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "CustomReportID", function));
                    this.FieldID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "FieldID", function));
                    this.ShowOrder = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "ShowOrder", function));                   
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

                CMM.Data.UpdateField(CustomReportField.MasterTableID, fieldName, this.CustomReportFieldID, fieldValue);
            }
            public static void Update(int customReportFieldID, string fieldName, object fieldValue, bool trackChanges = false)
            {
                CustomReportField customReportField = new CustomReportField(customReportFieldID);
                customReportField.Update(fieldName, fieldValue, trackChanges);
            }
            public void Add()
            {
                string localFunction = "CustomReportFields.Add";
                DatabaseConnect data = new DatabaseConnect();
                try
                {

                    data.StoredProcedure = "CustomReport_Process";
                    data.AddParam("@Type", "custom-report-field-add");
                    data.AddParam("@CustomReportID", this.CustomReportID);
                    this.CustomReportFieldID = Functions.cmm_cint(data.NewID(true));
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
                if (this.CustomReportID == 0)
                {
                    return JSON.jsonWrite(false, "Couldn't get Report ID");
                }

                if (this.FieldID == 0)
                {
                    return JSON.jsonWrite(false, "Please select a valid field");
                }
                #endregion

                //now add the record
                this.Add();

                //make sure we got the record added
                if (this.CustomReportFieldID == 0)
                {
                    return JSON.jsonWrite(false, "There was a problem adding the field");
                }

                //let's update
                this.Update("FieldID", this.FieldID);

                //let's reorder
                this.ReOrder();

                //return the record id
                return JSON.jsonWrite(true, this.CustomReportFieldID.ToString());

            }
            public static string Remove(int customReportFieldID)
            {
                CustomReportField customReportField = new CustomReportField(customReportFieldID);
                return customReportField.Remove();
            }
             public string Remove()
            {
                string localFunction = "CustomReportField.Remove()";
                DatabaseConnect data = new DatabaseConnect();

                try
                {

                    data.StoredProcedure = "CustomReport_Process";
                    data.AddParam("@Type", "custom-report-field-remove");
                    data.AddParam("@CustomReportFieldID", this.CustomReportFieldID);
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

                //reorder
                ReOrder(this.CustomReportID);
                return JSON.jsonWrite(true, "");

            }
            public static void ReOrder(int customReportID)
            {
                string localFunction = "CustomReportField.ReOrder()";

                DatabaseConnect data = new DatabaseConnect();
                try
                {

                    data.StoredProcedure = "CustomReport_Process";
                    data.AddParam("@Type", "custom-report-field-reorder");
                    data.AddParam("@CustomReportID", customReportID);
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
                ReOrder(this.CustomReportID);
            }
            public static string Sort(int customReportID, string customReportFieldIDList)
            {
                string[] arrayCustomReportFieldID = Functions.Split(customReportFieldIDList);

                int showOrder = 0;
                for (int counter = 0; counter < arrayCustomReportFieldID.Length; counter++)
                {
                    int customReportFieldID = CMM.Functions.cmm_cint(arrayCustomReportFieldID[counter]);
                    showOrder++;
                    CustomReportField.Update(customReportFieldID, "ShowOrder", showOrder);
                }

                ReOrder(customReportID);

                return JSON.jsonWrite(true, "Done");

            }
            /************************************************************************************************/

            /************************************************************************************************/
            public static CustomReportField[] List(int customReportID, bool allowFilterOnly = false)
            {
                string localFunction = "CustomReportField.List";
                CustomReportField[] list = new CustomReportField[0];
                DatabaseConnect data = new DatabaseConnect();
                System.Data.DataTable dt = null;
                int counter = 0;

                try
                {

                    data.StoredProcedure = "CustomReport_Process";
                    data.AddParam("@Type", "custom-report-field-list");
                    data.AddParam("@CustomReportID", customReportID);
                    data.AddParam("@AllowFilterOnly", Functions.CBoolToNumber(allowFilterOnly));
                    dt = data.GetData(true, localFunction);
                    list = new CustomReportField[dt.Rows.Count];
                    foreach (DataRow row in dt.Rows)
                    {
                        list[counter] = new CustomReportField();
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
            public static DropDownData[] DropDown(int customReportID, bool allowFilterOnly = false)
            {
                DropDownData[] dropDownList = null;
                CustomReportField[] customReportFieldList = CustomReportField.List(customReportID, allowFilterOnly);

                int recordCounter = 0;

                dropDownList = new DropDownData[customReportFieldList.Length];
                recordCounter = 0;

                for (int counter = 0; counter < customReportFieldList.Length; counter++)
                {
                    CustomReportField customReportField = customReportFieldList[counter];
                    AdminField adminField = new AdminField(customReportField.FieldID);

                    dropDownList[recordCounter] = new DropDownData();
                    dropDownList[recordCounter].DropDownValue = customReportField.CustomReportFieldID.ToString();
                    dropDownList[recordCounter].DropDownDescription = adminField.FieldLabel;
                    recordCounter++;
                }

                return dropDownList;

            }
            /************************************************************************************************/
        }

        /************************************************************************************************/
        /************************************************************************************************/
        public class CustomReportFilter
        {
            /************************************************************************************************/
            public const int MasterTableID = 298;

            public int CustomReportFilterID = 0;
            public int CustomReportID = 0;

            //Additional Options
            public CustomReportFilterOption[] FilterOptionList = null;

            //for processing
            public bool FilterValid = true;
            /************************************************************************************************/

            /************************************************************************************************/
            public CustomReportFilter() { }
            public CustomReportFilter(int customReportFilterID)
            {
                this.Load(customReportFilterID);
            }
            private void Load(int customReportFilterID)
            {
                string localFunction = "CustomReportFilter.Load()";

                DatabaseConnect data = new DatabaseConnect();
                DataTable dt = null;

                try
                {

                    data.StoredProcedure = "CustomReport_Process";
                    data.AddParam("@Type", "custom-report-filter-information");
                    data.AddParam("@customReportFilterID", customReportFilterID);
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
                    log.AddNote("customReportFieldID", customReportFilterID);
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
                    this.CustomReportFilterID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "CustomReportFilterID", function));
                    this.CustomReportID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "CustomReportID", function));
                    //load the options
                    this.FilterOptionList = CustomReportFilterOption.List(this.CustomReportFilterID);
                    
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

                CMM.Data.UpdateField(CustomReportFilter.MasterTableID, fieldName, this.CustomReportFilterID, fieldValue);
            }
            public static void Update(int customReportFilterID, string fieldName, object fieldValue, bool trackChanges = false)
            {
                CustomReportFilter customReportFilter = new CustomReportFilter(customReportFilterID);
                customReportFilter.Update(fieldName, fieldValue, trackChanges);
            }
            public void Add()
            {
                DatabaseConnect data = new DatabaseConnect();
                try
                {

                    data.StoredProcedure = "CustomReport_Process";
                    data.AddParam("@Type", "custom-report-filter-add");
                    data.AddParam("@CustomReportID", this.CustomReportID);
                    this.CustomReportFilterID = Functions.cmm_cint(data.NewID(true));
                }
                catch (Exception ex)
                {

                    Log log = new Log("CustomReportFilter.Add()", Functions.WebsiteRootLocation());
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

                //validated
                #region
                if (this.CustomReportID == 0)
                {
                    return JSON.jsonWrite(false, "Couldn't get a valid Report ID");

                }
                #endregion


                if (this.CustomReportFilterID == 0)
                {
                    //add
                    this.Add();
                }                                               

                //make sure it was added
                if (this.CustomReportFilterID == 0)
                {
                    return JSON.jsonWrite(false, "There was a problem adding the filter");
                }

                CustomReportFilterOption addCustomReportFilterOption = new CustomReportFilterOption();
                addCustomReportFilterOption.CustomReportFilterID = this.CustomReportFilterID;
                addCustomReportFilterOption.Operator = CMM.Functions.FormData("Operator");
                addCustomReportFilterOption.FilterValue = CMM.Functions.FormData("FilterValue");
                addCustomReportFilterOption.CustomReportFilterType = CMM.Functions.cmm_cint(CMM.Functions.FormData("CustomReportFilterType"));
                addCustomReportFilterOption.CustomReportFieldID = CMM.Functions.cmm_cint(CMM.Functions.FormData("CustomReportFieldID"));
                addCustomReportFilterOption.Validate();
                addCustomReportFilterOption.Add();

                return JSON.jsonWrite(true, this.CustomReportFilterID.ToString());

            }
             public string Remove()
            {
                return Remove(this.CustomReportFilterID);
            }
            public static string Remove(int customReportFilterID)
            {
                string localFunction = "CustomReportFilter.Remove";
                DatabaseConnect data = new DatabaseConnect();
                try
                {

                    data.StoredProcedure = "CustomReport_Process";
                    data.AddParam("@Type", "custom-report-filter-remove");
                    data.AddParam("@customReportFilterID", customReportFilterID);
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
            /************************************************************************************************/

            /************************************************************************************************/
            public static CustomReportFilter[] List(int customReportID)
            {
                string localFunction = "CustomReport.List";
                CustomReportFilter[] list = new CustomReportFilter[0];
                DatabaseConnect data = new DatabaseConnect();
                System.Data.DataTable dt = null;
                int counter = 0;

                try
                {

                    data.StoredProcedure = "CustomReport_Process";
                    data.AddParam("@Type", "custom-report-filter-list");
                    data.AddParam("@CustomReportID", customReportID);
                    dt = data.GetData(true, localFunction);
                    list = new CustomReportFilter[dt.Rows.Count];
                    foreach (DataRow row in dt.Rows)
                    {
                        list[counter] = new CustomReportFilter();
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
        }

        /************************************************************************************************/
        /************************************************************************************************/
        public class CustomReportFilterOption
        {
            /************************************************************************************************/
            public const int MasterTableID = 301;

            public int CustomReportFilterOptionID = 0;
            public int CustomReportFilterID = 0;
            public int CustomReportFilterType = 0;
            public string FilterValue = "";
            public int CustomReportFieldID = 0;
            public string Operator = "";
            /************************************************************************************************/

            /************************************************************************************************/
            public CustomReportFilterOption() { }
            public CustomReportFilterOption(int customReportFilterOptionID)
            {
                this.Load(customReportFilterOptionID);
            }
            private void Load(int customReportFilterOptionID)
            {
                string localFunction = "CustomReportFilterOption.Load()";

                DatabaseConnect data = new DatabaseConnect();
                DataTable dt = null;

                try
                {

                    data.StoredProcedure = "CustomReport_Process";
                    data.AddParam("@Type", "custom-report-filter-option-information");
                    data.AddParam("@CustomReportFilterOptionID", customReportFilterOptionID);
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
                    log.AddNote("customReportFilterOptionID", customReportFilterOptionID);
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
                    this.CustomReportFilterOptionID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "CustomReportFilterOptionID", function));
                    this.CustomReportFilterID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "CustomReportFilterID", function));
                    this.FilterValue = DatabaseConnect.DataRowField(row, "FilterValue", function);
                    this.CustomReportFilterType = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "CustomReportFilterType", function));
                    this.Operator = DatabaseConnect.DataRowField(row, "Operator", function);
                    this.CustomReportFieldID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "CustomReportFieldID", function));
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

                CMM.Data.UpdateField(CustomReportFilterOption.MasterTableID, fieldName, this.CustomReportFilterOptionID, fieldValue);
            }
            public static void Update(int customReportFilterOptionID, string fieldName, object fieldValue, bool trackChanges = false)
            {
                CustomReportFilterOption customReportFilterOption = new CustomReportFilterOption(customReportFilterOptionID);
                customReportFilterOption.Update(fieldName, fieldValue, trackChanges);
            }
            public void Add()
            {
                DatabaseConnect data = new DatabaseConnect();
                try
                {

                    data.StoredProcedure = "CustomReport_Process";
                    data.AddParam("@Type", "custom-report-filter-option-add");
                    data.AddParam("@CustomReportFilterID", this.CustomReportFilterID);
                    this.CustomReportFilterOptionID = Functions.cmm_cint(data.NewID(true));
                }
                catch (Exception ex)
                {

                    Log log = new Log("CustomReportFilterOption.Add()", Functions.WebsiteRootLocation());
                    log.AddNote("Error", ex.Message);
                    log.sendEmail = true;
                    log.ErrorLog();
                    
                }
                finally
                {
                    data.Dispose();
                }

                if (this.CustomReportFilterOptionID > 0)
                {
                    //otherwise we are good, so update
                    this.Update("FilterValue", this.FilterValue);
                    this.Update("Operator", this.Operator);
                    this.Update("CustomReportFilterType", this.CustomReportFilterType);
                    this.Update("CustomReportFieldID", this.CustomReportFieldID);
                }


            }
            public string Validate()
            {
                return JSON.jsonWrite(true, "");

            }
             public string Remove()
            {
                return Remove(this.CustomReportFilterOptionID);
            }
            public static string Remove(int customReportFilterOptionID)
            {
                DatabaseConnect data = new DatabaseConnect();
                try
                {

                    data.StoredProcedure = "CustomReport_Process";
                    data.AddParam("@Type", "custom-report-filter-option-remove");
                    data.AddParam("@customReportFilterOptionID", customReportFilterOptionID);
                    data.Execute();
                }
                catch (Exception ex)
                {

                    Log log = new Log("CustomReportFilterOption.Remove", Functions.WebsiteRootLocation());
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
            /************************************************************************************************/

            /************************************************************************************************/
            public static CustomReportFilterOption[] List(int customReportFilterID)
            {
                string localFunction = "CustomReportFilterOption.List";
                CustomReportFilterOption[] list = new CustomReportFilterOption[0];
                DatabaseConnect data = new DatabaseConnect();
                System.Data.DataTable dt = null;
                int counter = 0;

                try
                {

                    data.StoredProcedure = "CustomReport_Process";
                    data.AddParam("@Type", "custom-report-filter-option-list");
                    data.AddParam("@CustomReportFilterID", customReportFilterID);
                    dt = data.GetData(true, localFunction);
                    list = new CustomReportFilterOption[dt.Rows.Count];
                    foreach (DataRow row in dt.Rows)
                    {
                        list[counter] = new CustomReportFilterOption();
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
            public string WriteOption()
            {
                string writeOption = "";
                string operatorText = "";
                string writeFilterValue = this.FilterValue;

                CustomReportField customReportField = new CustomReportField(this.CustomReportFieldID);
                AdminField field = new AdminField(customReportField.FieldID);

                //if it's a main table field
                if (field.FieldTypeID == AdminFieldType.FIELD_TYPE_TEXT_MAIN_TABLE)
                {
                    writeFilterValue = Data.GetData(field.TableID, field.FieldName, CMM.Functions.cmm_cint(this.FilterValue));

                }

                switch (this.Operator)
                {
                    case ">":
                        operatorText = "is Greater than";
                        writeOption += field.FieldLabel;
                        writeOption += " " + operatorText;
                        writeOption += " " + writeFilterValue + "<br>";
                        break;
                    case ">=":
                        operatorText = "is Greater than or Equal To";
                        writeOption += field.FieldLabel;
                        writeOption += " " + operatorText;
                        writeOption += " " + writeFilterValue + "<br>";
                        break;
                    case "<":
                        operatorText = "is Less than";
                        writeOption += field.FieldLabel;
                        writeOption += " " + operatorText;
                        writeOption += " " + writeFilterValue + "<br>";
                        break;
                    case "<=":
                        operatorText = "is Less than or Equal To";
                        writeOption += field.FieldLabel;
                        writeOption += " " + operatorText;
                        writeOption += " " + writeFilterValue + "<br>";
                        break;
                    case "=":
                        operatorText = "is Equal To";
                        writeOption += field.FieldLabel;
                        writeOption += " " + operatorText;
                        writeOption += " " + writeFilterValue + "<br>";
                        break;
                    case "!=":
                        operatorText = "is Not Equal To";
                        writeOption += field.FieldLabel;
                        writeOption += " " + operatorText;
                        writeOption += " " + writeFilterValue + "<br>";
                        break;
                    case "Contains":
                        operatorText = "Contains";
                        writeOption += field.FieldLabel;
                        writeOption += " " + operatorText;
                        writeOption += " " + writeFilterValue + "<br>";
                        break;
                    case "Does Not Contain":
                        operatorText = "Does Not Contain";
                        writeOption += field.FieldLabel;
                        writeOption += " " + operatorText;
                        writeOption += " " + writeFilterValue + "<br>";
                        break;
                    case "Blank":
                        operatorText = "is Blank";
                        writeOption += field.FieldLabel;
                        writeOption += " " + operatorText;
                        writeOption += " " + writeFilterValue + "<br>";
                        break;
                    case "Not Blank":
                        operatorText = "is Not Blank";
                        writeOption += field.FieldLabel;
                        writeOption += " " + operatorText;
                        writeOption += " " + writeFilterValue + "<br>";
                        break;
                    case "DaysInFuture":
                        operatorText = "is " + writeFilterValue + " Days In The Future";
                        writeOption += field.FieldLabel;
                        writeOption += " " + operatorText;
                        break;
                    case "DaysInPast":
                        operatorText = "is " + writeFilterValue + " Days In The Past";
                        writeOption += field.FieldLabel;
                        writeOption += " " + operatorText;
                      break;
                    case "Today":
                        operatorText = "is Today";
                        writeOption += field.FieldLabel;
                        writeOption += " " + operatorText;
                        break;
                    default:
                        operatorText = "ERROR";
                        break;
                }

         

                return writeOption;
            }
            /************************************************************************************************/
        }
    }


}
