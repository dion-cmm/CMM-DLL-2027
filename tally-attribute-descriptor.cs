using System;
using System.Data;

namespace CMM
{
    public class TallyAttributeDescriptor
    {
        #region
        /*************************************************************************/
        public const int MasterTableID = 461;
        /*************************************************************************/

        public int TallyAttributeDescriptorID = 0;
         public string DataType = "";
         public string Description = "";
         public string EntityType = "";
         public string Name = "";
        public bool StandardRecord = false;
        public int ShowOrder = 0;

        public string Notes = "";

        public bool OperandEqual = false;        
        public bool OperandNotEqual = false;
        public bool OperandGreaterThan = false;
        public bool OperandGreaterThanEqual = false;
        public bool OperandLessThan = false;
        public bool OperandLessThanEqal = false;
        public bool OperandIn = false;

        //internal use
        public bool MarketBased = false;
        public bool NewRecord = false;
        public bool CustomDescriptor = false;

         public string DateAdded = "";
        public string AddedBy = "";
         public string DateRemoved = "";
         public string RemovedBy = "";

        /*************************************************************************/
        public bool ValidRecord = false;

        #endregion

        #region
        public TallyAttributeDescriptor(int tallyAttributeDescriptorID)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            string localFunction = "TallyAttributeDescriptor(int)";

