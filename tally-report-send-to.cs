using System;
using System.Data;

namespace CMM
{
    public class TallyReportSendTo
    {

        #region
        /*************************************************************************/
        public const int MasterTableID = 492;
        /*************************************************************************/

        public int TallyReportSendToID = 0;
        public int TallyReportID = 0;
        public int PersonnelID = 0;
         public string DateAdded = "";
        public string AddedBy = "";

        /*************************************************************************/
        public bool ValidRecord = false;

        #endregion

        #region
        public TallyReportSendTo(int TallyReportSendToID)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            string localFunction = "TallyReportSendTo(int)";

            try
            {
                data.StoredProcedure = "TallyReportSendTo_Process";
                data.AddParam("@Type", "tally-report-sendto-information");
                data.AddParam("@TallyReportSendToID", TallyReportSendToID);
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
                log.AddNote("TallyReportSendToID", TallyReportSendToID);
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
        public TallyReportSendTo()
        {

        }
        #endregion

        #region
        public void LoadRecord(DataRow row, string function)
        {
            string localFunction = "TallyReportSendTo.LoadRecord(" + function + ")";

            try
            {
                this.TallyReportSendToID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "TallyReportSendToID", localFunction));
                this.TallyReportID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "TallyReportID", localFunction));
                this.PersonnelID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "PersonnelID", localFunction));
                this.DateAdded = DatabaseConnect.DataRowField(row, "DateAdded", localFunction);
                this.AddedBy = DatabaseConnect.DataRowField(row, "AddedBy", localFunction);
            }
            catch (Exception ex)
            {

                Log log = new Log(localFunction, Functions.WebsiteRootLocation());
                log.AddNote("Error", ex.Message);
                log.sendEmail = true;
                log.ErrorLog();
                
            }
        }
        //++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++             
        public void Update(string fieldName, object fieldValue, bool trackChanges = false)
        {
            CMM.Data.UpdateField(TallyReportSendTo.MasterTableID, fieldName, this.TallyReportSendToID, fieldValue, trackChanges);
        }
        public static string Update(int tallyReportSendToID, string fieldName, object fieldValue, bool trackChanges = false)
        {
            TallyReportSendTo tallyReportSendTo = new TallyReportSendTo(tallyReportSendToID);
            tallyReportSendTo.Update(fieldName, fieldValue, trackChanges);
            return CMM.JSON.jsonWrite(true, "success");
        }
        //++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++             

        //++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++             
        public static string Remove(int tallyReportSendToID)
        {
            TallyReportSendTo tallyReportSendTo = new TallyReportSendTo(tallyReportSendToID);
            return tallyReportSendTo.Remove();
        }
         public string Remove()
        {
            string localFunction = "TallyReportSendTo.Remove()";
            DatabaseConnect data = new DatabaseConnect();
            try
            {

                data.StoredProcedure = "TallyReportSendTo_Process";
                data.AddParam("@Type", "tally-report-sendto-remove");
                data.AddParam("@TallyReportSendToID", this.TallyReportSendToID);
                data.Execute();
            }
            catch (Exception ex)
            {

                Log log = new Log(localFunction, Functions.WebsiteRootLocation());
                log.AddNote("Error", ex.Message);
                log.sendEmail = true;
                log.ErrorLog();
                
                return CMM.JSON.jsonWrite(false, "There was a problem: " + ex.Message);
            }
            finally
            {
                data.Dispose();
            }

            return CMM.JSON.jsonWrite(true, "success");
        }
        //++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++             
        public string Add()
        {
            string localFunction = "TallyReportSendTo.Add()";
           
            DatabaseConnect data = new DatabaseConnect();
            try
            {

                data.StoredProcedure = "TallyReportSendTo_Process";
                data.AddParam("@Type", "tally-report-sendto-add");
                data.AddParam("@TallyReportID", this.TallyReportID);
                data.AddParam("@PersonnelID", this.PersonnelID);
                data.AddParam("@UserName", Functions.CurrentUser());
                this.TallyReportSendToID = data.NewID(true);
            }
            catch (Exception ex)
            {

                Log log = new Log(localFunction, Functions.WebsiteRootLocation());
                log.AddNote("Error", ex.Message);
                log.sendEmail = true;
                log.ErrorLog();
                
                return CMM.JSON.jsonWrite(false, "There was a problem: " + ex.Message);
            }
            finally
            {
                data.Dispose();
            }

            if (this.TallyReportSendToID > 0)
            {
                return CMM.JSON.jsonWrite(true, this.TallyReportSendToID.ToString());
            }
            else
            {
                return CMM.JSON.jsonWrite(false, "There was a problem adding the record");
            }


        }

        #endregion

        #region
        public static TallyReportSendTo[] List(int tallyReportID)
        {
            string localFunction = "TallyReportSendTo.List()";
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            int rowCounter = 0;
            TallyReportSendTo[] list = null;

            try
            {

                data.StoredProcedure = "TallyReportSendTo_Process";
                data.AddParam("@Type", "tally-report-sendto-list");
                data.AddParam("@TallyReportID", tallyReportID);
                dt = data.GetData(true, localFunction);
                list = new TallyReportSendTo[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    list[rowCounter] = new TallyReportSendTo();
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
       

        #endregion
    }
}
