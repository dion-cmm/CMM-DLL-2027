using System;
using System.Data;

namespace CMM
{


    public class TallyMarketGroup
    {
        /*************************************************************************/
        public const int MasterTableID = 498;
        /*************************************************************************/

        //fields setup
        /*************************************************************************/
        public int TallyMarketGroupID = 0;
         public string GroupName = "";
        public bool GlobalGroup = false;

        public int PersonnelID = 0;

        //add/remove
         public string DateAdded = "";
        public string AddedBy = "";

        public TallyMarketGroupOption[] OptionList = null;

        public bool ValidRecord = false;
        /*************************************************************************/

        /*************************************************************************/
        public TallyMarketGroup() { }
        public TallyMarketGroup(int tallyMarketGroupID)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            string localFunction = "TallyMarketGroup(int)";
            try
            {
                data.StoredProcedure = "TallyMarketGroup_Process";
                data.AddParam("@Type", "tally-market-group-information");
                data.AddParam("@TallyMarketGroupID", tallyMarketGroupID);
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
            string localFunction = "TallyMarketGroup.LoadRecord(" + function + ")";
            try
            {
                this.TallyMarketGroupID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "TallyMarketGroupID", localFunction));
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
            CMM.Data.UpdateField(TallyMarketGroup.MasterTableID, fieldName, this.TallyMarketGroupID, fieldValue);
        }
        public static void Update(int tallyMarketGroupID, string fieldName, object fieldValue, bool trackChanges = false)
        {
            TallyMarketGroup tallyMarketGroup = new TallyMarketGroup(tallyMarketGroupID);
            tallyMarketGroup.Update(fieldName, fieldValue, trackChanges);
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
                data.StoredProcedure = "TallyMarketGroup_Process";
                data.AddParam("@Type", "tally-market-group-add");
                data.AddParam("@PersonnelID", this.PersonnelID);
                data.AddParam("@GroupName", this.GroupName);
                data.AddParam("@GlobalGroup", this.GlobalGroup);
                data.AddParam("@UserName", Functions.CurrentUser());
                this.TallyMarketGroupID = data.NewID(true);
            }
            catch (Exception ex)
            {
                return CMM.JSON.jsonWrite(false, "There was a problem: " + ex.Message);
            }
            finally
            {
                data.Dispose();
            }

            return CMM.JSON.jsonWrite(true, this.TallyMarketGroupID.ToString());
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
                data.StoredProcedure = "TallyMarketGroup_Process";
                data.AddParam("@Type", "tally-market-group-remove");
                data.AddParam("@TallyMarketGroupID", this.TallyMarketGroupID);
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
        public static string Remove(int tallyMarketGroupID)
        {
            TallyMarketGroup tallyMarketGroup = new TallyMarketGroup(tallyMarketGroupID);
            tallyMarketGroup.Remove();
            return CMM.JSON.jsonWrite(true, "");

        }
        /*************************************************************************/

        /*************************************************************************/
        public static TallyMarketGroup[] List(int personnelID)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            TallyMarketGroup[] list = null;
            int counter = 0;
            string localFunction = "TallyMarketGroup.List()";

