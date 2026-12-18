using System;
using System.Data;

namespace CMM
{
    class ChartType
    {
        public const int CHART_PIE = 1;
        public const int CHART_BAR_HORIZONTAL = 2;
        public const int CHART_BAR_VERTICAL = 3;
        public const int CHART_PIE_3D = 4;

        public int ChartTypeID = 0;
         public string ChartTypeName = "";

        public ChartType() { }
        public ChartType(int chartTypeID)
        {
            string localFunction = "ChartType(int)";
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;

            try
            {

                data.StoredProcedure = "ChartType_Process";
                data.AddParam("@Type", "chartType-information");
                data.AddParam("@ChartTypeID", chartTypeID);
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

                this.ChartTypeID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "ChartTypeID", "VerbatimType.LoadRecord"));
                this.ChartTypeName = DatabaseConnect.DataRowField(row, "ChartTypeName", "VerbatimType.LoadRecord");
            }
            catch (Exception ex)
            {
                Log log = new Log("ChartType.LoadRecord", Functions.WebsiteRootLocation());
                log.AddNote("Error", ex.Message);
                log.sendEmail = true;
                log.ErrorLog();
                
            }
        }
        public static ChartType[] List()
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            ChartType[] list = null;
            int counter = 0;
            try
            {

                data.StoredProcedure = "ChartType_Process";
                data.AddParam("@Type", "ChartType-list");
                dt = data.GetData(true, "ChartType.List");
                list = new ChartType[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    list[counter] = new ChartType();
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
        public static DropDownData[] DropDownList(ChartType[] list = null, string headerText = "")
        {
            DropDownData[] dropDownList = null;
            int recordCounter = 0;
            if (list == null)
            {
                list = ChartType.List();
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
                ChartType ChartType = list[counter];
                dropDownList[recordCounter] = new DropDownData();
                dropDownList[recordCounter].DropDownValue = ChartType.ChartTypeID.ToString();
                dropDownList[recordCounter].DropDownDescription = ChartType.ChartTypeName;
                recordCounter++;
            }

            return dropDownList;

        }
    }
}