            try
            {
                data.StoredProcedure = "TallyAttributeDescriptor_Process";
                data.AddParam("@Type", "tally-attribute-descriptor-information");
                data.AddParam("@TallyAttributeDescriptorID", tallyAttributeDescriptorID);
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
                log.AddNote("tallyAttributeDescriptorID", tallyAttributeDescriptorID);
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
        public TallyAttributeDescriptor()
        {

        }
        #endregion

        #region
        public void LoadRecord(DataRow row, string function)
        {
            string localFunction = "TallyAttributeDescriptor.LoadRecord(" + function + ")";

            try
            {
                this.TallyAttributeDescriptorID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "TallyAttributeDescriptorID", localFunction));
                this.DataType = DatabaseConnect.DataRowField(row, "DataType", localFunction);
                this.Notes = DatabaseConnect.DataRowField(row, "Notes", localFunction);
                this.Description = DatabaseConnect.DataRowField(row, "Description", localFunction);
                this.EntityType = DatabaseConnect.DataRowField(row, "EntityType", localFunction);
                this.Name = DatabaseConnect.DataRowField(row, "Name", localFunction);
                this.ShowOrder = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "ShowOrder", localFunction));
                this.StandardRecord = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "StandardRecord", localFunction));
                
                this.OperandEqual = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "OperandEqual", localFunction));
                this.OperandIn = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "OperandIn", localFunction));
                this.OperandNotEqual = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "OperandNotEqual", localFunction));
                this.OperandGreaterThan = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "OperandGreaterThan", localFunction));
                this.OperandGreaterThanEqual = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "OperandGreaterThanEqual", localFunction));
                this.OperandLessThan = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "OperandLessThan", localFunction));
                this.OperandLessThanEqal = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "OperandLessThanEqal", localFunction));

                this.MarketBased = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "MarketBased", localFunction));
                this.NewRecord = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "NewRecord", localFunction));
                this.CustomDescriptor = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "CustomDescriptor", localFunction));

                this.DateAdded = DatabaseConnect.DataRowField(row, "DateAdded", localFunction);
                this.AddedBy = DatabaseConnect.DataRowField(row, "AddedBy", localFunction);
                this.DateRemoved = DatabaseConnect.DataRowField(row, "DateRemoved", localFunction);
                this.RemovedBy = DatabaseConnect.DataRowField(row, "RemovedBy", localFunction);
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
            CMM.Data.UpdateField(TallyAttributeDescriptor.MasterTableID, fieldName, this.TallyAttributeDescriptorID, fieldValue, trackChanges);
        }
        public static string Update(int tallyAttributeDescriptorID, string fieldName, object fieldValue, bool trackChanges = false)
        {
            TallyAttributeDescriptor tallyAttributeDescriptor = new TallyAttributeDescriptor(tallyAttributeDescriptorID);
            tallyAttributeDescriptor.Update(fieldName, fieldValue, trackChanges);
            return CMM.JSON.jsonWrite(true, "success");
        }

        public string UpdateForm()
        {
            this.Update("Description", this.Description);
            this.Update("Name", this.Name);
            this.Update("DataType", this.DataType);           
            this.Update("OperandEqual", this.OperandEqual);
            this.Update("OperandNotEqual", this.OperandNotEqual);
            this.Update("OperandGreaterThan", this.OperandGreaterThan);
            this.Update("OperandGreaterThanEqual", this.OperandGreaterThanEqual);
            this.Update("OperandLessThan", this.OperandLessThan);
            this.Update("OperandLessThanEqal", this.OperandLessThanEqal);
            this.Update("OperandIn", this.OperandIn);
            this.Update("StandardRecord", this.StandardRecord);
            this.Update("MarketBased", this.MarketBased);
            this.Update("CustomDescriptor", this.CustomDescriptor);
            this.Update("Notes", this.Notes);

            return CMM.JSON.jsonWrite(true, "success");

        }
        //++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++             

        //++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++             
        public static string Remove(int tallyAttributeDescriptorID)
        {
            TallyAttributeDescriptor tallyAttributeDescriptor = new TallyAttributeDescriptor(tallyAttributeDescriptorID);
            return tallyAttributeDescriptor.Remove();
        }
         public string Remove()
        {
            if (this.TallyAttributeDescriptorID == 0)
            {
                return CMM.JSON.jsonWrite(false, "Can't remove this Attribute");
            }

            this.Update("DateRemoved", "getdate()");
            this.Update("RemovedBy", Functions.CurrentUser());
            return CMM.JSON.jsonWrite(true, "success");
        }
        //++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++             
        public string Add()
        {
            string localFunction = "TallyAttributeDescriptor.Add()";
          
            if (string.IsNullOrEmpty(this.Name))
            {
                return CMM.JSON.jsonWrite(false, "You need to enter a name");
            }

            DatabaseConnect data = new DatabaseConnect();
            try
            {

                data.StoredProcedure = "TallyAttributeDescriptor_Process";
                data.AddParam("@Type", "tally-attribute-descriptor-add");
                data.AddParam("@Name", this.Name);
                data.AddParam("@UserName", Functions.CurrentUser());
                this.TallyAttributeDescriptorID = data.NewID(true);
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

            if (this.TallyAttributeDescriptorID > 0)
            {
                if (!string.IsNullOrEmpty(this.Description))
                {
                    this.Update("Description", this.Description);
                }
                if (!string.IsNullOrEmpty(this.DataType))
                {
                    this.Update("DataType", this.DataType);
                }

                this.Update("OperandEqual", this.OperandEqual);
                this.Update("OperandNotEqual", this.OperandNotEqual);
                this.Update("OperandGreaterThan", this.OperandGreaterThan);
                this.Update("OperandGreaterThanEqual", this.OperandGreaterThanEqual);
                this.Update("OperandLessThan", this.OperandLessThan);
                this.Update("OperandLessThanEqal", this.OperandLessThanEqal);
                this.Update("OperandIn", this.OperandIn);
                this.Update("StandardRecord", this.StandardRecord);
                this.Update("MarketBased", this.MarketBased);
                this.Update("CustomDescriptor", this.CustomDescriptor);

                return CMM.JSON.jsonWrite(true, this.TallyAttributeDescriptorID.ToString());
            }
            else
            {
                return CMM.JSON.jsonWrite(false, "There was a problem adding the record");
            }


        }

        #endregion

        #region
        public static TallyAttributeDescriptor[] List(string viewType = "")
        {
            string localFunction = "TallyAttributeDescriptor.List()";
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            int rowCounter = 0;
            TallyAttributeDescriptor[] list = null;

            try
            {

                data.StoredProcedure = "TallyAttributeDescriptor_Process";
                data.AddParam("@Type", "tally-attribute-descriptor-list");
                dt = data.GetData(true, localFunction);
                list = new TallyAttributeDescriptor[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    list[rowCounter] = new TallyAttributeDescriptor();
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

            switch (Functions.LowerCase(viewType))
            {
                case "standard":
                    list = Array.FindAll(list, x => x.StandardRecord == true);
                    break;
                case "advanced":
                    list = Array.FindAll(list, x => x.StandardRecord == false);
                    break;
            }
            return list;
        }
        public static TallyAttributeDescriptor[] ListStandard()
        {
            TallyAttributeDescriptor[] tallyAttributeDescriptorList = List();
            tallyAttributeDescriptorList = Array.FindAll(tallyAttributeDescriptorList, x => x.StandardRecord == true);

            return tallyAttributeDescriptorList;
        }
        public static TallyAttributeDescriptor[] ListNonStandard()
        {
            TallyAttributeDescriptor[] tallyAttributeDescriptorList = List();
            tallyAttributeDescriptorList = Array.FindAll(tallyAttributeDescriptorList, x => x.StandardRecord == true);

            return tallyAttributeDescriptorList;
        }
        public static DropDownData[] DropDownList(TallyAttributeDescriptor[] tallyAttributeDescriptorList)
        {
            CMM.DropDownData[] dropDownList = new CMM.DropDownData[tallyAttributeDescriptorList.Length];
            int recordCounter = 0;

            //if there are no records
            if (tallyAttributeDescriptorList.Length == 0)
            {
                dropDownList = new CMM.DropDownData[1];
                dropDownList[0] = new DropDownData();
                dropDownList[0].DropDownValue = "0";
                dropDownList[0].DropDownDescription = "-- None Available -- ";
                return dropDownList;
            }

            for (int counter = 0; counter < tallyAttributeDescriptorList.Length; counter++)
            {
                CMM.TallyAttributeDescriptor tallyAttributeDescriptor = tallyAttributeDescriptorList[counter];

                dropDownList[recordCounter] = new DropDownData();
                dropDownList[recordCounter].DropDownValue = tallyAttributeDescriptor.TallyAttributeDescriptorID.ToString();
                dropDownList[recordCounter].DropDownDescription = tallyAttributeDescriptor.Description;
                recordCounter++;
            }

            return dropDownList;

        }
        public static TallyAttributeDescriptor Find(TallyAttributeDescriptor[] tallyAttributeDescriptorList, string valueName)
        {

            TallyAttributeDescriptor initialTallyAttributeDescriptor = new TallyAttributeDescriptor();

            for (int counter = 0; counter < tallyAttributeDescriptorList.Length; counter++)
            {
                TallyAttributeDescriptor checkTallyAttributeDescriptor = tallyAttributeDescriptorList[counter];

                if (checkTallyAttributeDescriptor.Name == valueName)
                {
                    return checkTallyAttributeDescriptor;
                }
            }

            return initialTallyAttributeDescriptor;
        }
        #endregion
    }
}
