using System;
using System.Data;
namespace CMM
{
    public class SalesOrderWidget
    {
        /************************************************************************************************/
        public const int MasterTableID = 649;
        /************************************************************************************************/

        /************************************************************************************************/
        // Fields
        /************************************************************************************************/
        #region
        public int SalesOrderWidgetID = 0;
        public string SalesOrderWidgetName = "";
        public int SalesOrderWidgetColumns = 0;
        public string SalesOrderWidgetDescription = "";

        #endregion
        /************************************************************************************************/

        /************************************************************************************************/
        // Loaders
        /************************************************************************************************/
        #region
        public SalesOrderWidget() { }
       
        public SalesOrderWidget(int salesOrderWidgetID)
        {
            string localFunction = "SalesOrderWidget.Load()";

            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;            

            try
            {

                data.StoredProcedure = "SalesOrderWidget_Process";
                data.AddParam("@Type", "sales-order-widget-information");
                data.AddParam("@salesOrderWidgetID", salesOrderWidgetID);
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
            try
            {
                this.SalesOrderWidgetID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "SalesOrderWidgetID", function));
                this.SalesOrderWidgetName = DatabaseConnect.DataRowField(row, "SalesOrderWidgetName", function);
                this.SalesOrderWidgetDescription = DatabaseConnect.DataRowField(row, "SalesOrderWidgetDescription", function);
                this.SalesOrderWidgetColumns = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "SalesOrderWidgetColumns", function));
            }
            catch (Exception ex)
            {
                Log log = new Log(function, Functions.WebsiteRootLocation());
                log.AddNote("Error", ex.Message);
                log.sendEmail = true;
                log.ErrorLog();
                
            }
        }
        #endregion
        /************************************************************************************************/

        /************************************************************************************************/
        // Add/Update/Remove
        /************************************************************************************************/
        #region
        public void Update(string fieldName, object fieldValue, bool trackChanges = false)
        {
            CMM.Data.UpdateField(SalesOrderWidget.MasterTableID, fieldName, this.SalesOrderWidgetID, fieldValue);
        }
        public static void Update(int salesOrderWidgetID, string fieldName, object fieldValue, bool trackChanges = false)
        {
            SalesOrderWidget record = new SalesOrderWidget(salesOrderWidgetID);
            record.Update(fieldName, fieldValue, trackChanges);
        }
        public void Add()
        {
            DatabaseConnect data = new DatabaseConnect();
            try
            {

                data.StoredProcedure = "SalesOrderWidget_Process";
                data.AddParam("@Type", "sales-order-widget-add");
                data.AddParam("@SalesOrderWidgetName", this.SalesOrderWidgetName);
                this.SalesOrderWidgetID = Functions.cmm_cint(data.NewID(true));
            }
            catch (Exception ex)
            {

                Log log = new Log("SalesOrderWidget.Add()", Functions.WebsiteRootLocation());
                log.AddNote("Error", ex.Message);
                log.sendEmail = true;
                log.ErrorLog();
                
            }
            finally
            {
                data.Dispose();
            }

        }
        public static string Remove(int salesOrderWidgetID)
        {

            DatabaseConnect data = new DatabaseConnect();
            try
            {
                data.StoredProcedure = "SalesOrderWidget_Process";
                data.AddParam("@Type", "sales-order-widget-remove");
                data.AddParam("@SalesOrderWidgetID", salesOrderWidgetID);
                data.Execute();
            }
            catch (Exception ex)
            {

                Log log = new Log("SalesOrderWidget.Remove()", Functions.WebsiteRootLocation());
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
            return Remove(this.SalesOrderWidgetID);
        }
        #endregion

        /************************************************************************************************/

        /************************************************************************************************/
        public static SalesOrderWidget[] List()
        {
            string localFunction = "SalesOrderWidget.List";
            SalesOrderWidget[] list = new SalesOrderWidget[0];
            DatabaseConnect data = new DatabaseConnect();
            System.Data.DataTable dt = null;
            int counter = 0;

            try
            {

                data.StoredProcedure = "SalesOrderWidget_Process";
                data.AddParam("@Type", "sales-order-widget-list");
                dt = data.GetData(true, localFunction);
                list = new SalesOrderWidget[dt.Rows.Count];
                foreach (DataRow row in dt.Rows)
                {
                    list[counter] = new SalesOrderWidget();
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
        public static SalesOrderWidget Find(SalesOrderWidget[] salesOrderWidgetList, int salesOrderWidgetID)
        {
            for (int counter = 0; counter < salesOrderWidgetList.Length; counter++)
            {
                CMM.SalesOrderWidget salesOrderWidget = salesOrderWidgetList[counter];
                if (salesOrderWidget.SalesOrderWidgetID == salesOrderWidgetID)
                {
                    return salesOrderWidget;
                }
            }

            SalesOrderWidget noSalesOrderWidget = new SalesOrderWidget();
            return noSalesOrderWidget;
        }
        /************************************************************************************************/

    }


}
