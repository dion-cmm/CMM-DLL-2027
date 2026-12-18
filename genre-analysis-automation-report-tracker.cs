using CMM.TallyService;
using System;
using System.Data;
namespace CMM
{
    public class GenreAnalysisAutomationReportTracker
    {
        /*************************************************************************/
        public const int CriticalMassMediaAppID = 268;
        /*************************************************************************/
        /*************************************************************************/
        public const int MasterTableID = 642;
        /*************************************************************************/

        /*************************************************************************/
        //fields setup
        /*************************************************************************/
        #region
        public int GenreAnalysisAutomationReportTrackerID = 0;
        public int GenreAnalysisAutomationReportID = 0;
        public int CMMStationID = 0;
        public int CMMFormatID = 0;
        public string AnalysisDate = "";
        public string CompareDate = "";
        public int PersonnelFileDownloadID = 0;
        public double ChangeAmount = 0;
        public bool GenreAnalysis = false;
        public bool BroadGenreAnalysis = false;
        public bool EraAnalysis = false;
        public int BroadGenreID = 0;
        public int GenreID = 0;
        public int EraTypeID = 0;

        public string DateAdded = "";
        public string DateRemoved = "";
        public string RemovedBy = "";

        //for the automation
        public bool ValidRecord = false;
        #endregion
        /*************************************************************************/
        /*************************************************************************/

        /*************************************************************************/
        /* Loaders/Add/Update/Remove */
        /*************************************************************************/
        #region
        public GenreAnalysisAutomationReportTracker() { }
        public GenreAnalysisAutomationReportTracker(int genreAnalysisFormatAutomationReportID)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            string localFunction = "GenreAnalysisAutomationReportTracker(int)";
            try
            {

                data.StoredProcedure = "GenreAnalysisAutomationReportTracker_Process";
                data.AddParam("@Type", "genre-analysis-automation-report-tracker-information");
                data.AddParam("@GenreAnalysisAutomationReportTrackerID", genreAnalysisFormatAutomationReportID);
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
            string localFunction = "GenreAnalysisAutomationReportTracker.LoadRecord(" + function + ")";
            try
            {
                this.GenreAnalysisAutomationReportTrackerID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "GenreAnalysisAutomationReportTrackerID", localFunction));
                this.GenreAnalysisAutomationReportID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "GenreAnalysisAutomationReportID", localFunction));
                this.CMMStationID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "CMMStationID", localFunction));
                this.CMMFormatID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "CMMFormatID", localFunction));
                this.AnalysisDate = DatabaseConnect.DataRowField(row, "AnalysisDate", localFunction);
                this.CompareDate = DatabaseConnect.DataRowField(row, "CompareDate", localFunction);
                this.PersonnelFileDownloadID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "PersonnelFileDownloadID", localFunction));
                this.ChangeAmount = Functions.cmm_csng(DatabaseConnect.DataRowField(row, "ChangeAmount", localFunction));

                this.BroadGenreID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "BroadGenreID", localFunction));
                this.GenreID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "GenreID", localFunction));
                this.EraTypeID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "EraTypeID", localFunction));

                this.GenreAnalysis = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "GenreAnalysis", localFunction));
                this.BroadGenreAnalysis = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "BroadGenreAnalysis", localFunction));
                this.EraAnalysis = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "EraAnalysis", localFunction));


                this.DateAdded = DatabaseConnect.DataRowField(row, "DateAdded", localFunction);
                this.DateRemoved = DatabaseConnect.DataRowField(row, "DateRemoved", localFunction);
                this.RemovedBy = DatabaseConnect.DataRowField(row, "RemovedBy", localFunction);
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
            CMM.Data.UpdateField(GenreAnalysisAutomationReportTracker.MasterTableID, fieldName, this.GenreAnalysisAutomationReportTrackerID, fieldValue);
        }
        public static void Update(int genreAnalysisFormatAutomationReportID, string fieldName, object fieldValue, bool trackChanges = false)
        {
            GenreAnalysisAutomationReportTracker record = new GenreAnalysisAutomationReportTracker(genreAnalysisFormatAutomationReportID);
            record.Update(fieldName, fieldValue, trackChanges);
        }
        public string Add()
        {
            DatabaseConnect data = new DatabaseConnect();
            try
            {
                data.StoredProcedure = "GenreAnalysisAutomationReportTracker_Process";
                data.AddParam("@Type", "genre-analysis-automation-report-tracker-add");
                data.AddParam("@GenreAnalysisAutomationReportID", this.GenreAnalysisAutomationReportID);
                data.AddParam("@CMMStationID", this.CMMStationID);
                data.AddParam("@CMMFormatID", this.CMMFormatID);
                this.GenreAnalysisAutomationReportTrackerID = data.NewID(true);
            }
            catch (Exception ex)
            {
                return CMM.JSON.jsonWrite(false, "There was a problem: " + ex.Message);
            }
            finally
            {
                data.Dispose();
            }

            if (this.GenreAnalysisAutomationReportTrackerID > 0)
            {
                //update the rest of the fields
                this.Update("GenreAnalysis", this.GenreAnalysis);
                this.Update("BroadGenreAnalysis", this.BroadGenreAnalysis);
                this.Update("EraAnalysis", this.EraAnalysis);
                this.Update("PersonnelFileDownloadID", this.PersonnelFileDownloadID);
                this.Update("CompareDate", this.CompareDate);
                this.Update("AnalysisDate", this.AnalysisDate);
                this.Update("GenreAnalysis", this.GenreAnalysis);
                this.Update("BroadGenreAnalysis", this.BroadGenreAnalysis);
                this.Update("EraAnalysis", this.EraAnalysis);
                this.Update("ChangeAmount", this.ChangeAmount);

                this.Update("BroadGenreID", this.BroadGenreID);
                this.Update("GenreID", this.GenreID);
                this.Update("EraTypeID", this.EraTypeID);

            }
            return CMM.JSON.jsonWrite(true, this.GenreAnalysisAutomationReportTrackerID.ToString());
        }
        public void Remove()
        {
            this.Update("DateRemoved", "getdate()");
            this.Update("RemovedBy", Functions.CurrentUser());
        }
        /*************************************************************************/
        #endregion
        /*************************************************************************/
        /*************************************************************************/




        /*************************************************************************/
        /*************************************************************************/
        
        
        
        
        public static CMM.GenreAnalysisAutomationReportTracker[] GetTrackerList(int genreAnalysisAutomationReportID)
        {
            string localFunction = "GenreAnalysisAutomationReportTracker.GetTrackerList";
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            GenreAnalysisAutomationReportTracker[] theList = null;
            int counter = 0;

            try
            {
                data.StoredProcedure = "GenreAnalysisAutomationReportTracker_Process";
                data.AddParam("@Type", "genre-analysis-automation-report-tracker-list");
                data.AddParam("@genreAnalysisAutomationReportID", genreAnalysisAutomationReportID);
                dt = data.GetData(true, localFunction);
                theList = new GenreAnalysisAutomationReportTracker[dt.Rows.Count];
                foreach (DataRow row in dt.Rows)
                {
                    theList[counter] = new GenreAnalysisAutomationReportTracker();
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
        /*************************************************************************/

    }
}
