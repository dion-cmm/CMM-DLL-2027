using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMM
{
    public class MediabaseMarketAlternateName
    {

        #region
        /*************************************************************************/
        public const int MasterTableID = 566;
        /*************************************************************************/

        public int MediabaseMarketAlternateNameID = 0;
        public int MediabaseMarketID = 0;
        public string AlternateName = "";
        public string DateAdded = "";
        public string AddedBy = "";

        /*************************************************************************/
        public bool ValidRecord = false;

        #endregion

        #region
        public MediabaseMarketAlternateName(int mediabaseMarketAlternateNameID)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            string localFunction = "MediabaseMarketAlternateName(int)";

            try
            {
                data.StoredProcedure = "MediabaseMarketAlternateName_Process";
                data.AddParam("@Type", "mediabase-market-alternate-information");
                data.AddParam("@MediabaseMarketAlternateNameID", mediabaseMarketAlternateNameID);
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
                log.AddNote("mediabaseMarketAlternateNameID", mediabaseMarketAlternateNameID);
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
        public MediabaseMarketAlternateName()
        {

        }
        #endregion

        #region
        public void LoadRecord(DataRow row, string function)
        {
            string localFunction = "MediabaseMarketAlternateName.LoadRecord(" + function + ")";

            try
            {
                this.MediabaseMarketAlternateNameID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "MediabaseMarketAlternateNameID", localFunction));
                this.MediabaseMarketID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "MediabaseMarketID", localFunction));
                this.AlternateName = DatabaseConnect.DataRowField(row, "AlternateName", localFunction);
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
            CMM.Data.UpdateField(MediabaseMarketAlternateName.MasterTableID, fieldName, this.MediabaseMarketAlternateNameID, fieldValue, trackChanges);
        }
        public static string Update(int mediabaseMarketAlternateNameID, string fieldName, object fieldValue, bool trackChanges = false)
        {
            MediabaseMarketAlternateName record = new MediabaseMarketAlternateName(mediabaseMarketAlternateNameID);
            record.Update(fieldName, fieldValue, trackChanges);
            return CMM.JSON.jsonWrite(true, "success");
        }
        //++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++             

        //++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++             
        public static void Remove(int mediabaseMarketAlternateNameID)
        {
            MediabaseMarketAlternateName record = new MediabaseMarketAlternateName(mediabaseMarketAlternateNameID);
            record.Remove();
        }
        public void Remove()
        {
            this.Update("DateRemoved", "getdate()");
            this.Update("RemovedBy", Functions.CurrentUser());
        }
        //++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++             
        public string Add()
        {
            string localFunction = "StationCompetitor.Add()";

            if (this.MediabaseMarketID == 0)
            {
                return CMM.JSON.jsonWrite(false, "You need to select a Mediabase Market");
            }

            if (String.IsNullOrEmpty(this.AlternateName))
            {
                return CMM.JSON.jsonWrite(false, "Please enter an altername name");
            }

            DatabaseConnect data = new DatabaseConnect();
            try
            {

                data.StoredProcedure = "MediabaseMarketAlternateName_Process";
                data.AddParam("@Type", "mediabase-market-alternate-add");
                data.AddParam("@MediabaseMarketID", this.MediabaseMarketID);
                data.AddParam("@AlternateName", this.AlternateName);
                data.AddParam("@UserName", Functions.CurrentUser());
                this.MediabaseMarketAlternateNameID = data.NewID(true);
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

            if (this.MediabaseMarketAlternateNameID > 0)
            {
                return CMM.JSON.jsonWrite(true, this.MediabaseMarketAlternateNameID.ToString());
            }
            else
            {
                return CMM.JSON.jsonWrite(false, "There was a problem adding the market");
            }


        }

        #endregion

        #region
        public static MediabaseMarketAlternateName[] List(int mediabaseMarketID)
        {
            string localFunction = "MediabaseMarketAlternateName.List()";
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            int rowCounter = 0;
            MediabaseMarketAlternateName[] list = null;

            try
            {

                data.StoredProcedure = "MediabaseMarketAlternateName_Process";
                data.AddParam("@Type", "mediabase-market-alternate-list");
                data.AddParam("@MediabaseMarketID", mediabaseMarketID);
                dt = data.GetData(true, localFunction);
                list = new MediabaseMarketAlternateName[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    list[rowCounter] = new MediabaseMarketAlternateName();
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
