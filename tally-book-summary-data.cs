

using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMM
{
    public class TallyBookSummaryData
    {
        /*************************************************************************/
        private const int CriticalMassMediaApplicationID = 215;
        /*************************************************************************/

        public int TallyBookSummaryDataID = 0;
        public int NielsenCalendarID = 0;
        public int NielsenMarketID = 0;
        public int CMMOwnerID = 0;
        public int TallyEstimateDefinitionID = 0;
        public int TallyDayPartStandardID = 0;
        public int TallyDemoStandardID = 0;
        public double EstimateValue = 0;
        public string NielsenStationIDList = "";



        public bool ValidRecord = false; //no in db
        public void LoadRecord(DataRow row, string localFunction)
        {
            try
            {
                this.TallyBookSummaryDataID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "TallyBookSummaryDataID"));

                this.CMMOwnerID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "CMMOwnerID"));
                this.NielsenMarketID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "NielsenMarketID"));
                this.TallyEstimateDefinitionID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "TallyEstimateDefinitionID"));
                this.TallyDayPartStandardID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "TallyDayPartStandardID"));
                this.TallyDemoStandardID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "TallyDemoStandardID"));
                this.NielsenCalendarID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "NielsenCalendarID"));
                this.EstimateValue = Functions.cmm_csng(DatabaseConnect.DataRowField(row, "EstimateValue"));
                this.NielsenStationIDList = DatabaseConnect.DataRowField(row, "NielsenStationIDList");
            }
            catch (Exception ex)
            {
                Log log = new Log("Format.LoadRecord", Functions.WebsiteRootLocation());
                log.AddNote("Error", ex.Message);
                log.sendEmail = true;
                log.ErrorLog();

            }
        }

        public void Add()
        {
            DatabaseConnect data = new DatabaseConnect();

            try
            {
                if (this.EstimateValue == Double.NaN)
                {
                    this.EstimateValue = -1;
                }

                if (Functions.cmm_cstr(this.EstimateValue) == "NaN")
                {
                    this.EstimateValue = -1;

                }
                data.StoredProcedure = "TallyBookSummaryData_Process";
                data.AddParam("@Type", "tally-book-summary-data-add");
                data.AddParam("@CMMOwnerID", this.CMMOwnerID);
                data.AddParam("@NielsenMarketID", this.NielsenMarketID);
                data.AddParam("@TallyEstimateDefinitionID", this.TallyEstimateDefinitionID);
                data.AddParam("@TallyDayPartStandardID", this.TallyDayPartStandardID);
                data.AddParam("@TallyDemoStandardID", this.TallyDemoStandardID);
                data.AddParam("@NielsenCalendarID", this.NielsenCalendarID);
                data.AddParam("@EstimateValue", this.EstimateValue);
                data.AddParam("@NielsenStationIDList", this.NielsenStationIDList);
                data.Execute();
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
            finally
            {
                data.Dispose();
            }


        }

        public static void RemoveDataMarketCalendar(int nielsenMarketID, int nielsenCalendarID)
        {
            DatabaseConnect data = new DatabaseConnect();

            try
            {
                data.StoredProcedure = "TallyBookSummaryData_Process";
                data.AddParam("@Type", "tally-book-summary-data-remove-by-market-calendar");
                data.AddParam("@NielsenMarketID", nielsenMarketID);
                data.AddParam("@NielsenCalendarID", nielsenCalendarID);
                data.Execute();
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
            finally
            {
                data.Dispose();
            }


        }

        public static TallyBookSummaryData[] GetData(int nielsenCalenderID, int nielsenMarketID)
        {
            string localFunction = "TallyBook.GetData()";
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            int rowCounter = 0;
            TallyBookSummaryData[] list = null;

            try
            {

                data.StoredProcedure = "TallyBookSummaryData_Process";
                data.AddParam("@Type", "tally-book-summary-data-list-by-market-calendar");
                data.AddParam("@NielsenCalendarID", nielsenCalenderID);
                data.AddParam("@NielsenMarketID", nielsenMarketID);
                dt = data.GetData(true, localFunction);
                list = new TallyBookSummaryData[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    list[rowCounter] = new TallyBookSummaryData();
                    list[rowCounter].LoadRecord(row, localFunction);
                    rowCounter++;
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
        public static TallyBookSummaryData[] GetDataByMarket(int nielsenMarketID)
        {
            string localFunction = "TallyBook.GetData()";
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            int rowCounter = 0;
            TallyBookSummaryData[] list = null;

            try
            {

                data.StoredProcedure = "TallyBookSummaryData_Process";
                data.AddParam("@Type", "tally-book-summary-data-list-by-market");
                data.AddParam("@NielsenMarketID", nielsenMarketID);
                dt = data.GetData(true, localFunction);
                list = new TallyBookSummaryData[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    list[rowCounter] = new TallyBookSummaryData();
                    list[rowCounter].LoadRecord(row, localFunction);
                    rowCounter++;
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

    }
}
