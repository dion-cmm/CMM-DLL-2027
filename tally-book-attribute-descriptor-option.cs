using System;
using System.Data;

namespace CMM
{
    public class TallyBookAttributeDescriptorOption
    {
        /*************************************************************************/
        public const int MasterTableID = 471;
        /*************************************************************************/

        public int TallyBookAttributeDescriptorOptionID = 0;
        public int TallyBookID = 0;
        public int TallyAttributeDescriptorOptionID = 0;
        public int SortSequence = 0;
         public string DateAdded = "";

        #region
        public TallyBookAttributeDescriptorOption() { }
        public TallyBookAttributeDescriptorOption(int tallyBookAttributeDescriptorOptionID)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            string localFunction = "TallyBookAttributeDescriptorOption(int)";

            try
            {
                data.StoredProcedure = "TallyBookAttributeDescriptorOption_Process";
                data.AddParam("@Type", "tally-book-attribute-descriptor-option-information");
                data.AddParam("@TallyBookAttributeDescriptorOptionID", tallyBookAttributeDescriptorOptionID);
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
                log.AddNote("tallyBookAttributeDescriptorOptionID", tallyBookAttributeDescriptorOptionID);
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
            string localFunction = "TalllyBookAttributeDescriptor.LoadRecord(" + function + ")";

            try
            {
                this.TallyBookAttributeDescriptorOptionID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "TallyBookAttributeDescriptorOptionID", localFunction));
                this.TallyAttributeDescriptorOptionID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "TallyAttributeDescriptorOptionID", localFunction));
                this.TallyBookID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "TallyBookID", localFunction));
                this.SortSequence = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "SortSequence", localFunction));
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
            CMM.Data.UpdateField(TallyBookAttributeDescriptorOption.MasterTableID, fieldName, this.TallyBookAttributeDescriptorOptionID, fieldValue, trackChanges);
        }
        public static string Update(int tallyBookAttributeDescriptorOptionID, string fieldName, object fieldValue, bool trackChanges = false)
        {
            TallyBookAttributeDescriptorOption attributeDescriptor = new TallyBookAttributeDescriptorOption(tallyBookAttributeDescriptorOptionID);
            attributeDescriptor.Update(fieldName, fieldValue, trackChanges);
            return CMM.JSON.jsonWrite(true, "success");
        }
        //++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++             

        //++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++             

        //++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++             
        public string Add()
        {
            string localFunction = "TalllyBookAttributeDescriptorOption.Add()";

            if (this.TallyAttributeDescriptorOptionID == 0)
            {
                return CMM.JSON.jsonWrite(false, "You need to enter a name for the code");
            }

            if (this.TallyBookID == 0)
            {
                return CMM.JSON.jsonWrite(false, "You need to enter a name for the code");
            }

            DatabaseConnect data = new DatabaseConnect();
            try
            {
                data.StoredProcedure = "TallyBookAttributeDescriptorOption_Process";
                data.AddParam("@Type", "tally-book-attribute-descriptor-option-add");
                data.AddParam("@TallyAttributeDescriptorOptionID", this.TallyAttributeDescriptorOptionID);
                data.AddParam("@TallyBookID", this.TallyBookID);
                data.AddParam("@SortSequence", this.SortSequence);
                this.TallyBookAttributeDescriptorOptionID = data.NewID(true);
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

            if (this.TallyBookAttributeDescriptorOptionID > 0)
            {
                return CMM.JSON.jsonWrite(true, this.TallyBookAttributeDescriptorOptionID.ToString());
            }
            else
            {
                return CMM.JSON.jsonWrite(false, "There was a problem adding the record");
            }
        }
        public static void RemoveByBook(int tallyBookID)
        {
            string localFunction = "TalllyBookAttributeDescriptor.RemoveByBook()";
            DatabaseConnect data = new DatabaseConnect();

            try
            {

                data.StoredProcedure = "TallyBookAttributeDescriptorOption_Process";
                data.AddParam("@Type", "tally-book-attribute-descriptor-option-remove-by-book");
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
        #endregion

        #region
        public static TallyAttributeDescriptorOption[] ListByBook(int tallyBookID)
        {
            string localFunction = "TallyAttributeDescriptorOption.List()";
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            int rowCounter = 0;
            TallyAttributeDescriptorOption[] list = null;

            try
            {

                data.StoredProcedure = "TallyBookAttributeDescriptorOption_Process";
                data.AddParam("@Type", "tally-book-attribute-descriptor-option-list-by-book");
                data.AddParam("@TallyBookID", tallyBookID);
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
        public static TallyAttributeDescriptorOption[] ListByBookAndDescriptor(int tallyBookID, int tallyAttributeDescriptorID)
        {
            //get a list by the book
            TallyAttributeDescriptorOption[] list = ListByBook(tallyBookID);

            //filter out the attribute
            list = Array.FindAll(list, x => x.TallyAttributeDescriptorID == tallyAttributeDescriptorID);

            return list;
        }

        #endregion
    }
}
