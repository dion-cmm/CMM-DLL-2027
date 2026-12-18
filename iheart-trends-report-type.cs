using System;
using System.Data;
namespace CMM
{
    public class IHeartTrendReportType
    {

        #region

        public const int MasterTableID = 600;


        public int IHeartTrendReportTypeID = 0;
        public string IHeartTrendReportTypeName = "";
        public string IHeartTrendReportTypeFileName = "";
        public int TallyReportGroupID = 0;
        public string AddedBy = "";
        public string DateAdded = null;
        public string RemovedBy = "";
        public string DateRemoved = null;


        //
        public bool ValidRecord = false;
        #endregion

        #region

        public IHeartTrendReportType()
        {

        }
        public IHeartTrendReportType(int iHeartTrendsReportTypeID)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            string localFunction = "IHeartTrendReportType(int)";
            try
            {

                data.StoredProcedure = "IHeartTrendReportType_Process";
                data.AddParam("@Type", "iheart-trends-report-type-information");
                data.AddParam("@IHeartTrendReportTypeID", iHeartTrendsReportTypeID);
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
                log.AddNote("IHeartTrendReportTypeID", iHeartTrendsReportTypeID);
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
        #endregion


        #region       
        public void LoadRecord(DataRow row)
        {
            try
            {
                this.IHeartTrendReportTypeID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "IHeartTrendReportTypeID"));
                this.TallyReportGroupID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "TallyReportGroupID"));
                this.IHeartTrendReportTypeName = DatabaseConnect.DataRowField(row, "IHeartTrendReportTypeName");
                this.IHeartTrendReportTypeFileName = DatabaseConnect.DataRowField(row, "IHeartTrendReportTypeFileName");
                this.AddedBy = DatabaseConnect.DataRowField(row, "AddedBy");
                this.DateAdded = DatabaseConnect.DataRowField(row, "DateAdded");
                this.RemovedBy = DatabaseConnect.DataRowField(row, "RemovedBy");
                this.DateRemoved = DatabaseConnect.DataRowField(row, "DateRemoved");
            }
            catch (Exception ex)
            {
                Log log = new Log("IHeartTrendReportType.LoadRecord", Functions.WebsiteRootLocation());
                log.AddNote("Error", ex.Message);
                log.sendEmail = true;
                log.ErrorLog();

            }
        }
        public void Update(string fieldName, object fieldValue, bool trackChanges = true)
        {
            //update the data
            CMM.Data.UpdateField(IHeartTrendReportType.MasterTableID, fieldName, this.IHeartTrendReportTypeID, fieldValue);
        }
        public static string Update(int iHeartTrendReportTypeID, string fieldName, object fieldValue)
        {
            IHeartTrendReportType owner = new IHeartTrendReportType(iHeartTrendReportTypeID);
            owner.Update(fieldName, fieldValue);
            return CMM.JSON.jsonWrite(true, "success");
        }

        public static IHeartTrendReportType[] List()
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            IHeartTrendReportType[] ownerList = null;
            int counter = 0;

            try
            {

                data.StoredProcedure = "IHeartTrendReportType_Process";
                data.AddParam("@Type", "iheart-trends-report-type-list");
                dt = data.GetData(true, "IHeartTrendReportType.List");
                ownerList = new IHeartTrendReportType[dt.Rows.Count];
                foreach (DataRow row in dt.Rows)
                {
                    ownerList[counter] = new IHeartTrendReportType();
                    ownerList[counter].LoadRecord(row);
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

            return ownerList;

        }
        #endregion

    } //class 
}   //namespcae CMM