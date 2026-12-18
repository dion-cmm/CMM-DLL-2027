using System;
using System.Data;
namespace CMM
{
    public class ChangeLog
    {
      
        public int ChangeLogID = 0;
        public int UniqueID = 0;
        public int FieldID = 0;
         public string DataBefore = "";
         public string DataAfter = "";
         public string DateChanged = null;
         public string ChangedBy = "";

        public ChangeLog() { }

        public void LoadRecord(DataRow row)
        {
            try
            {
                this.ChangeLogID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "ChangeLogID", "ChangeLog.LoadData"));
                this.UniqueID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "UniqueID", "ChangeLog.LoadData"));
                this.FieldID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "FieldID", "ChangeLog.LoadData"));
                this.DataBefore = DatabaseConnect.DataRowField(row, "DataBefore", "ChangeLog.LoadData");
                this.DataAfter = DatabaseConnect.DataRowField(row, "DataAfter", "ChangeLog.LoadData");
                this.DateChanged = DatabaseConnect.DataRowField(row, "DateChanged", "ChangeLog.LoadData");
                this.ChangedBy = DatabaseConnect.DataRowField(row, "ChangedBy", "ChangeLog.LoadData");

            }
            catch (Exception ex)
            {
                //*****************************************************

                //*****************************************************
                Log log = new Log("ChangeLog.LoadRecord", Functions.WebsiteRootLocation());
                log.AddNote("Error", ex.Message);
                log.sendEmail = true;
                log.ErrorLog();
                
            }
        }

        public static string BuildChangeLog(int fieldID, int uniqueID)
        {
            AdminField field = new AdminField(fieldID);
            ChangeLog[] changeLogList = List(fieldID, uniqueID);
            string returnLog = "";

            for (int counter = 0; counter < changeLogList.Length; counter++)
            {
                ChangeLog changeLog = changeLogList[counter];
                string beforeData = "";
                string afterData = "";

                returnLog += "<strong>By: </strong>" + changeLog.ChangedBy + "<br>";
                returnLog += "<strong>Date/Time: </strong>" + changeLog.DateChanged + "<br>";

                beforeData = field.FormatData(changeLog.DataBefore, uniqueID);
                afterData = field.FormatData(changeLog.DataAfter, uniqueID);

                returnLog += "<strong>Before: </strong>" + beforeData + "<br>";
                returnLog += "<strong>After: </strong>" + afterData + "<br>";
                returnLog += "<hr>";
            }

            if (string.IsNullOrEmpty(returnLog))
            {
                returnLog = "<div class=\"text-center\"><strong>No Changes Have Been Logged</strong></div>";
            }

            return returnLog;
        }
        public static ChangeLog[] List(int fieldID, int uniqueID)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            ChangeLog[] changeLogList = null;
            int counter = 0;

            try
            {

                data.StoredProcedure = "ChangeLog_Process";
                data.AddParam("@Type", "changelog-list");
                data.AddParam("@UniqueID", uniqueID);
                data.AddParam("@FieldID", fieldID);
                dt = data.GetData(true, "ChangeLog.List");
                changeLogList = new ChangeLog[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    changeLogList[counter] = new ChangeLog();
                    changeLogList[counter].LoadRecord(row);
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

            return changeLogList;
        }

        public static void CleanUp()
        {
            int numMonths = Functions.cmm_cint(GlobalSettings.GetValue(247));

            DatabaseConnect data = new DatabaseConnect();          
            try
            {

                data.StoredProcedure = "ChangeLog_Process";
                data.AddParam("@Type", "changelog-clean");
                data.AddParam("@NumMonths", numMonths);
                data.Execute();
            }
            catch
            {

            }
            finally
            {
                data.Dispose();
            }
        }
    }
}
