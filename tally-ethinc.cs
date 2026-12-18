using System;
using System.Data;

namespace CMM
{


    public class TallyEthnic
    {
        #region
        /*************************************************************************/
        public const int MasterTableID = 467;
        /*************************************************************************/

        public int TallyEthnicID = 0;
         public string EthnicName = "";
         public string DateAdded = "";
        public string AddedBy = "";
         public string DateRemoved = "";
         public string RemovedBy = "";

        /*************************************************************************/
        public bool ValidRecord = false;

        #endregion

        #region
        public TallyEthnic(int tallyEthnicID)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            string localFunction = "TallyEthnic(int)";

            try
            {
                data.StoredProcedure = "TallyEthnic_Process";
                data.AddParam("@Type", "tally-ethnic-information");
                data.AddParam("@TallyEthnicID", tallyEthnicID);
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
                log.AddNote("tallyEthnicID", tallyEthnicID);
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
        public TallyEthnic()
        {

        }
        #endregion

        #region
        public void LoadRecord(DataRow row, string function)
        {
            string localFunction = "TallyEthnic.LoadRecord(" + function + ")";

            try
            {
                this.TallyEthnicID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "TallyEthnicID", localFunction));
                this.EthnicName = DatabaseConnect.DataRowField(row, "EthnicName", localFunction);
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
            CMM.Data.UpdateField(TallyEthnic.MasterTableID, fieldName, this.TallyEthnicID, fieldValue, trackChanges);
        }
        public static string Update(int tallyEthnicID, string fieldName, object fieldValue, bool trackChanges = false)
        {
            TallyEthnic tallyEthnic = new TallyEthnic(tallyEthnicID);
            tallyEthnic.Update(fieldName, fieldValue, trackChanges);
            return CMM.JSON.jsonWrite(true, "success");

        }
        //++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++             

        //++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++             
        public static string Remove(int tallyEthnicID)
        {
            TallyEthnic tallyEthnic = new TallyEthnic(tallyEthnicID);
            return tallyEthnic.Remove();
        }
         public string Remove()
        {
            if (this.TallyEthnicID == 0)
            {
                return CMM.JSON.jsonWrite(false, "Can't remove this ethnic record");
            }

            this.Update("DateRemoved", "getdate()");
            this.Update("RemovedBy", Functions.CurrentUser());
            return CMM.JSON.jsonWrite(true, "success");
        }
        //++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++             
        public string Add()
        {
            string localFunction = "TallyEthnic.Add()";

            if (string.IsNullOrEmpty(this.EthnicName))
            {
                return CMM.JSON.jsonWrite(false, "You need to enter a name for the ethnic");
            }

            DatabaseConnect data = new DatabaseConnect();
            try
            {

                data.StoredProcedure = "TallyEthnic_Process";
                data.AddParam("@Type", "tally-ethnic-add");
                data.AddParam("@EthnicName", this.EthnicName);
                data.AddParam("@UserName", Functions.CurrentUser());
                this.TallyEthnicID = data.NewID(true);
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

            if (this.TallyEthnicID > 0)
            {
                return CMM.JSON.jsonWrite(true, this.TallyEthnicID.ToString());
            }
            else
            {
                return CMM.JSON.jsonWrite(false, "There was a problem adding the show");
            }


        }

        #endregion

        #region
        public static TallyEthnic[] List()
        {
            string localFunction = "TallyEthnic.List()";
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            int rowCounter = 0;
            TallyEthnic[] list = null;

            try
            {

                data.StoredProcedure = "TallyEthnic_Process";
                data.AddParam("@Type", "tally-ethnic-list");
                dt = data.GetData(true, localFunction);
                list = new TallyEthnic[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    list[rowCounter] = new TallyEthnic();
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

        public static TallyEthnic Find(TallyEthnic[] tallyEthnicLIst,  string ethnicName)
        {
            TallyEthnic findTallyEthnic = new TallyEthnic();

            for (int counter = 0; counter < tallyEthnicLIst.Length; counter++)
            {
                TallyEthnic tallyEthnic = tallyEthnicLIst[counter];
                if (tallyEthnic.EthnicName == ethnicName)
                {
                    return tallyEthnic;
                }
            }

            //if we get here we didn't find the station, so let's add it
            findTallyEthnic.EthnicName = ethnicName;
            findTallyEthnic.Add();


            return findTallyEthnic;

        }
        public static DropDownData[] DropDownList(TallyEthnic[] tallyEthnicLIst, int tallyBookID, string headerRow = "")
        {

            if (tallyEthnicLIst == null)
            {
                tallyEthnicLIst = TallyEthnic.List();
            }

            CMM.DropDownData[] dropDownList = new CMM.DropDownData[0];
            int recordCounter = 0;

            if (tallyEthnicLIst != null)
            {
                dropDownList = new CMM.DropDownData[tallyEthnicLIst.Length + 1];
                dropDownList[recordCounter] = new CMM.DropDownData();
                dropDownList[recordCounter].DropDownValue = "0";
                if (string.IsNullOrEmpty(headerRow))
                {
                    headerRow = "-- Select Ethnic --";
                }

                dropDownList[recordCounter].DropDownDescription = headerRow;

                for (int counter = 0; counter < tallyEthnicLIst.Length; counter++)
                {
                    CMM.TallyEthnic tallyEthnic = tallyEthnicLIst[counter];
                    recordCounter++;
                    dropDownList[recordCounter] = new CMM.DropDownData();
                    dropDownList[recordCounter].DropDownValue = tallyEthnic.TallyEthnicID.ToString();
                    dropDownList[recordCounter].DropDownDescription = tallyEthnic.EthnicName;
                }
            }

            return dropDownList;
        }




        #endregion
    }
}
