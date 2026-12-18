using System;
using System.Data;
using System.IO;

namespace CMM
{
    public class Widget
    {
        //for updating
        /*************************************************************************/
        private const int MasterTableID = 308;

        /*************************************************************************/
        public int WidgetID = 0;
        public string WidgetName = "";
        /*************************************************************************/

        /*************************************************************************/
        public Widget() { }
        public Widget(int widgetID)
        {
            string localFunction = "Widget(widgetID)";

            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;

            try
            {

                data.StoredProcedure = "AdminWidget_Process";
                data.AddParam("@Type", "admin-widget-information");
                data.AddParam("@WidgetID", widgetID);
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
                log.AddNote("WidgetID", widgetID);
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
                this.WidgetID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "WidgetID", function));
                this.WidgetName = DatabaseConnect.DataRowField(row, "WidgetName", function);
            }
            catch (Exception ex)
            {
                Log log = new Log("Widget.LoadRecord(" + function + ")", Functions.WebsiteRootLocation());
                log.AddNote("Error", ex.Message);
                log.sendEmail = true;
                log.ErrorLog();

            }
        }
        /*************************************************************************/

        /*************************************************************************/
        public void Update(string fieldName, object fieldValue, bool trackChanges = false)
        {
            CMM.Data.UpdateField(CMM.Widget.MasterTableID, fieldName, this.WidgetID, fieldValue, trackChanges);
        }
        public static string Update(int widgetID, string fieldName, object fieldValue, bool trackChanges = false)
        {
            Widget widget = new Widget(widgetID);
            widget.Update(fieldName, fieldValue, trackChanges);
            return CMM.JSON.jsonWrite(true, "success");
        }
        public string Add()
        {
            DatabaseConnect data = new DatabaseConnect();

            if (string.IsNullOrEmpty(this.WidgetName))
            {
                return CMM.JSON.jsonWrite(false, "You need to enter a widget name");
            }

            try
            {
                data.StoredProcedure = "AdminWidget_Process";
                data.AddParam("@Type", "admin-widget-add");
                data.AddParam("@WidgetName", this.WidgetName);
                this.WidgetID = data.NewID(true);
            }
            catch (Exception ex)
            {
                return CMM.JSON.jsonWrite(false, "There was a problem: " + ex.Message);
            }
            finally
            {
                data.Dispose();
            }

            return "";

        }
        /*************************************************************************/

        /*************************************************************************/
        public static Widget[] List()
        {
            string localFunction = "Widget.List()";

            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            Widget[] theList = new Widget[0];
            int counter = 0;
            try
            {

                data.StoredProcedure = "AdminWidget_Process";
                data.AddParam("@Type", "admin-widget-list");
                dt = data.GetData(true, localFunction);
                theList = new Widget[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    theList[counter] = new Widget();
                    theList[counter].LoadRecord(row, localFunction);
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
                data.Dispose();
            }

            return theList;
        }
        public static DropDownData[] DropDownList(Widget[] theList = null)
        {
            if (theList == null)
            {
                theList = Widget.List();
            }

            int rowCounter = 0;

            DropDownData[] dropDownList = new CMM.DropDownData[theList.Length + 1];

            dropDownList[rowCounter] = new CMM.DropDownData();
            dropDownList[rowCounter].DropDownValue = "0";
            dropDownList[rowCounter].DropDownDescription = "-- Choose One --";


            for (int counter = 0; counter < theList.Length; counter++)
            {
                rowCounter++;
                dropDownList[rowCounter] = new CMM.DropDownData();
                dropDownList[rowCounter].DropDownValue = theList[counter].WidgetID.ToString();
                dropDownList[rowCounter].DropDownDescription = theList[counter].WidgetName;
            }

            return dropDownList;

        }
        public static Widget[] Search(string searchText)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            Widget[] widgetList = null;
            int counter = 0;

            try
            {

                data.StoredProcedure = "AdminWidget_Process";
                data.AddParam("@Type", "admin-widget-search");
                data.AddParam("@SearchText", searchText);
                dt = data.GetData(true, "Widget.Search");
                widgetList = new Widget[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    widgetList[counter] = new Widget();
                    widgetList[counter].LoadRecord(row, "Search");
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

            return widgetList;

        }
        /*************************************************************************/

    }
}
