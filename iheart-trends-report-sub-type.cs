using System;
using System.Data;
namespace CMM
{
    public class IHeartTrendReportSubType
    {

        #region

        public const int MasterTableID = 602;


        public int IHeartTrendReportSubTypeID = 0;
        public int IHeartTrendReportTypeID = 0;
        public string IHeartTrendReportTypeSubName = "";
        public string IHeartTrendReportTypeSubFileName = "";
        public string FileName = "";
        public int PDFOrder = 0;
        public int TallyDemoStandardID = 0;
        public string AddedBy = "";
        public string DateAdded = null;
        public string RemovedBy = "";
        public string DateRemoved = null;


        //
        public bool ValidRecord = false;
        #endregion

        #region

        public IHeartTrendReportSubType()
        {

        }
        public IHeartTrendReportSubType(int iHeartTrendsReportSubTypeID)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            string localFunction = "IHeartTrendReportSubType(int)";
            try
            {

                data.StoredProcedure = "IHeartTrendReportSubType_Process";
                data.AddParam("@Type", "iheart-trends-report-sub-type-information");
                data.AddParam("@IHeartTrendReportSubTypeID", iHeartTrendsReportSubTypeID);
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
                log.AddNote("iHeartTrendsReportSubTypeID", iHeartTrendsReportSubTypeID);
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
                this.IHeartTrendReportSubTypeID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "IHeartTrendReportSubTypeID"));
                this.IHeartTrendReportTypeID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "IHeartTrendReportTypeID"));
                this.IHeartTrendReportTypeSubName = DatabaseConnect.DataRowField(row, "IHeartTrendReportTypeSubName");
                this.IHeartTrendReportTypeSubFileName = DatabaseConnect.DataRowField(row, "IHeartTrendReportTypeSubFileName");
                this.FileName = DatabaseConnect.DataRowField(row, "FileName");
                this.TallyDemoStandardID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "TallyDemoStandardID"));
                this.AddedBy = DatabaseConnect.DataRowField(row, "AddedBy");
                this.DateAdded = DatabaseConnect.DataRowField(row, "DateAdded");
                this.RemovedBy = DatabaseConnect.DataRowField(row, "RemovedBy");
                this.DateRemoved = DatabaseConnect.DataRowField(row, "DateRemoved");

                this.PDFOrder = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "PDFOrder"));
            }
            catch (Exception ex)
            {
                Log log = new Log("IHeartTrendReportSubType.LoadRecord", Functions.WebsiteRootLocation());
                log.AddNote("Error", ex.Message);
                log.sendEmail = true;
                log.ErrorLog();

            }
        }
        public void Update(string fieldName, object fieldValue, bool trackChanges = true)
        {
            //update the data
            CMM.Data.UpdateField(IHeartTrendReportSubType.MasterTableID, fieldName, this.IHeartTrendReportSubTypeID, fieldValue);
        }
        public static string Update(int iHeartTrendReportSubTypeID, string fieldName, object fieldValue)
        {
            IHeartTrendReportSubType record = new IHeartTrendReportSubType(iHeartTrendReportSubTypeID);
            record.Update(fieldName, fieldValue);
            return CMM.JSON.jsonWrite(true, "success");
        }

        public static IHeartTrendReportSubType[] List(int iHeartTrendReportTypeID)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            IHeartTrendReportSubType[] list = null;
            int counter = 0;

            try
            {

                data.StoredProcedure = "IHeartTrendReportSubType_Process";
                data.AddParam("@Type", "iheart-trends-report-sub-type-list");
                data.AddParam("@IHeartTrendReportTypeID", iHeartTrendReportTypeID);
                dt = data.GetData(true, "IHeartTrendReportSubType.List");
                list = new IHeartTrendReportSubType[dt.Rows.Count];
                foreach (DataRow row in dt.Rows)
                {
                    list[counter] = new IHeartTrendReportSubType();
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
        public static IHeartTrendReportSubType[] List()
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            IHeartTrendReportSubType[] list = null;
            int counter = 0;

            try
            {

                data.StoredProcedure = "IHeartTrendReportSubType_Process";
                data.AddParam("@Type", "iheart-trends-report-sub-type-list-all");
                dt = data.GetData(true, "IHeartTrendReportSubType.List");
                list = new IHeartTrendReportSubType[dt.Rows.Count];
                foreach (DataRow row in dt.Rows)
                {
                    list[counter] = new IHeartTrendReportSubType();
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
        public static IHeartTrendReportSubType[] PDFSendList()
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            IHeartTrendReportSubType[] list = null;
            int counter = 0;

            try
            {

                data.StoredProcedure = "IHeartTrendReportSubType_Process";
                data.AddParam("@Type", "iheart-trends-report-pdf-list");
                dt = data.GetData(true, "IHeartTrendReportSubType.List");
                list = new IHeartTrendReportSubType[dt.Rows.Count];
                foreach (DataRow row in dt.Rows)
                {
                    list[counter] = new IHeartTrendReportSubType();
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

    } //class 
}   //namespcae CMM