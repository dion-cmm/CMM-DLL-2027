using System;
using System.CodeDom;
using System.Data;

namespace CMM
{


    public class TallyStationGroup
    {
        /*************************************************************************/
        public const int MasterTableID = 496;
        /*************************************************************************/

        //fields setup
        /*************************************************************************/
        public int TallyStationGroupID = 0;
        public string GroupName = "";
        public bool GlobalGroup = false;
        public int PersonnelID = 0;

        //add/remove
         public string DateAdded = "";
        public string AddedBy = "";

        public TallyStationGroupOption[] OptionList = null;

        public bool ValidRecord = false;
        /*************************************************************************/

        /*************************************************************************/
        public TallyStationGroup() { }
        public TallyStationGroup(int tallyStationGroupID)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            string localFunction = "TallyStationGroup(int)";
            try
            {
                data.StoredProcedure = "TallyStationGroup_Process";
                data.AddParam("@Type", "tally-station-group-information");
                data.AddParam("@TallyStationGroupID", tallyStationGroupID);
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
            string localFunction = "TallyStationGroup.LoadRecord(" + function + ")";
            try
            {
                this.TallyStationGroupID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "TallyStationGroupID", localFunction));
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
            CMM.Data.UpdateField(TallyStationGroup.MasterTableID, fieldName, this.TallyStationGroupID, fieldValue);
        }
        public static void Update(int tallyStationGroupID, string fieldName, object fieldValue, bool trackChanges = false)
        {
            TallyStationGroup tallyStationGroup = new TallyStationGroup(tallyStationGroupID);
            tallyStationGroup.Update(fieldName, fieldValue, trackChanges);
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
                data.StoredProcedure = "TallyStationGroup_Process";
                data.AddParam("@Type", "tally-station-group-add");
                data.AddParam("@PersonnelID", this.PersonnelID);
                data.AddParam("@GroupName", this.GroupName);
                data.AddParam("@UserName", Functions.CurrentUser());
                this.TallyStationGroupID = data.NewID(true);
            }
            catch (Exception ex)
            {
                return CMM.JSON.jsonWrite(false, "There was a problem: " + ex.Message);
            }
            finally
            {
                data.Dispose();
            }
           
            return CMM.JSON.jsonWrite(true, this.TallyStationGroupID.ToString());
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
                data.StoredProcedure = "TallyStationGroup_Process";
                data.AddParam("@Type", "tally-station-group-remove");
                data.AddParam("@TallyStationGroupID", this.TallyStationGroupID);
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
        public static string Remove(int tallyStationGroupID)
        {
            TallyStationGroup tallyStationGroup = new TallyStationGroup(tallyStationGroupID);
            tallyStationGroup.Remove();
            return CMM.JSON.jsonWrite(true, "");

        }
        /*************************************************************************/

        /*************************************************************************/
        public static TallyStationGroup[] List(int personnelID)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            TallyStationGroup[] list = null;
            int counter = 0;
            string localFunction = "TallyStationGroup.List()";

