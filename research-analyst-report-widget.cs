using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMM
{
    public class ResearchAnalystReportWidget
    {
        /**************************************************************************/
        public const int MasterTableID = 641;
        /**************************************************************************/

        #region
        /**************************************************************************/
        public int ResearchAnalystReportWidgetID = 0;
        public int ResearchAnalystReportID = 0;
        public int ResearchAnalystWidgetID = 0;
        public int CMMStationID = 0;
        public int CMMFormatID = 0;
        public int CMMMarketID = 0;
        public string StartDate = "";
        public string EndDate = "";
        /**************************************************************************/

        /**************************************************************************/
        /* For Filtering */
        /**************************************************************************/
        public bool ValidRecord = false;
        #endregion

        #region
        /**************************************************************************/
        public ResearchAnalystReportWidget()
        {

        }
        public ResearchAnalystReportWidget(int researchAnalystReportWidgetID)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            string localFunction = "ResearchAnalystReportWidget()";
            try
            {
                data.StoredProcedure = "ResearchAnalystReportWidget_Process";
                data.AddParam("@Type", "research-analyst-report-widget-information");
                data.AddParam("@ResearchAnalystReportWidgetID", researchAnalystReportWidgetID);
                dt = data.GetData(true, localFunction);

                foreach (DataRow row in dt.Rows)
                {
                    this.LoadRecord(row, localFunction);
                    break;
                }
            }
            catch (Exception ex)
            {

                Log log = new Log("Format.LoadData", Functions.WebsiteRootLocation());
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
            string localFunction = "ResearchAnalystReportWidget.LoadRecord(" + function + ")";
            try
            {

                this.ResearchAnalystReportWidgetID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "ResearchAnalystReportWidgetID"));
                this.ResearchAnalystWidgetID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "ResearchAnalystWidgetID"));
                this.ResearchAnalystReportID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "ResearchAnalystReportID"));
                this.CMMStationID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "CMMStationID"));
                this.CMMFormatID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "CMMFormatID"));
                this.CMMMarketID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "CMMMarketID"));
                this.StartDate = DatabaseConnect.DataRowField(row, "StartDate");
                this.EndDate = DatabaseConnect.DataRowField(row, "EndDate");
            }
            catch (Exception ex)
            {
                Log log = new Log(localFunction, Functions.WebsiteRootLocation());
                log.AddNote("Error", ex.Message);
                log.sendEmail = true;
                log.ErrorLog();

            }
        }
        public void Update(string fieldName, object fieldValue, bool trackChanges = false)
        {
            CMM.Data.UpdateField(ResearchAnalystReportWidget.MasterTableID, fieldName, this.ResearchAnalystReportWidgetID, fieldValue, trackChanges);
        }
        public static string Update(int researchAnalystReportWidgetID, string fieldName, object fieldValue, bool trackChanges = false)
        {
            ResearchAnalystReportWidget record = new ResearchAnalystReportWidget(researchAnalystReportWidgetID);
            record.Update(fieldName, fieldValue, trackChanges);
            return CMM.JSON.jsonWrite(true, "success");
        }
        public string Add()
        {
            DatabaseConnect data = new DatabaseConnect();

            if (this.ResearchAnalystWidgetID == 0)
            {
                return CMM.JSON.jsonWrite(false, "Select A Widget");
            }
            if (this.ResearchAnalystReportID == 0)
            {
                return CMM.JSON.jsonWrite(false, "Couldn't find Report");
            }

            if (this.CMMStationID == 0)
            {
                return CMM.JSON.jsonWrite(false, "Select a Station");
            }

            this.StartDate = Functions.cmm_date(this.StartDate);
            this.EndDate = Functions.cmm_date(this.EndDate);
            if (string.IsNullOrEmpty(this.StartDate))
            {
                return CMM.JSON.jsonWrite(false, "Enter a Valid Start Date");
            }

            if (string.IsNullOrEmpty(this.EndDate))
            {
                return CMM.JSON.jsonWrite(false, "Enter a Valid End Date");
            }

            try
            {

                data.StoredProcedure = "ResearchAnalystReportWidget_Process";
                data.AddParam("@Type", "research-analyst-report-widget-add");
                data.AddParam("@ResearchAnalystWidgetID", this.ResearchAnalystWidgetID);
                data.AddParam("@ResearchAnalystReportID", this.ResearchAnalystReportID);
                this.ResearchAnalystReportWidgetID = data.NewID(true);
            }
            catch (Exception ex)
            {
                return CMM.JSON.jsonWrite(false, "There was a problem: " + ex.Message);
            }
            finally
            {
                data.Dispose();
            }

            if (this.ResearchAnalystReportWidgetID > 0)
            {
                this.Update("CMMStationID", this.CMMStationID);
                this.Update("StartDate", this.StartDate);
                this.Update("EndDate", this.EndDate);

                return CMM.JSON.jsonWrite(true, this.ResearchAnalystReportWidgetID.ToString());
            }
            else
            {
                return CMM.JSON.jsonWrite(false, "There was a problem Adding Record Label");
            }

        }
        public static void Remove(int researchAnalystReportWidgetID)
        {
            CMM.ResearchAnalystReportWidget record = new CMM.ResearchAnalystReportWidget(researchAnalystReportWidgetID);
            record.Remove();
        }
        public void Remove()
        {
            DatabaseConnect data = new DatabaseConnect();

            try
            {

                data.StoredProcedure = "ResearchAnalystReportWidget_Process";
                data.AddParam("@Type", "research-analyst-report-widget-remove");
                data.AddParam("@ResearchAnalystReportWidgetID", this.ResearchAnalystReportWidgetID);
                data.Execute();
            }
            
            finally
            {
                data.Dispose();
            }

        }
        /**************************************************************************/

        /**************************************************************************/
        public static ResearchAnalystReportWidget[] List(int researchAnalystReportID)
        {

            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            ResearchAnalystReportWidget[] theList = null;
            int counter = 0;
            string localFunction = "ResearchAnalystReportWidget.List()";

            try
            {
                data.StoredProcedure = "ResearchAnalystReportWidget_Process";
                data.AddParam("@Type", "research-analyst-report-widget-list");
                data.AddParam("@ResearchAnalystReportID", researchAnalystReportID);
                dt = data.GetData(true, localFunction);
                theList = new ResearchAnalystReportWidget[dt.Rows.Count];
                foreach (DataRow row in dt.Rows)
                {
                    theList[counter] = new ResearchAnalystReportWidget();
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
                dt.Dispose();
                data.Dispose();
            }
            return theList;
        }
       /**************************************************************************/

        #endregion
    }


    
}