            try
            {
                data.StoredProcedure = "TallyMarketGroup_Process";
                data.AddParam("@Type", "tally-market-group-list");
                data.AddParam("@PersonnelID", personnelID);
                dt = data.GetData(true, localFunction);
                list = new TallyMarketGroup[dt.Rows.Count];
                foreach (DataRow row in dt.Rows)
                {
                    list[counter] = new TallyMarketGroup();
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
        public static TallyMarketGroup[] ListGlobalAndPersonnel(int personnelID)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            TallyMarketGroup[] list = null;
            int counter = 0;
            string localFunction = "TallyMarketGroup.List()";

            try
            {
                data.StoredProcedure = "TallyMarketGroup_Process";
                data.AddParam("@Type", "tally-market-group-list-global-and-personnel");
                data.AddParam("@PersonnelID", personnelID);
                dt = data.GetData(true, localFunction);
                list = new TallyMarketGroup[dt.Rows.Count];
                foreach (DataRow row in dt.Rows)
                {
                    list[counter] = new TallyMarketGroup();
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
            this.OptionList = TallyMarketGroupOption.List(this.TallyMarketGroupID);
        }
    }

    public class TallyMarketGroupOption
    {
        /*************************************************************************/
        public const int MasterTableID = 499;
        /*************************************************************************/

        //fields setup
        /*************************************************************************/
        public int TallyMarketGroupOptionID = 0;
        public int TallyMarketGroupID = 0;
        public int NielsenMarketID = 0;

        //add/remove
         public string DateAdded = "";
        public string AddedBy = "";

        public bool ValidRecord = false;
        /*************************************************************************/

        /*************************************************************************/
        public TallyMarketGroupOption() { }
        public TallyMarketGroupOption(int TallyMarketGroupOptionID)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            string localFunction = "TallyMarketGroupOption(int)";
            try
            {
                data.StoredProcedure = "TallyMarketGroup_Process";
                data.AddParam("@Type", "tally-market-group-option-information");
                data.AddParam("@TallyMarketGroupOptionID", TallyMarketGroupOptionID);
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
            string localFunction = "TallyMarketGroupOption.LoadRecord(" + function + ")";
            try
            {
                this.TallyMarketGroupOptionID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "TallyMarketGroupOptionID", localFunction));
                this.TallyMarketGroupID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "TallyMarketGroupID", localFunction));
                this.NielsenMarketID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "NielsenMarketID", localFunction));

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
            CMM.Data.UpdateField(TallyMarketGroupOption.MasterTableID, fieldName, this.TallyMarketGroupOptionID, fieldValue);
        }
        public static void Update(int tallyMarketGroupOptionID, string fieldName, object fieldValue, bool trackChanges = false)
        {
            TallyMarketGroupOption tallyMarketGroupOption = new TallyMarketGroupOption(tallyMarketGroupOptionID);
            tallyMarketGroupOption.Update(fieldName, fieldValue, trackChanges);
        }
        /*************************************************************************/
        /*************************************************************************/
        public string Add()
        {
            DatabaseConnect data = new DatabaseConnect();
            try
            {
                data.StoredProcedure = "TallyMarketGroup_Process";
                data.AddParam("@Type", "tally-market-group-option-add");
                data.AddParam("@TallyMarketGroupID", this.TallyMarketGroupID);
                data.AddParam("@NielsenMarketID", this.NielsenMarketID);
                data.AddParam("@UserName", Functions.CurrentUser());
                this.TallyMarketGroupOptionID = data.NewID(true);
            }
            catch (Exception ex)
            {
                return CMM.JSON.jsonWrite(false, "There was a problem: " + ex.Message);
            }
            finally
            {
                data.Dispose();
            }

            return CMM.JSON.jsonWrite(true, this.TallyMarketGroupOptionID.ToString());
        }
        /*************************************************************************/

        /*************************************************************************/
         public string Remove()
        {
            this.Update("DateRemoved", "getdate()");
            this.Update("RemovedBy", Functions.CurrentUser());
            return CMM.JSON.jsonWrite(true, "");

        }
        public static string Remove(int tallyMarketGroupOptionID)
        {
            TallyMarketGroupOption tallyMarketGroupOption = new TallyMarketGroupOption(tallyMarketGroupOptionID);
            return tallyMarketGroupOption.Remove();


        }
        /*************************************************************************/

        /*************************************************************************/
        public static TallyMarketGroupOption[] List(int tallyMarketGroupID)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            TallyMarketGroupOption[] list = null;
            int counter = 0;
            string localFunction = "TallyMarketGroupOption.List()";

            try
            {
                data.StoredProcedure = "TallyMarketGroup_Process";
                data.AddParam("@Type", "tally-market-group-option-list");
                data.AddParam("@TallyMarketGroupID", tallyMarketGroupID);
                dt = data.GetData(true, localFunction);
                list = new TallyMarketGroupOption[dt.Rows.Count];
                foreach (DataRow row in dt.Rows)
                {
                    list[counter] = new TallyMarketGroupOption();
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
