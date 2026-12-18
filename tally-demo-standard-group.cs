using System;
using System.Data;

namespace CMM
{

    public class TallyDemoStandardGroup
    {
        /*************************************************************************/
        public const int MasterTableID = 482;
        /*************************************************************************/

        //fields setup
        /*************************************************************************/
        public int TallyDemoStandardGroupID = 0;
        public int TallyReportGroupDemoID = 0;
        public int TallyDemoStandardID = 0;

        //add/remove
         public string DateAdded = "";
        public string AddedBy = "";

        public TallyDemoStandardGroupOption[] OptionList = null;

        public bool ValidRecord = false;
        /*************************************************************************/

        /*************************************************************************/
        public TallyDemoStandardGroup() { }
        public TallyDemoStandardGroup(int tallyDemoStandardGroupOptionID)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            string localFunction = "TallyDemoStandardGroup(int)";
            try
            {
                data.StoredProcedure = "TallyDemoStandardGroup_Process";
                data.AddParam("@Type", "tally-data-pull-filter-group-information");
                data.AddParam("@TallyDemoStandardGroupOptionID", tallyDemoStandardGroupOptionID);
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
            string localFunction = "TallyDemoStandardGroup.LoadRecord(" + function + ")";
            try
            {
                this.TallyDemoStandardGroupID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "TallyDemoStandardGroupID", localFunction));
                this.TallyDemoStandardID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "TallyDemoStandardID", localFunction));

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
            CMM.Data.UpdateField(TallyDemoStandardGroup.MasterTableID, fieldName, this.TallyDemoStandardGroupID, fieldValue);
        }
        public static void Update(int tallyDemoStandardGroupID, string fieldName, object fieldValue, bool trackChanges = false)
        {
            TallyDemoStandardGroup tallyDemoStandardGroup = new TallyDemoStandardGroup(tallyDemoStandardGroupID);
            tallyDemoStandardGroup.Update(fieldName, fieldValue, trackChanges);
        }
        /*************************************************************************/
        /*************************************************************************/
        public string Add()
        {
            DatabaseConnect data = new DatabaseConnect();

            if ((this.TallyReportGroupDemoID == 0) && (this.TallyDemoStandardID == 0))
            {
                return CMM.JSON.jsonWrite(false, "There was a problem adding filter");
            }

            
            try
            {
                data.StoredProcedure = "TallyDemoStandardGroup_Process";
                data.AddParam("@Type", "tally-data-pull-filter-group-add");
                data.AddParam("@TallyReportGroupDemoID", this.TallyReportGroupDemoID);
                data.AddParam("@TallyDemoStandardID", this.TallyDemoStandardID);
                data.AddParam("@UserName", Functions.CurrentUser());
                this.TallyDemoStandardGroupID = data.NewID(true);
            }
            catch (Exception ex)
            {
                return CMM.JSON.jsonWrite(false, "There was a problem: " + ex.Message);
            }
            finally
            {
                data.Dispose();
            }
            return CMM.JSON.jsonWrite(true, this.TallyDemoStandardGroupID.ToString());
        }
        public static string Add(int tallyReportGroupDemoID, int tallyDemoStandardID, string filterGroupName)      
        {
            TallyDemoStandardGroup TallyDemoStandardGroup = new TallyDemoStandardGroup();
            TallyDemoStandardGroup.TallyReportGroupDemoID = tallyReportGroupDemoID;
            TallyDemoStandardGroup.TallyDemoStandardID = tallyDemoStandardID;
            return TallyDemoStandardGroup.Add();
        }
        /*************************************************************************/

        /*************************************************************************/
        public static string Remove(int tallyDemoStandardGroupID)
        {
            DatabaseConnect data = new DatabaseConnect();
            try
            {
                data.StoredProcedure = "TallyDemoStandardGroup_Process";
                data.AddParam("@Type", "tally-data-pull-filter-group-remove");
                data.AddParam("@TallyDemoStandardGroupID", tallyDemoStandardGroupID);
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
        /*************************************************************************/

        /*************************************************************************/
        public static TallyDemoStandardGroup[] ListByTabFilter(int tallyReportGroupDemoID)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            TallyDemoStandardGroup[] list = null;
            int counter = 0;
            string localFunction = "TallyDemoStandardGroup.ListByTabFilter()";

            try
            {
                data.StoredProcedure = "TallyDemoStandardGroup_Process";
                data.AddParam("@Type", "tally-data-pull-filter-list-by-tab");
                data.AddParam("@TallyReportGroupDemoID", tallyReportGroupDemoID);
                dt = data.GetData(true, localFunction);
                list = new TallyDemoStandardGroup[dt.Rows.Count];
                foreach (DataRow row in dt.Rows)
                {
                    list[counter] = new TallyDemoStandardGroup();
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
                //*****************************************************
                
                //*****************************************************
                dt.Dispose();
                data.Dispose();
            }

            return list;
        }
        public static TallyDemoStandardGroup[] ListByStandard(int tallyDemoStandardID)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            TallyDemoStandardGroup[] list = null;
            int counter = 0;
            string localFunction = "TallyDemoStandardGroup.ListListByStandardByTab()";

            try
            {
                data.StoredProcedure = "TallyDemoStandardGroup_Process";
                data.AddParam("@Type", "tally-data-pull-filter-list-by-standard");
                data.AddParam("@TallyDemoStandardID", tallyDemoStandardID);
                dt = data.GetData(true, localFunction);
                list = new TallyDemoStandardGroup[dt.Rows.Count];
                foreach (DataRow row in dt.Rows)
                {
                    list[counter] = new TallyDemoStandardGroup();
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

        public static TallyDemoStandardGroup[] CleanGroupList(TallyDemoStandardGroup[] filterGroupList)
        {
            for (int groupCounter = 0; groupCounter < filterGroupList.Length; groupCounter++)
            {
                TallyDemoStandardGroup tallyDemoStandardGroup = filterGroupList[groupCounter];
                tallyDemoStandardGroup.ValidRecord = true;

                tallyDemoStandardGroup.GetOptionList();

                if (tallyDemoStandardGroup.OptionList.Length == 0)
                {
                    TallyDemoStandardGroup.Remove(tallyDemoStandardGroup.TallyDemoStandardGroupID);
                    tallyDemoStandardGroup.ValidRecord = false;
                }
            }

            filterGroupList = Array.FindAll(filterGroupList, x => x.ValidRecord);

            return filterGroupList;
        }
         public string GetFullName()
        {
            if (this.TallyDemoStandardID > 0)
            {
                CMM.TallyDemoStandard tallyDemoStandard = new TallyDemoStandard(this.TallyDemoStandardID);
                return tallyDemoStandard.DemoStandardName;
            }

            return "Filter Group";
        }

        public void GetOptionList()
        {
            this.OptionList = TallyDemoStandardGroupOption.ListByGroup(this.TallyDemoStandardGroupID);
        }
    }

    public class TallyDemoStandardGroupOption
    {
        /*************************************************************************/
        public const int MasterTableID = 483;
        /*************************************************************************/

        //fields setup
        /*************************************************************************/
        public int TallyDemoStandardGroupOptionID = 0;
        public int TallyDemoStandardGroupID = 0;
        public int TallyAttributeDescriptorID = 0;
        public string Operand = "";
        public string OptionValues = "";

        //add/remove
         public string DateAdded = "";
        public string AddedBy = "";

        public bool ValidRecord = false;
        /*************************************************************************/

        /*************************************************************************/
        public TallyDemoStandardGroupOption() { }
        public TallyDemoStandardGroupOption(int tallyDemoStandardGroupOptionID)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            string localFunction = "TallyDemoStandardGroupOption(int)";
            try
            {
                data.StoredProcedure = "TallyDemoStandardGroup_Process";
                data.AddParam("@Type", "tally-data-pull-filter-group-option-information");
                data.AddParam("@TallyDemoStandardGroupOptionID", tallyDemoStandardGroupOptionID);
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
            string localFunction = "TallyDemoStandardGroupOption.LoadRecord(" + function + ")";
            try
            {
                this.TallyDemoStandardGroupOptionID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "TallyDemoStandardGroupOptionID", localFunction));
                this.TallyDemoStandardGroupID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "TallyDemoStandardGroupID", localFunction));
                this.TallyAttributeDescriptorID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "TallyAttributeDescriptorID", localFunction));
                this.TallyAttributeDescriptorID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "TallyAttributeDescriptorID", localFunction));
                this.Operand = DatabaseConnect.DataRowField(row, "Operand", localFunction);
                this.OptionValues = DatabaseConnect.DataRowField(row, "OptionValues", localFunction);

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
            CMM.Data.UpdateField(TallyDemoStandardGroupOption.MasterTableID, fieldName, this.TallyDemoStandardGroupOptionID, fieldValue);
        }
        public static void Update(int tallyDemoStandardGroupOptionID, string fieldName, object fieldValue, bool trackChanges = false)
        {
            TallyDemoStandardGroupOption tallyDemoStandardGroupOption= new TallyDemoStandardGroupOption(tallyDemoStandardGroupOptionID);
            tallyDemoStandardGroupOption.Update(fieldName, fieldValue, trackChanges);
        }
        /*************************************************************************/
        /*************************************************************************/
        public string Add()
        {
            DatabaseConnect data = new DatabaseConnect();
            try
            {
                data.StoredProcedure = "TallyDemoStandardGroup_Process";
                data.AddParam("@Type", "tally-data-pull-filter-group-option-add");
                data.AddParam("@TallyDemoStandardGroupID", this.TallyDemoStandardGroupID);
                data.AddParam("@TallyAttributeDescriptorID", this.TallyAttributeDescriptorID);
                data.AddParam("@Operand", this.Operand);
                data.AddParam("@OptionValues", this.OptionValues);
                data.AddParam("@UserName", Functions.CurrentUser());
                this.TallyDemoStandardGroupOptionID = data.NewID(true);
            }
            catch (Exception ex)
            {
                return CMM.JSON.jsonWrite(false, "There was a problem: " + ex.Message);
            }
            finally
            {
                data.Dispose();
            }

           
            return CMM.JSON.jsonWrite(true, this.TallyDemoStandardGroupOptionID.ToString());
        }
        public static string Add(int tallyDemoStandardGroupID, int tallyAttributeDescriptorID, string operand, string optionValues)
        {
            TallyDemoStandardGroupOption tallyDemoStandardGroupOption  = new TallyDemoStandardGroupOption();
            tallyDemoStandardGroupOption.TallyDemoStandardGroupID = tallyDemoStandardGroupID;
            tallyDemoStandardGroupOption.TallyAttributeDescriptorID = tallyAttributeDescriptorID;
            tallyDemoStandardGroupOption.Operand = operand;
            tallyDemoStandardGroupOption.OptionValues = optionValues;
            return tallyDemoStandardGroupOption.Add();
        }

        public static string AddStandardFilter(int tallyDemoStandardGroupID, int tallyDemoStandardID)
        {
            TallyDemoStandardGroupOption tallyDemoStandardGroupOption = new TallyDemoStandardGroupOption();
            tallyDemoStandardGroupOption.TallyDemoStandardGroupID = tallyDemoStandardGroupID;
            tallyDemoStandardGroupOption.Operand = "=";
            return tallyDemoStandardGroupOption.Add();
        }
        /*************************************************************************/

        /*************************************************************************/
        public static string Remove(int tallyDemoStandardGroupOptionID)
        {
            DatabaseConnect data = new DatabaseConnect();
            try
            {
                data.StoredProcedure = "TallyDemoStandardGroup_Process";
                data.AddParam("@Type", "tally-data-pull-filter-group-option-remove");
                data.AddParam("@TallyDemoStandardGroupOptionID", tallyDemoStandardGroupOptionID);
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
        /*************************************************************************/

        /*************************************************************************/
        public static TallyDemoStandardGroupOption[] ListByGroup(int tallyDemoStandardGroupID)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            TallyDemoStandardGroupOption[] list = null;
            int counter = 0;
            string localFunction = "TallyDemoStandardGroupOption.ListByGroup()";

            try
            {
                data.StoredProcedure = "TallyDemoStandardGroup_Process";
                data.AddParam("@Type", "tally-data-pull-filter-group-option-list-by-group");
                data.AddParam("@TallyDemoStandardGroupID", tallyDemoStandardGroupID);
                dt = data.GetData(true, localFunction);
                list = new TallyDemoStandardGroupOption[dt.Rows.Count];
                foreach (DataRow row in dt.Rows)
                {
                    list[counter] = new TallyDemoStandardGroupOption();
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
