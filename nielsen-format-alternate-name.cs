using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMM
{
    public class NielsenFormatAlternateName
    {

        #region
        /*************************************************************************/
        public const int MasterTableID = 569;
        /*************************************************************************/

        public int NielsenFormatAlternateNameID = 0;
        public int NielsenFormatID = 0;
        public string AlternateName = "";
        public string DateAdded = "";
        public string AddedBy = "";

        /*************************************************************************/
        public bool ValidRecord = false;

        #endregion

        #region
        public NielsenFormatAlternateName(int nielsenFormatAlternateNameID)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            string localFunction = "NielsenFormatAlternateName(int)";

            try
            {
                data.StoredProcedure = "NielsenFormatAlternateName_Process";
                data.AddParam("@Type", "nielsen-format-alternate-name-information");
                data.AddParam("@NielsenFormatAlternateNameID", nielsenFormatAlternateNameID);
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
                log.AddNote("nielsenFormatAlternateNameID", nielsenFormatAlternateNameID);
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
        public NielsenFormatAlternateName()
        {

        }
        #endregion

        #region
        public void LoadRecord(DataRow row, string function)
        {
            string localFunction = "NielsenFormatAlternateName.LoadRecord(" + function + ")";

            try
            {
                this.NielsenFormatAlternateNameID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "NielsenFormatAlternateNameID", localFunction));
                this.NielsenFormatID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "NielsenFormatID", localFunction));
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
            CMM.Data.UpdateField(NielsenFormatAlternateName.MasterTableID, fieldName, this.NielsenFormatAlternateNameID, fieldValue, trackChanges);
        }
        public static string Update(int nielsenFormatAlternateNameID, string fieldName, object fieldValue, bool trackChanges = false)
        {
            NielsenFormatAlternateName record = new NielsenFormatAlternateName(nielsenFormatAlternateNameID);
            record.Update(fieldName, fieldValue, trackChanges);
            return CMM.JSON.jsonWrite(true, "success");
        }
        //++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++             

        //++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++             
        public static void Remove(int nielsenFormatAlternateNameID)
        {
            NielsenFormatAlternateName record = new NielsenFormatAlternateName(nielsenFormatAlternateNameID);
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
            string localFunction = "NielsenFormatAlternateName.Add()";

            if (this.NielsenFormatID == 0)
            {
                return CMM.JSON.jsonWrite(false, "You need to select a Format");
            }

            if (String.IsNullOrEmpty(this.AlternateName))
            {
                return CMM.JSON.jsonWrite(false, "Please enter an altername name");
            }

            DatabaseConnect data = new DatabaseConnect();
            try
            {

                data.StoredProcedure = "NielsenFormatAlternateName_Process";
                data.AddParam("@Type", "nielsen-format-alternate-name-add");
                data.AddParam("@NielsenFormatID", this.NielsenFormatID);
                data.AddParam("@AlternateName", this.AlternateName);
                data.AddParam("@UserName", Functions.CurrentUser());
                this.NielsenFormatAlternateNameID = data.NewID(true);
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

            if (this.NielsenFormatAlternateNameID > 0)
            {
                return CMM.JSON.jsonWrite(true, this.NielsenFormatAlternateNameID.ToString());
            }
            else
            {
                return CMM.JSON.jsonWrite(false, "There was a problem adding the show");
            }


        }

        #endregion

        #region
        public static NielsenFormatAlternateName[] List(int nielsenFormatID)
        {
            string localFunction = "NielsenFormatAlternateName.List()";
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            int rowCounter = 0;
            NielsenFormatAlternateName[] list = null;

            try
            {

                data.StoredProcedure = "NielsenFormatAlternateName_Process";
                data.AddParam("@Type", "nielsen-format-alternate-name-list");
                data.AddParam("@NielsenFormatID", nielsenFormatID);
                dt = data.GetData(true, localFunction);
                list = new NielsenFormatAlternateName[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    list[rowCounter] = new NielsenFormatAlternateName();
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
