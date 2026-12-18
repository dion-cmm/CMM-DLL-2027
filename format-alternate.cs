using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMM
{
    public class FormatAlternateName
    {

        #region
        /*************************************************************************/
        public const int MasterTableID = 561;
        /*************************************************************************/

        public int FormatAlternateNameID = 0;
        public int FormatID = 0;
        public string AlternateName = "";
        public string DateAdded = "";
        public string AddedBy = "";

        /*************************************************************************/
        public bool ValidRecord = false;

        #endregion

        #region
        public FormatAlternateName(int formatAlternateNameID)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            string localFunction = "FormatAlternateName(int)";

            try
            {
                data.StoredProcedure = "FormatAlternateName_Process";
                data.AddParam("@Type", "format-alternate-name-information");
                data.AddParam("@FormatAlternateNameID", formatAlternateNameID);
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
                log.AddNote("formatAlternateNameID", formatAlternateNameID);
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
        public FormatAlternateName()
        {

        }
        #endregion

        #region
        public void LoadRecord(DataRow row, string function)
        {
            string localFunction = "FormatAlternateName.LoadRecord(" + function + ")";

            try
            {
                this.FormatAlternateNameID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "FormatAlternateNameID", localFunction));
                this.FormatID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "FormatID", localFunction));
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
            CMM.Data.UpdateField(FormatAlternateName.MasterTableID, fieldName, this.FormatAlternateNameID, fieldValue, trackChanges);
        }
        public static string Update(int formatAlternateNameID, string fieldName, object fieldValue, bool trackChanges = false)
        {
            FormatAlternateName record = new FormatAlternateName(formatAlternateNameID);
            record.Update(fieldName, fieldValue, trackChanges);
            return CMM.JSON.jsonWrite(true, "success");
        }
        //++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++             

        //++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++             
        public static void Remove(int formatAlternateNameID)
        {
            FormatAlternateName record = new FormatAlternateName(formatAlternateNameID);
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

            if (this.FormatID == 0)
            {
                return CMM.JSON.jsonWrite(false, "You need to select a format");
            }

            if (String.IsNullOrEmpty(this.AlternateName))
            {
                return CMM.JSON.jsonWrite(false, "Please enter an altername name");
            }

            DatabaseConnect data = new DatabaseConnect();
            try
            {

                data.StoredProcedure = "FormatAlternateName_Process";
                data.AddParam("@Type", "format-alternate-name-add");
                data.AddParam("@FormatID", this.FormatID);
                data.AddParam("@AlternateName", this.AlternateName);
                data.AddParam("@UserName", Functions.CurrentUser());
                this.FormatAlternateNameID = data.NewID(true);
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

            if (this.FormatAlternateNameID > 0)
            {
                return CMM.JSON.jsonWrite(true, this.FormatAlternateNameID.ToString());
            }
            else
            {
                return CMM.JSON.jsonWrite(false, "There was a problem adding the show");
            }


        }

        #endregion

        #region
        public static FormatAlternateName[] List(int formatID)
        {
            string localFunction = "FormatAlternateName.List()";
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            int rowCounter = 0;
            FormatAlternateName[] list = null;

            try
            {

                data.StoredProcedure = "FormatAlternateName_Process";
                data.AddParam("@Type", "format-alternate-name-list");
                data.AddParam("@FormatID", formatID);
                dt = data.GetData(true, localFunction);
                list = new FormatAlternateName[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    list[rowCounter] = new FormatAlternateName();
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
