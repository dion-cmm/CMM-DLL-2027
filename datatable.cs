using System;
using System.Data;

namespace CMM
{
    public class DataTableType
    {

        public int DataTableTypeID = 0;
        public string DataTableTypeName = "";

        public DataTableType() { }
        public DataTableType(int dataTableTypeID)
        {
            string localFunction = "DataTableType(int)";
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;

            try
            {

                data.StoredProcedure = "DataTable_Process";
                data.AddParam("@Type", "datatable-type-information");
                data.AddParam("@DataTableTypeID", dataTableTypeID);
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
            }

        }
        public void LoadRecord(DataRow row)
        {

            try
            {

                this.DataTableTypeID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "DataTableTypeID", "VerbatimType.LoadRecord"));
                this.DataTableTypeName = DatabaseConnect.DataRowField(row, "DataTableTypeName", "VerbatimType.LoadRecord");
            }
            catch (Exception ex)
            {
                Log log = new Log("DataTableType.LoadRecord", Functions.WebsiteRootLocation());
                log.AddNote("Error", ex.Message);
                log.sendEmail = true;
                log.ErrorLog();

            }
        }
        public static DataTableType[] List()
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            DataTableType[] list = null;
            int counter = 0;
            try
            {

                data.StoredProcedure = "DataTable_Process";
                data.AddParam("@Type", "datatable-type-list");
                dt = data.GetData(true, "DataTableType.List");
                list = new DataTableType[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    list[counter] = new DataTableType();
                    list[counter].LoadRecord(row);
                    counter++;
                }
            }
            catch
            {

            }
            finally
            {
            }

            return list;

        }
        public static DropDownData[] DropDownList(DataTableType[] list = null, string headerText = "")
        {
            DropDownData[] dropDownList = null;
            int recordCounter = 0;
            if (list == null)
            {
                list = DataTableType.List();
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
                DataTableType dataTableType = list[counter];
                dropDownList[recordCounter] = new DropDownData();
                dropDownList[recordCounter].DropDownValue = dataTableType.DataTableTypeID.ToString();
                dropDownList[recordCounter].DropDownDescription = dataTableType.DataTableTypeName;
                recordCounter++;
            }

            return dropDownList;

        }
    }
}
