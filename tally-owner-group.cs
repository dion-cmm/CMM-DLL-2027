using System;
using System.Data;

namespace CMM
{


    public class TallyOwnerGroup
    {
        /*************************************************************************/
        public const int MasterTableID = 494;
        /*************************************************************************/

        //fields setup
        /*************************************************************************/
        public int TallyOwnerGroupID = 0;
         public string GroupName = "";
        public bool GlobalGroup = false;
        public int PersonnelID = 0;

        //add/remove
         public string DateAdded = "";
        public string AddedBy = "";

        public TallyOwnerGroupOption[] OptionList = null;

        public bool ValidRecord = false;
        /*************************************************************************/

        /*************************************************************************/
        public TallyOwnerGroup() { }
        public TallyOwnerGroup(int tallyOwnerGroupID)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            string localFunction = "TallyOwnerGroup(int)";
            try
            {
                data.StoredProcedure = "TallyOwnerGroup_Process";
                data.AddParam("@Type", "tally-owner-group-information");
                data.AddParam("@TallyOwnerGroupID", tallyOwnerGroupID);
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
            string localFunction = "TallyOwnerGroup.LoadRecord(" + function + ")";
            try
            {
                this.TallyOwnerGroupID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "TallyOwnerGroupID", localFunction));
                this.PersonnelID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "PersonnelID", localFunction));
                this.GlobalGroup = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "GlobalGroup", localFunction));
                this.GroupName = DatabaseConnect.DataRowField(row, "GroupName", localFunction);
                //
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
        /*************************************************************************/

        /*************************************************************************/
        public void Update(string fieldName, object fieldValue, bool trackChanges = false)
        {
            CMM.Data.UpdateField(TallyOwnerGroup.MasterTableID, fieldName, this.TallyOwnerGroupID, fieldValue);
        }
        public static void Update(int tallyOwnerGroupID, string fieldName, object fieldValue, bool trackChanges = false)
        {
            TallyOwnerGroup tallyOwnerGroup = new TallyOwnerGroup(tallyOwnerGroupID);
            tallyOwnerGroup.Update(fieldName, fieldValue, trackChanges);
        }
        public string UpdateGroupName()
        {
            if (string.IsNullOrEmpty(this.GroupName))
            {
                return CMM.JSON.jsonWrite(false, "Enter Group Name");
            }

            this.Update("GroupName", this.GroupName);
            return CMM.JSON.jsonWrite(true, "success");

        }
        /*************************************************************************/
        /*************************************************************************/
        public string Add()
        {
            DatabaseConnect data = new DatabaseConnect();

            if (string.IsNullOrEmpty(this.GroupName))
            {
                return CMM.JSON.jsonWrite(false, "Please enter a group name");
            }

            try
            {
                data.StoredProcedure = "TallyOwnerGroup_Process";
                data.AddParam("@Type", "tally-owner-group-add");
                data.AddParam("@PersonnelID", this.PersonnelID);
                data.AddParam("@GroupName", this.GroupName);
                data.AddParam("@UserName", Functions.CurrentUser());
                this.TallyOwnerGroupID = data.NewID(true);
            }
            catch (Exception ex)
            {
                return CMM.JSON.jsonWrite(false, "There was a problem: " + ex.Message);
            }
            finally
            {
                data.Dispose();
            }

            return CMM.JSON.jsonWrite(true, this.TallyOwnerGroupID.ToString());
        }
        /*************************************************************************/

        /*************************************************************************/
         public string Remove()
        {
            this.Update("DateRemoved", "getdate()");
            this.Update("RemovedBy", Functions.CurrentUser());

            DatabaseConnect data = new DatabaseConnect();


            try
            {
                data.StoredProcedure = "TallyOwnerGroup_Process";
                data.AddParam("@Type", "tally-owner-group-remove");
                data.AddParam("@TallyOwnerGroupID", this.TallyOwnerGroupID);
                data.Execute();
            }
            catch (Exception ex)
            {
                return CMM.JSON.jsonWrite(false, "There was a problem: " + ex.Message);
            }
            finally
            {
                data.Dispose();
            }

            return CMM.JSON.jsonWrite(true, "");
        }
        public static string Remove(int tallyOwnerGroupID)
        {
            TallyOwnerGroup tallyOwnerGroup = new TallyOwnerGroup(tallyOwnerGroupID);
            tallyOwnerGroup.Remove();
            return CMM.JSON.jsonWrite(true, "");

        }
        /*************************************************************************/

        /*************************************************************************/
        public static TallyOwnerGroup[] List(int personnelID)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            TallyOwnerGroup[] list = null;
            int counter = 0;
            string localFunction = "TallyOwnerGroup.List()";

            try
            {
                data.StoredProcedure = "TallyOwnerGroup_Process";
                data.AddParam("@Type", "tally-owner-group-list");
                data.AddParam("@PersonnelID", personnelID);
                dt = data.GetData(true, localFunction);
                list = new TallyOwnerGroup[dt.Rows.Count];
                foreach (DataRow row in dt.Rows)
                {
                    list[counter] = new TallyOwnerGroup();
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
        public static TallyOwnerGroup[] ListGlobalAndPersonnel(int personnelID)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            TallyOwnerGroup[] list = null;
            int counter = 0;
            string localFunction = "TallyOwnerGroup.ListGlobalAndPersonnel()";

            try
            {
                data.StoredProcedure = "TallyOwnerGroup_Process";
                data.AddParam("@Type", "tally-owner-group-list-global-and-personnel");
                data.AddParam("@PersonnelID", personnelID);
                dt = data.GetData(true, localFunction);
                list = new TallyOwnerGroup[dt.Rows.Count];
                foreach (DataRow row in dt.Rows)
                {
                    list[counter] = new TallyOwnerGroup();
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


        public void GetOptionList()
        {
            this.OptionList = TallyOwnerGroupOption.List(this.TallyOwnerGroupID);
        }
    }

    public class TallyOwnerGroupOption
    {
        /*************************************************************************/
        public const int MasterTableID = 495;
        /*************************************************************************/

        //fields setup
        /*************************************************************************/
        public int TallyOwnerGroupOptionID = 0;
        public int TallyOwnerGroupID = 0;
        public int OwnerID = 0;

        //add/remove
         public string DateAdded = "";
        public string AddedBy = "";

        public bool ValidRecord = false;
        /*************************************************************************/

        /*************************************************************************/
        public TallyOwnerGroupOption() { }
        public TallyOwnerGroupOption(int tallyOwnerGroupOptionID)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            string localFunction = "TallyOwnerGroupOption(int)";
            try
            {
                data.StoredProcedure = "TallyOwnerGroup_Process";
                data.AddParam("@Type", "tally-owner-group-option-information");
                data.AddParam("@TallyOwnerGroupOptionID", tallyOwnerGroupOptionID);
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
            string localFunction = "TallyOwnerGroupOption.LoadRecord(" + function + ")";
            try
            {
                this.TallyOwnerGroupOptionID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "TallyOwnerGroupOptionID", localFunction));
                this.TallyOwnerGroupID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "TallyOwnerGroupID", localFunction));
                this.OwnerID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "OwnerID", localFunction));

                //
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
        /*************************************************************************/

        /*************************************************************************/
        public void Update(string fieldName, object fieldValue, bool trackChanges = false)
        {
            CMM.Data.UpdateField(TallyOwnerGroupOption.MasterTableID, fieldName, this.TallyOwnerGroupOptionID, fieldValue);
        }
        public static void Update(int tallyOwnerGroupOptionID, string fieldName, object fieldValue, bool trackChanges = false)
        {
            TallyOwnerGroupOption tallyOwnerGroupOption = new TallyOwnerGroupOption(tallyOwnerGroupOptionID);
            tallyOwnerGroupOption.Update(fieldName, fieldValue, trackChanges);
        }
        /*************************************************************************/
        /*************************************************************************/
        public string Add()
        {
            DatabaseConnect data = new DatabaseConnect();
            try
            {
                data.StoredProcedure = "TallyOwnerGroup_Process";
                data.AddParam("@Type", "tally-owner-group-option-add");
                data.AddParam("@TallyOwnerGroupID", this.TallyOwnerGroupID);
                data.AddParam("@OwnerID", this.OwnerID);
                data.AddParam("@UserName", Functions.CurrentUser());
                this.TallyOwnerGroupOptionID = data.NewID(true);
            }
            catch (Exception ex)
            {
                return CMM.JSON.jsonWrite(false, "There was a problem: " + ex.Message);
            }
            finally
            {
                data.Dispose();
            }

            return CMM.JSON.jsonWrite(true, this.TallyOwnerGroupOptionID.ToString());
        }
        /*************************************************************************/

        /*************************************************************************/
         public string Remove()
        {
            this.Update("DateRemoved", "getdate()");
            this.Update("RemovedBy", Functions.CurrentUser());
            return CMM.JSON.jsonWrite(true, "");

        }
        public static string Remove(int tallyOwnerGroupOptionID)
        {
            TallyOwnerGroupOption tallyOwnerGroupOption = new TallyOwnerGroupOption(tallyOwnerGroupOptionID);
            return tallyOwnerGroupOption.Remove();


        }
        /*************************************************************************/

        /*************************************************************************/
        public static TallyOwnerGroupOption[] List(int tallyOwnerGroupID)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            TallyOwnerGroupOption[] list = null;
            int counter = 0;
            string localFunction = "TallyOwnerGroupOption.List()";

            try
            {
                data.StoredProcedure = "TallyOwnerGroup_Process";
                data.AddParam("@Type", "tally-owner-group-option-list");
                data.AddParam("@TallyOwnerGroupID", tallyOwnerGroupID);
                dt = data.GetData(true, localFunction);
                list = new TallyOwnerGroupOption[dt.Rows.Count];
                foreach (DataRow row in dt.Rows)
                {
                    list[counter] = new TallyOwnerGroupOption();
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

    }
}
