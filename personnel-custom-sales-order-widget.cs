using System;
using System.Data;
namespace CMM
{
    public class PersonnelCustomSalesOrderWidget
    {
        /************************************************************************************************/
        public const int MasterTableID = 650;
        /************************************************************************************************/

        /************************************************************************************************/
        // Fields
        /************************************************************************************************/
        #region
        public int PersonnelCustomSalesOrderWidgetID = 0;
        public int SalesOrderWidgetID = 0;
        public int PersonnelID = 0;
        public int ShowOrder = 0;
        #endregion

        /************************************************************************************************/
        // Loadaers
        /************************************************************************************************/
        #region
        public PersonnelCustomSalesOrderWidget() { }      
        public PersonnelCustomSalesOrderWidget(int personnelCustomSalesOrderWidgetID)
        {
            string localFunction = "PersonnelCustomSalesOrderWidget.Load()";

            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;

            try
            {

                data.StoredProcedure = "PersonnelCustomSalesOrderWidget_Process";
                data.AddParam("@Type", "personnel-custom-sales-order-widget-information");
                data.AddParam("@PersonnelCustomSalesOrderWidgetID", personnelCustomSalesOrderWidgetID);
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
                log.AddNote("PersonnelCustomSalesOrderWidgetID", PersonnelCustomSalesOrderWidgetID);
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
        public PersonnelCustomSalesOrderWidget(int personnelID, int salesOrderWidgetID)
        {
            string localFunction = "PersonnelCustomSalesOrderWidget.Load()";

            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;

            try
            {

                data.StoredProcedure = "PersonnelCustomSalesOrderWidget_Process";
                data.AddParam("@Type", "personnel-custom-sales-order-widget-by-user-widget");
                data.AddParam("@PersonnelID", personnelID);
                data.AddParam("@SalesOrderWidgetID", salesOrderWidgetID);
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
                log.AddNote("PersonnelCustomSalesOrderWidgetID", PersonnelCustomSalesOrderWidgetID);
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
                this.PersonnelCustomSalesOrderWidgetID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "PersonnelCustomSalesOrderWidgetID", function));
                this.PersonnelID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "PersonnelID", function));
                this.ShowOrder = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "ShowOrder", function));
                this.SalesOrderWidgetID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "SalesOrderWidgetID", function));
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
            CMM.Data.UpdateField(PersonnelCustomSalesOrderWidget.MasterTableID, fieldName, this.PersonnelCustomSalesOrderWidgetID, fieldValue);
        }
        public static void Update(int personnelCustomSalesOrderWidgetID, string fieldName, object fieldValue, bool trackChanges = false)
        {
            PersonnelCustomSalesOrderWidget record = new PersonnelCustomSalesOrderWidget(personnelCustomSalesOrderWidgetID);
            record.Update(fieldName, fieldValue, trackChanges);
        }
        public void Add()
        {
            DatabaseConnect data = new DatabaseConnect();
            try
            {
                int userID = Functions.IntranetUserID();

                data.StoredProcedure = "PersonnelCustomSalesOrderWidget_Process";
                data.AddParam("@Type", "personnel-custom-sales-order-widget-add");
                data.AddParam("@SalesOrderWidgetID", this.SalesOrderWidgetID);
                data.AddParam("@PersonnelID", userID
                    );
                this.PersonnelCustomSalesOrderWidgetID = Functions.cmm_cint(data.NewID(true));
            }
            catch (Exception ex)
            {

                Log log = new Log("PersonnelCustomSalesOrderWidget.Add()", Functions.WebsiteRootLocation());
                log.AddNote("Error", ex.Message);
                log.sendEmail = true;
                log.ErrorLog();
                
            }
            finally
            {
                data.Dispose();
            }


            CMM.PersonnelCustomSalesOrderWidget[] widgetList = CMM.PersonnelCustomSalesOrderWidget.List(this.PersonnelID);
            ReOrder(widgetList);
        }
        public static void Add(int salesOrderWidgetID)
        {
            int personnelID = Functions.IntranetUserID();
            CMM.PersonnelCustomSalesOrderWidget personnelCustomSalesOrderWidget = new PersonnelCustomSalesOrderWidget();
            personnelCustomSalesOrderWidget.PersonnelID = personnelID;
            personnelCustomSalesOrderWidget.SalesOrderWidgetID = salesOrderWidgetID;
            personnelCustomSalesOrderWidget.Add();

            ReOrder(personnelID);

        }
        public void Remove()
        {

            DatabaseConnect data = new DatabaseConnect();
            try
            {

                data.StoredProcedure = "PersonnelCustomSalesOrderWidget_Process";
                data.AddParam("@Type", "personnel-custom-sales-order-widget-remove");
                data.AddParam("@PersonnelCustomSalesOrderWidgetID", this.PersonnelCustomSalesOrderWidgetID);
                data.Execute();
            }
            catch (Exception ex)
            {

                Log log = new Log("PersonnelCustomSalesOrderWidget.Remove()", Functions.WebsiteRootLocation());
                log.AddNote("Error", ex.Message);
                log.sendEmail = true;
                log.ErrorLog();
                
            }
            finally
            {
                data.Dispose();
            }

        }
        public static void Remove(int salesOrderWidgetID)
        {
            int personnelID = Functions.IntranetUserID();
            CMM.PersonnelCustomSalesOrderWidget personnelCustomSalesOrderWidget = new PersonnelCustomSalesOrderWidget(personnelID, salesOrderWidgetID);

            personnelCustomSalesOrderWidget.Remove();

            ReOrder(personnelID);
        }
        #endregion

        /************************************************************************************************/
        // REORDER
        /************************************************************************************************/
        #region
        public static void ReOrder(int personnelID)
        {
            CMM.PersonnelCustomSalesOrderWidget[] widgetList = CMM.PersonnelCustomSalesOrderWidget.List(personnelID);
            ReOrder(widgetList);
        }
        public static void ReOrder(string personnelCustomSalesOrderWidgetList)
        {
            string[] widgetArray = Functions.Split(personnelCustomSalesOrderWidgetList);

            int showOrder = 0;

            for (int counter = 0; counter < widgetArray.Length; counter++)
            {
                int personnelCustomSalesOrderWidgetID = Functions.cmm_cint(widgetArray[counter]);
                if (personnelCustomSalesOrderWidgetID > 0)
                {
                    showOrder++;

                    CMM.PersonnelCustomSalesOrderWidget.Update(personnelCustomSalesOrderWidgetID, "ShowOrder", showOrder);
                }
            }

        }
        public static void ReOrder(CMM.PersonnelCustomSalesOrderWidget[] widgetList)
        {

            int showOrder = 0;

            for (int counter = 0; counter < widgetList.Length; counter++)
            {
              CMM.PersonnelCustomSalesOrderWidget widget = widgetList[counter];
                showOrder++;

                widget.Update("ShowOrder", showOrder);
                
            }

        }
        #endregion


        /************************************************************************************************/
        // List
        /************************************************************************************************/
        public static PersonnelCustomSalesOrderWidget[] List(int personnelID)
        {
            string localFunction = "PersonnelCustomSalesOrderWidget.List";
            PersonnelCustomSalesOrderWidget[] list = new PersonnelCustomSalesOrderWidget[0];
            DatabaseConnect data = new DatabaseConnect();
            System.Data.DataTable dt = null;
            int counter = 0;

            try
            {

                data.StoredProcedure = "PersonnelCustomSalesOrderWidget_Process";
                data.AddParam("@Type", "personnel-custom-sales-order-widget-list-by-user");
                data.AddParam("@PersonnelID", personnelID);
                dt = data.GetData(true, localFunction);
                list = new PersonnelCustomSalesOrderWidget[dt.Rows.Count];
                foreach (DataRow row in dt.Rows)
                {
                    list[counter] = new PersonnelCustomSalesOrderWidget();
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


}
