using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;

namespace CMM
{

    public class TallyBookEthnic
    {
        #region
        /*************************************************************************/
        public const int MasterTableID = 468;
        /*************************************************************************/

        public int TallyBookEthnicID = 0;
        public int TallyBookID = 0;
        public int TallyEthnicID = 0;
        public string DateAdded = "";

        /*************************************************************************/
        public bool ValidRecord = false;

        #endregion

        #region
        public TallyBookEthnic(int tallyBookEtnicID)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            string localFunction = "TallyBookEthnic(int)";

            try
            {
                data.StoredProcedure = "TallyBook_Process";
                data.AddParam("@Type", "tally-book-ethnic-information");
                data.AddParam("@TallyBookEtnicID", tallyBookEtnicID);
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
                log.AddNote("tallyBookEtnicID", tallyBookEtnicID);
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
        public TallyBookEthnic()
        {

        }
        #endregion

        #region
        public void LoadRecord(DataRow row, string function)
        {
            string localFunction = "TallyBookEthnic.LoadRecord(" + function + ")";

            try
            {
                this.TallyBookEthnicID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "TallyBookEthnicID", localFunction));
                this.TallyEthnicID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "TallyEthnicID", localFunction));
                this.TallyBookID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "TallyBookID", localFunction));
                this.DateAdded = DatabaseConnect.DataRowField(row, "DateAdded", localFunction);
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
            CMM.Data.UpdateField(TallyBookEthnic.MasterTableID, fieldName, this.TallyBookEthnicID, fieldValue, trackChanges);
        }
        public static string Update(int tallyBookEthnicID, string fieldName, object fieldValue, bool trackChanges = false)
        {
            TallyBookEthnic tallyBookEthnic = new TallyBookEthnic(tallyBookEthnicID);
            tallyBookEthnic.Update(fieldName, fieldValue, trackChanges);
            return CMM.JSON.jsonWrite(true, "success");

        }
        //++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++             

        //++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++             
        public static string Remove(int tallyBookEthnicID)
        {
            TallyBookEthnic tallyBookEthnic = new TallyBookEthnic(tallyBookEthnicID);
            return tallyBookEthnic.Remove();
        }
        public string Remove()
        {
            if (this.TallyBookEthnicID == 0)
            {
                return CMM.JSON.jsonWrite(false, "Can't remove this ethnic");
            }

            this.Update("DateRemoved", "getdate()");
            return CMM.JSON.jsonWrite(true, "success");
        }

        public static void RemoveAllByBook(int tallyBookID)
        {
            string localFunction = "TallyBookEthnic.RemoveAllByBook()";

            DatabaseConnect data = new DatabaseConnect();
            try
            {
                data.StoredProcedure = "TallyBook_Process";
                data.AddParam("@Type", "tally-book-ethnic-remove-all-by-book");
                data.AddParam("@TallyBookID", tallyBookID);
                data.Execute();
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
                data.Dispose();
            }
        }
        //++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++             
        public string Add()
        {
            string localFunction = "TallyBookEthnic.Add()";

            if (this.TallyBookID == 0)
            {
                return CMM.JSON.jsonWrite(false, "You need to enter a name for the station");
            }

            DatabaseConnect data = new DatabaseConnect();
            try
            {

                data.StoredProcedure = "TallyBook_Process";
                data.AddParam("@Type", "tally-book-ethnic-add");
                data.AddParam("@TallyBookID", this.TallyBookID);
                data.AddParam("@TallyEthnicID", this.TallyEthnicID);
                this.TallyBookEthnicID = data.NewID(true);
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

            if (this.TallyBookEthnicID > 0)
            {
                return CMM.JSON.jsonWrite(true, this.TallyBookEthnicID.ToString());
            }
            else
            {
                return CMM.JSON.jsonWrite(false, "There was a problem adding the show");
            }


        }

        #endregion

        #region
        public static TallyBookEthnic[] ListByBook(int tallyBookID)
        {
            string localFunction = "TallyBookEthnic.ListByBook()";
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            int rowCounter = 0;
            TallyBookEthnic[] list = null;

            try
            {
                data.StoredProcedure = "TallyBook_Process";
                data.AddParam("@Type", "tally-book-ethnic-list");
                data.AddParam("@TallyBookID", tallyBookID);
                dt = data.GetData(true, localFunction);
                list = new TallyBookEthnic[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    list[rowCounter] = new TallyBookEthnic();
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
