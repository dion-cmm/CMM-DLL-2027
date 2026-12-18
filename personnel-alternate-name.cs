using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMM
{
    public class PersonnelAlternateName
    {

        #region
        /*************************************************************************/
        public const int MasterTableID = 562;
        /*************************************************************************/

        public int PersonnelAlternateNameID = 0;
        public int PersonnelID = 0;
        public string AlternateName = "";
        public string DateAdded = "";
        public string AddedBy = "";

        /*************************************************************************/
        public bool ValidRecord = false;

        #endregion

        #region
        public PersonnelAlternateName(int personnelAlternateNameID)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            string localFunction = "PersonnelAlternateName(int)";

            try
            {
                data.StoredProcedure = "PersonnelAlternateName_Process";
                data.AddParam("@Type", "personnel-alternate-name-inpersonnelion");
                data.AddParam("@PersonnelAlternateNameID", personnelAlternateNameID);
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
                log.AddNote("personnelAlternateNameID", personnelAlternateNameID);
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
        public PersonnelAlternateName()
        {

        }
        #endregion

        #region
        public void LoadRecord(DataRow row, string function)
        {
            string localFunction = "PersonnelAlternateName.LoadRecord(" + function + ")";

            try
            {
                this.PersonnelAlternateNameID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "PersonnelAlternateNameID", localFunction));
                this.PersonnelID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "PersonnelID", localFunction));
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
            CMM.Data.UpdateField(PersonnelAlternateName.MasterTableID, fieldName, this.PersonnelAlternateNameID, fieldValue, trackChanges);
        }
        public static string Update(int personnelAlternateNameID, string fieldName, object fieldValue, bool trackChanges = false)
        {
            PersonnelAlternateName record = new PersonnelAlternateName(personnelAlternateNameID);
            record.Update(fieldName, fieldValue, trackChanges);
            return CMM.JSON.jsonWrite(true, "success");
        }
        //++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++             

        //++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++             
        public static void Remove(int personnelAlternateNameID)
        {
            PersonnelAlternateName record = new PersonnelAlternateName(personnelAlternateNameID);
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

            if (this.PersonnelID == 0)
            {
                return CMM.JSON.jsonWrite(false, "You need to select a personnel");
            }

            if (String.IsNullOrEmpty(this.AlternateName))
            {
                return CMM.JSON.jsonWrite(false, "Please enter an altername name");
            }

            DatabaseConnect data = new DatabaseConnect();
            try
            {

                data.StoredProcedure = "PersonnelAlternateName_Process";
                data.AddParam("@Type", "personnel-alternate-name-add");
                data.AddParam("@PersonnelID", this.PersonnelID);
                data.AddParam("@AlternateName", this.AlternateName);
                data.AddParam("@UserName", Functions.CurrentUser());
                this.PersonnelAlternateNameID = data.NewID(true);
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

            if (this.PersonnelAlternateNameID > 0)
            {
                return CMM.JSON.jsonWrite(true, this.PersonnelAlternateNameID.ToString());
            }
            else
            {
                return CMM.JSON.jsonWrite(false, "There was a problem adding the show");
            }


        }

        #endregion

        #region
        public static PersonnelAlternateName[] List(int personnelID)
        {
            string localFunction = "PersonnelAlternateName.List()";
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            int rowCounter = 0;
            PersonnelAlternateName[] list = null;

            try
            {

                data.StoredProcedure = "PersonnelAlternateName_Process";
                data.AddParam("@Type", "personnel-alternate-name-list");
                data.AddParam("@PersonnelID", personnelID);
                dt = data.GetData(true, localFunction);
                list = new PersonnelAlternateName[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    list[rowCounter] = new PersonnelAlternateName();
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