            try
            {
                data.StoredProcedure = "TallyStationGroup_Process";
                data.AddParam("@Type", "tally-station-group-list");
                data.AddParam("@PersonnelID", personnelID);
                dt = data.GetData(true, localFunction);
                list = new TallyStationGroup[dt.Rows.Count];
                foreach (DataRow row in dt.Rows)
                {
                    list[counter] = new TallyStationGroup();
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
        public static TallyStationGroup[] ListGlobalAndPersonnel(int personnelID)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            TallyStationGroup[] list = null;
            int counter = 0;
            string localFunction = "TallyStationGroup.List()";

            try
            {
                data.StoredProcedure = "TallyStationGroup_Process";
                data.AddParam("@Type", "tally-station-group-list-global-and-personnel");
                data.AddParam("@PersonnelID", personnelID);
                dt = data.GetData(true, localFunction);
                list = new TallyStationGroup[dt.Rows.Count];
                foreach (DataRow row in dt.Rows)
                {
                    list[counter] = new TallyStationGroup();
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
            this.OptionList = TallyStationGroupOption.List(this.TallyStationGroupID);
        }
    }

    public class TallyStationGroupOption
    {
        /*************************************************************************/
        public const int MasterTableID = 497;
        /*************************************************************************/

        //fields setup
        /*************************************************************************/
        public int TallyStationGroupOptionID = 0;
        public int TallyStationGroupID = 0;
        public int NielsenStationID = 0;
        public int IHeartMediaProgrammingTypeID = 0;
        public int StationGroupOptionType = 0;

        //used for search function
        public int CMMStationID = 0;
        public NielsenStation[] ProgrammingNielsenStationList = null;

        //add/remove
        public string DateAdded = "";
        public string AddedBy = "";

        public bool ValidRecord = false;
        /*************************************************************************/

        /*************************************************************************/
        public TallyStationGroupOption() { }
        public TallyStationGroupOption(int TallyStationGroupOptionID)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            string localFunction = "TallyStationGroupOption(int)";
            try
            {
                data.StoredProcedure = "TallyStationGroup_Process";
                data.AddParam("@Type", "tally-station-group-option-information");
                data.AddParam("@TallyStationGroupOptionID", TallyStationGroupOptionID);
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
            string localFunction = "TallyStationGroupOption.LoadRecord(" + function + ")";
            try
            {
                this.TallyStationGroupOptionID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "TallyStationGroupOptionID", localFunction));
                this.TallyStationGroupID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "TallyStationGroupID", localFunction));
                this.NielsenStationID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "NielsenStationID", localFunction));
                this.IHeartMediaProgrammingTypeID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "IHeartMediaProgrammingTypeID", localFunction));
                this.StationGroupOptionType = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "StationGroupOptionType", localFunction));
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
            CMM.Data.UpdateField(TallyStationGroupOption.MasterTableID, fieldName, this.TallyStationGroupOptionID, fieldValue);
        }
        public static void Update(int tallyStationGroupOptionID, string fieldName, object fieldValue, bool trackChanges = false)
        {
            TallyStationGroupOption tallyStationGroupOption = new TallyStationGroupOption(tallyStationGroupOptionID);
            tallyStationGroupOption.Update(fieldName, fieldValue, trackChanges);
        }
        /*************************************************************************/
        /*************************************************************************/
        public string Add()
        {
            NielsenStation[] nielsenStationList = NielsenStation.List();

            if (this.StationGroupOptionType ==1 )
            {
                this.IHeartMediaProgrammingTypeID = 0;

                if (this.CMMStationID == 0)
                {
                    return CMM.JSON.jsonWrite(false, "Select a Station");
                }

                CMM.NielsenStation nielsenStation = CMM.NielsenStation.FindByCMMStationID(nielsenStationList, this.CMMStationID);

                if (nielsenStation.NielsenStationID == 0)
                {
                    return CMM.JSON.jsonWrite(false, "Can't find Nielsen Station");
                }

            }
            else
            {
                if (this.IHeartMediaProgrammingTypeID == 0)
                {
                    return CMM.JSON.jsonWrite(false, "Select a Proramming Type");
                }
            }

            DatabaseConnect data = new DatabaseConnect();
            try
            {
                data.StoredProcedure = "TallyStationGroup_Process";
                data.AddParam("@Type", "tally-station-group-option-add");
                data.AddParam("@TallyStationGroupID", this.TallyStationGroupID);
                data.AddParam("@NielsenStationID", this.NielsenStationID);
                data.AddParam("@IHeartMediaProgrammingTypeID", this.IHeartMediaProgrammingTypeID);
                data.AddParam("@StationGroupOptionType", this.StationGroupOptionType);
                data.AddParam("@UserName", Functions.CurrentUser());
                this.TallyStationGroupOptionID = data.NewID(true);
            }
            catch (Exception ex)
            {
                return CMM.JSON.jsonWrite(false, "There was a problem: " + ex.Message);
            }
            finally
            {
                data.Dispose();
            }

            return CMM.JSON.jsonWrite(true, this.TallyStationGroupOptionID.ToString());
        }              
        /*************************************************************************/

        /*************************************************************************/
         public string Remove()
        {
            this.Update("DateRemoved", "getdate()");
            this.Update("RemovedBy", Functions.CurrentUser());
            return CMM.JSON.jsonWrite(true, "");

        }
        public static string Remove(int tallyStationGroupOptionID)
        {
            TallyStationGroupOption tallyStationGroupOption = new TallyStationGroupOption(tallyStationGroupOptionID);
            return tallyStationGroupOption.Remove();


        }
        /*************************************************************************/

        /*************************************************************************/
        public static TallyStationGroupOption[] List(int tallyStationGroupID)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            TallyStationGroupOption[] list = null;
            int counter = 0;
            string localFunction = "TallyStationGroupOption.List()";

            try
            {
                data.StoredProcedure = "TallyStationGroup_Process";
                data.AddParam("@Type", "tally-station-group-option-list");
                data.AddParam("@TallyStationGroupID", tallyStationGroupID);
                dt = data.GetData(true, localFunction);
                list = new TallyStationGroupOption[dt.Rows.Count];
                foreach (DataRow row in dt.Rows)
                {
                    list[counter] = new TallyStationGroupOption();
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
