using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMM
{
    public class IACMarketDataTracker
    {
        /*************************************************************************/
        public const int MasterTableID = 629;
        /*************************************************************************/

        /*************************************************************************/
        #region
        public int IACMarketDataTrackerID = 0;
        public int NielsenMarketID = 0;
        public int NielsenCalendarID = 0;
        public int TallyDayPartStandardID = 0;
        public bool OriginalFormatProcessed = false;
        public bool NewFormatProcessed = false;
        public bool ReconcileProcessed = false;
        public bool OMTTriggered = false;

        #endregion
        /*************************************************************************/

        /*************************************************************************/
        public IACMarketDataTracker()
        {
        }
        public IACMarketDataTracker(int iacMarketDataTrackerID)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            string localFunction = "IACMarketDataTracker(int)";
            try
            {
                data.StoredProcedure = "IACMarketDataTracker_Process";
                data.AddParam("@Type", "iac-market-data-tracker-information");
                data.AddParam("@IACMarketDataTrackerID", iacMarketDataTrackerID);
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
            string localFunction = "IACMarketDataTracker.LoadRecord(" + function + ")";
            try
            {
                this.IACMarketDataTrackerID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "IACMarketDataTrackerID", localFunction));
                this.NielsenMarketID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "NielsenMarketID", localFunction));
                this.NielsenCalendarID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "NielsenCalendarID", localFunction));
                this.TallyDayPartStandardID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "TallyDayPartStandardID", localFunction));
                this.OriginalFormatProcessed = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "OriginalFormatProcessed", localFunction));
                this.NewFormatProcessed = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "NewFormatProcessed", localFunction));
                this.ReconcileProcessed = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "ReconcileProcessed", localFunction));
                this.OMTTriggered = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "OMTTriggered", localFunction));
            }
            catch (Exception ex)
            {
                Log log = new Log(localFunction, Functions.WebsiteRootLocation());
                log.AddNote("Error", ex.Message);
                log.sendEmail = true;
                log.ErrorLog();

            }
        }
        /*************************************************************************/

        /*************************************************************************/
        public void Update(string fieldName, object fieldValue, bool trackChanges = false)
        {
            CMM.Data.UpdateField(IACMarketDataTracker.MasterTableID, fieldName, this.IACMarketDataTrackerID, fieldValue);
        }
        public static void Update(int iacMarketDataTrackerID, string fieldName, object fieldValue, bool trackChanges = false)
        {
            IACMarketDataTracker iacMarketDataTracker = new IACMarketDataTracker(iacMarketDataTrackerID);
            iacMarketDataTracker.Update(fieldName, fieldValue, trackChanges);
        }
        /*************************************************************************/

        /*************************************************************************/
        public static IACMarketDataTracker[] List()
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            IACMarketDataTracker[] list = null;
            int counter = 0;
            string localFunction = "IACMarketDataTracker.List()";

            try
            {

                data.StoredProcedure = "IACMarketDataTracker_Process";
                data.AddParam("@Type", "iac-market-data-tracker-list");
                dt = data.GetData(true, localFunction);
                list = new IACMarketDataTracker[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    list[counter] = new IACMarketDataTracker();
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
        /*************************************************************************/

        public static IACMarketDataTracker FindByMarketDaypart(IACMarketDataTracker[] trackerList, int nielsenMarketID, int tallyDayPartStandardID, int nielsenCalendarID)
        {
            trackerList = Array.FindAll(trackerList, x => x.NielsenMarketID == nielsenMarketID);
            trackerList = Array.FindAll(trackerList, x => x.TallyDayPartStandardID == tallyDayPartStandardID);
            trackerList = Array.FindAll(trackerList, x => x.NielsenCalendarID == nielsenCalendarID);

            if (trackerList.Length == 1)
            {
                return trackerList[0];
            }

            IACMarketDataTracker noTracker = new IACMarketDataTracker();
            return noTracker;

        }
        public static IACMarketDataTracker GetMarketDaypart(int nielsenMarketID, int tallyDemoStandardID, int nielsenCalendarID)
        {
            IACMarketDataTracker[] trackerList = List();
            IACMarketDataTracker trackerRecord = FindByMarketDaypart(trackerList, nielsenMarketID, tallyDemoStandardID, nielsenCalendarID);
            return trackerRecord;
        }

        public static bool ProcessMarketNewDemos(int nielsenMarketID, CMM.NielsenCalendar nielsenCalendar)
        {
            CMM.IACMarketDataTracker[] trackerList = List();
            trackerList = Array.FindAll(trackerList, x => x.NielsenMarketID == nielsenMarketID);
            trackerList = Array.FindAll(trackerList, x => x.NielsenCalendarID == nielsenCalendar.NielsenCalendarID);

            if (trackerList.Length == 0)
            {
                return false;
            }

            for (int counter = 0; counter < trackerList.Length; counter++)
            {
                CMM.IACMarketDataTracker tracker = trackerList[counter];
                if (tracker.OriginalFormatProcessed == false)
                {
                    return false;

                }
            }

            return true;
        }
        public static bool AllNewFormatsProcessed(int nielsenMarketID, CMM.NielsenCalendar nielsenCalendar)
        {
            CMM.IACMarketDataTracker[] trackerList = List();
            trackerList = Array.FindAll(trackerList, x => x.NielsenMarketID == nielsenMarketID);
            trackerList = Array.FindAll(trackerList, x => x.NielsenCalendarID == nielsenCalendar.NielsenCalendarID);

            if (trackerList.Length == 0)
            {
                return false;
            }

            for (int counter = 0; counter < trackerList.Length; counter++)
            {
                CMM.IACMarketDataTracker tracker = trackerList[counter];
                if (tracker.NewFormatProcessed == false)
                {
                    return false;

                }
            }

            return true;
        }
        /*************************************************************************/
    }
}
