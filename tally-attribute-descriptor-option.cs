using System;
using System.Data;

namespace CMM
{
    public class TallyAttributeDescriptorOption
    {
        /*************************************************************************/
        public const int MasterTableID = 470;
        /*************************************************************************/

        public int TallyAttributeDescriptorOptionID = 0;
        public int TallyAttributeDescriptorID = 0;
         public string Code = "";
        public int ShowOrder = 0;
       // public stringOptionalDisplayText = "";
         public string Description = "";
         public string DateAdded = "";
        public string AddedBy = "";
        public bool NewRecord = false;

        //
        public TallyAttributeDescriptor TallyAttributeDescriptor = null;


        #region
        public TallyAttributeDescriptorOption() { }
        public TallyAttributeDescriptorOption(int tallyAttributeDescriptorOptionID)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            string localFunction = "TallyAttributeDescriptorOption(int)";

            try
            {
                data.StoredProcedure = "TallyAttributeDescriptorOption_Process";
                data.AddParam("@Type", "tally-attribute-descriptor-option-information");
                data.AddParam("@TallyAttributeDescriptorOptionID", tallyAttributeDescriptorOptionID);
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
                log.AddNote("tallyAttributeDescriptorOptionID", tallyAttributeDescriptorOptionID);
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
        #endregion

        #region
        public void LoadRecord(DataRow row, string function)
        {
            string localFunction = "TallyAttributeDescriptorOption.LoadRecord(" + function + ")";

            try
            {
                this.TallyAttributeDescriptorOptionID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "TallyAttributeDescriptorOptionID", localFunction));
                this.TallyAttributeDescriptorID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "TallyAttributeDescriptorID", localFunction));
                this.Code = DatabaseConnect.DataRowField(row, "Code", localFunction);
                this.Description = DatabaseConnect.DataRowField(row, "Description", localFunction);
                this.ShowOrder = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "ShowOrder", localFunction));
                this.NewRecord = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "NewRecord", localFunction));


                this.DateAdded = DatabaseConnect.DataRowField(row, "DateAdded", localFunction);
                this.AddedBy = DatabaseConnect.DataRowField(row, "AddedBy", localFunction);

                this.TallyAttributeDescriptor = new TallyAttributeDescriptor();
                this.TallyAttributeDescriptor.LoadRecord(row, localFunction);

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
            CMM.Data.UpdateField(TallyAttributeDescriptorOption.MasterTableID, fieldName, this.TallyAttributeDescriptorOptionID, fieldValue, trackChanges);
        }
        public static string Update(int tallyAttributeDescriptorOptionID, string fieldName, object fieldValue, bool trackChanges = false)
        {
            TallyAttributeDescriptorOption attributeDescriptorOption = new TallyAttributeDescriptorOption(tallyAttributeDescriptorOptionID);
            attributeDescriptorOption.Update(fieldName, fieldValue, trackChanges);
            return CMM.JSON.jsonWrite(true, "success");
        }

        public string UpdateForm()
        {
            this.Update("Code", this.Code);
            this.Update("Description", this.Description);

            return CMM.JSON.jsonWrite(true, "success");
        }
        //++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++             

        //++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++             
        public static string Remove(int tallyAttributeDescriptorOptionID)
        {
            TallyAttributeDescriptorOption attributeDescriptorOption = new TallyAttributeDescriptorOption(tallyAttributeDescriptorOptionID);
            return attributeDescriptorOption.Remove();
        }
         public string Remove()
        {
            string localFunction = "CMM.TallyAttributeDescriptorOption.Remove()";

            DatabaseConnect data = new DatabaseConnect();
            try
            {

                data.StoredProcedure = "TallyAttributeDescriptorOption_Process";
                data.AddParam("@Type", "tally-attribute-descriptor-option-remove");
                data.AddParam("@TallyAttributeDescriptorOptionID", this.TallyAttributeDescriptorOptionID);
                data.Execute();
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


            return CMM.JSON.jsonWrite(true, "success");
        }
        //++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++             
        public string Add()
        {
            string localFunction = "TallyAttributeDescriptorOption.Add()";

            if (string.IsNullOrEmpty(this.Code))
            {
                return CMM.JSON.jsonWrite(false, "You need to enter a name for the code");
            }

            DatabaseConnect data = new DatabaseConnect();
            try
            {

                data.StoredProcedure = "TallyAttributeDescriptorOption_Process";
                data.AddParam("@Type", "tally-attribute-descriptor-option-add");
                data.AddParam("@Description", this.Description);
                data.AddParam("@Code", this.Code);
                data.AddParam("@TallyAttributeDescriptorID", this.TallyAttributeDescriptorID);
                this.TallyAttributeDescriptorOptionID = data.NewID(true);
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

            if (this.TallyAttributeDescriptorOptionID > 0)
            {
                return CMM.JSON.jsonWrite(true, this.TallyAttributeDescriptorOptionID.ToString());
            }
            else
            {
                return CMM.JSON.jsonWrite(false, "There was a problem adding the record");
            }


        }

        public static void ReOrder(string tallyAttributeDescriptorOptionIDList)
        {
            string[] tallyAttributeDescriptorOptionIDArray = Functions.Split(tallyAttributeDescriptorOptionIDList);

            int showOrder = 0;
            for (int counter = 0; counter < tallyAttributeDescriptorOptionIDArray.Length; counter++)
            {
                int tallyAttributeDescriptorOptionID = Functions.cmm_cint(tallyAttributeDescriptorOptionIDArray[counter]);

                if (tallyAttributeDescriptorOptionID > 0)
                {
                    showOrder++;
                    Update(tallyAttributeDescriptorOptionID, "ShowOrder", showOrder);
                }

            }
        }
        #endregion

        #region
        public static TallyAttributeDescriptorOption[] List(int tallyAttributeDescriptorID = 0)
        {
            string localFunction = "TallyAttributeDescriptorOption.List()";
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            int rowCounter = 0;
            TallyAttributeDescriptorOption[] list = null;

            try
            {

                data.StoredProcedure = "TallyAttributeDescriptorOption_Process";
                data.AddParam("@Type", "tally-attribute-descriptor-option-list");
                data.AddParam("@TallyAttributeDescriptorID", tallyAttributeDescriptorID);
                dt = data.GetData(true, localFunction);
                list = new TallyAttributeDescriptorOption[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    list[rowCounter] = new TallyAttributeDescriptorOption();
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



        public static TallyAttributeDescriptorOption Find(TallyAttributeDescriptorOption[] tallyAttributeDescriptorOptionList, TallyAttributeDescriptorOption newTallyAttributeDescriptorOption)
        {

            TallyAttributeDescriptorOption initialTallyAttributeDescriptorOption = new TallyAttributeDescriptorOption();

            for (int counter = 0; counter < tallyAttributeDescriptorOptionList.Length; counter++)
            {
                TallyAttributeDescriptorOption checkTallyAttributeDescriptorOption = tallyAttributeDescriptorOptionList[counter];

                if (checkTallyAttributeDescriptorOption.TallyAttributeDescriptorID == newTallyAttributeDescriptorOption.TallyAttributeDescriptorID)
                {
                    if (checkTallyAttributeDescriptorOption.Code == newTallyAttributeDescriptorOption.Code)
                    {
                        return checkTallyAttributeDescriptorOption;
                    }
                }
            }

            return initialTallyAttributeDescriptorOption;
        }

         public string GetDisplayName()
        {
           
            return this.Description;
        }

        #endregion
    }


}
