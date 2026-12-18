using Json.Net;
using System;
using System.Data;

namespace CMM
{

    public class TallyDemoStandardIAC
    {
        #region
        /*************************************************************************/
        public const int MasterTableID = 0;
        /*************************************************************************/

        public int TallyDemoStandardIACID = 0;
        public int Age = 0;
        public int Gender= 0;
        public string Ethnic = "";       

        /*************************************************************************/
        public bool ValidRecord = false;
        #endregion

        #region
        public TallyDemoStandardIAC(int tallyDemoStandardIAC)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            string localFunction = "TallyDemoStandardIAC(int)";

            try
            {
                data.StoredProcedure = "TallyDemoStandardIAC_Process";
                data.AddParam("@Type", "tally-demo-standard-iac-information");
                data.AddParam("@TallyDemoStandardIACID", tallyDemoStandardIAC);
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
                log.AddNote("TallyDemoStandardIACID", TallyDemoStandardIACID);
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
        public TallyDemoStandardIAC()
        {

        }
        #endregion

        #region
        public void LoadRecord(DataRow row, string function)
        {
            string localFunction = "TallyDemoStandardIAC.LoadRecord(" + function + ")";

            try
            {
                this.TallyDemoStandardIACID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "TallyDemoStandardIACID", localFunction));
                this.Age = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "Age", localFunction));
                this.Gender = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "Gender", localFunction));
                this.Ethnic = DatabaseConnect.DataRowField(row, "Ethnic", localFunction);              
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
            CMM.Data.UpdateField(TallyDemoStandardIAC.MasterTableID, fieldName, this.TallyDemoStandardIACID, fieldValue, trackChanges);
        }
        public static string Update(int tallyDemoStandardIAC, string fieldName, object fieldValue, bool trackChanges = false)
        {
            TallyDemoStandardIAC record = new TallyDemoStandardIAC(tallyDemoStandardIAC);
            record.Update(fieldName, fieldValue, trackChanges);
            return CMM.JSON.jsonWrite(true, "success");
        }
        //++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++             

        //++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++             
        public static TallyDemoStandardIAC Find(CMM.TallyDemoStandardIAC[] demoList, int age, int gender, string ethnic)
        {
            CMM.TallyDemoStandardIAC findTallyDemoStandardIAC = new TallyDemoStandardIAC();

            for (int counter = 0; counter < demoList.Length; counter++)
            {
                CMM.TallyDemoStandardIAC checkTallyDemoStandardIAC = demoList[counter];

                if (checkTallyDemoStandardIAC.Age == age)
                {
                    if (checkTallyDemoStandardIAC.Gender == gender)
                    {
                        if (checkTallyDemoStandardIAC.Ethnic == ethnic)
                        {
                            return checkTallyDemoStandardIAC;
                        }
                    }
                }
            }

            return findTallyDemoStandardIAC;
        }
        #endregion

        #region
        public static TallyDemoStandardIAC[] List()
        {
            string localFunction = "TallyDemoStandardIAC.List()";
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            int rowCounter = 0;
            TallyDemoStandardIAC[] list = null;

            try
            {

                data.StoredProcedure = "TallyDemoStandardIAC_Process";
                data.AddParam("@Type", "tally-demo-standard-iac-list");
                dt = data.GetData(true, localFunction);
                list = new TallyDemoStandardIAC[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    list[rowCounter] = new TallyDemoStandardIAC();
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
