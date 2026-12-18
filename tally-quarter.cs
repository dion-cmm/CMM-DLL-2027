using System;
using System.Data;

namespace CMM
{
    public class TallyQuarter
    {

        #region
        /*************************************************************************/
        public const int MasterTableID = 491;
        /*************************************************************************/

        public int TallyQuarterID = 0;
         public string TallyQuarterName = "";
        public int Year = 0;
        public int MonthOne = 0;
        public int MonthTwo = 0;
        public int MonthThree = 0;
        public bool QuarterComplete = false;
         public string DateAdded = "";

        /*************************************************************************/
        public bool ValidRecord = false;

        #endregion

        #region
        public TallyQuarter(int tallyQuarterID)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            string localFunction = "TallyQuarter(int)";

            try
            {
                data.StoredProcedure = "TallyQuarter_Process";
                data.AddParam("@Type", "tally-quarter-information");
                data.AddParam("@TallyQuarterID", tallyQuarterID);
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
                log.AddNote("TallyQuarterID", tallyQuarterID);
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
        public TallyQuarter()
        {

        }
        #endregion

        #region
        public void LoadRecord(DataRow row, string function)
        {
            string localFunction = "TallyQuarter.LoadRecord(" + function + ")";

            try
            {
                this.TallyQuarterID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "TallyQuarterID", localFunction));
                this.TallyQuarterName = DatabaseConnect.DataRowField(row, "TallyQuarterName", localFunction);
                this.Year = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "Year", localFunction));
                this.MonthOne = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "MonthOne", localFunction));
                this.MonthTwo = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "MonthTwo", localFunction));
                this.MonthThree = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "MonthThree", localFunction));
                this.DateAdded = DatabaseConnect.DataRowField(row, "DateAdded", localFunction);
                this.QuarterComplete = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "QuarterComplete", localFunction));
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
            CMM.Data.UpdateField(TallyQuarter.MasterTableID, fieldName, this.TallyQuarterID, fieldValue, trackChanges);
        }
        public static string Update(int tallyQuarterID, string fieldName, object fieldValue, bool trackChanges = false)
        {
            TallyQuarter tallyQuarter = new TallyQuarter(tallyQuarterID);
            tallyQuarter.Update(fieldName, fieldValue, trackChanges);
            return CMM.JSON.jsonWrite(true, "success");
        }
        //++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++             

        //++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++             
        public static string Remove(int tallyQuarterID)
        {
            TallyQuarter tallyQuarter = new TallyQuarter(tallyQuarterID);
            return tallyQuarter.Remove();
        }
         public string Remove()
        {
            return CMM.JSON.jsonWrite(true, "success");
        }
        //++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++             
        public string Add()
        {
            string localFunction = "TallyQuarter.Add()";          

            DatabaseConnect data = new DatabaseConnect();
            try
            {

                data.StoredProcedure = "TallyQuarter_Process";
                data.AddParam("@Type", "tally-quarter-add");
                data.AddParam("@Year", this.Year);
                data.AddParam("@MonthOne", this.MonthOne);
                data.AddParam("@MonthTwo", this.MonthTwo);
                data.AddParam("@MonthThree", this.MonthThree);
                this.TallyQuarterID = data.NewID(true);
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

            if (this.TallyQuarterID > 0)
            {
                return CMM.JSON.jsonWrite(true, this.TallyQuarterID.ToString());
            }
            else
            {
                return CMM.JSON.jsonWrite(false, "There was a problem adding the record");
            }


        }

        #endregion

        #region
        public static TallyQuarter[] List()
        {
            string localFunction = "TallyQuarter.List()";
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            int rowCounter = 0;
            TallyQuarter[] list = null;

            try
            {

                data.StoredProcedure = "TallyQuarter_Process";
                data.AddParam("@Type", "tally-quarter-list");
                dt = data.GetData(true, localFunction);
                list = new TallyQuarter[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    list[rowCounter] = new TallyQuarter();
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
        public static TallyQuarter[] FullQuarterList()
        {
            TallyQuarter[] list = List();

            list = Array.FindAll(list, x => x.QuarterComplete == true);


            return list;
        }
        public static TallyQuarter Find(int month, int year)
        {
            CMM.TallyQuarter[] tallyQuarterList = CMM.TallyQuarter.List();
            TallyQuarter findTallyQuarter = TallyQuarter.Find(tallyQuarterList, month, year);
            return findTallyQuarter;
        }

        public static TallyQuarter Find(TallyQuarter[] tallyQuarterList, int month, int year)
        {
            TallyQuarter findTallyQuarter = new TallyQuarter();

            for (int counter = 0; counter < tallyQuarterList.Length; counter++)
            {
                TallyQuarter tallyQuarter = tallyQuarterList[counter];
                if ((tallyQuarter.MonthOne == month) && (tallyQuarter.Year == year))
                {
                    return tallyQuarter;
                }
                if ((tallyQuarter.MonthTwo == month) && (tallyQuarter.Year == year))
                {
                    return tallyQuarter;
                }
                if ((tallyQuarter.MonthThree == month) && (tallyQuarter.Year == year))
                {
                    if (!tallyQuarter.QuarterComplete)
                    {
                        //if last month of the quarter
                        tallyQuarter.QuarterComplete = true;
                        tallyQuarter.Update("QuarterComplete", true);
                    }
                    return tallyQuarter;
                }
            }

            //if we get here we didn't find the station, so let's add it
            bool quarterValid = false;

            switch (month)
            {
                case 1: //Q1
                    findTallyQuarter.MonthOne = 1;
                    findTallyQuarter.MonthTwo = 2;
                    findTallyQuarter.MonthThree = 3;
                    findTallyQuarter.TallyQuarterName = year + ".Q1";
                    quarterValid = true;
                    break;
                case 4: //Q2
                    findTallyQuarter.MonthOne = 4;
                    findTallyQuarter.MonthTwo = 5;
                    findTallyQuarter.MonthThree = 6;
                    findTallyQuarter.TallyQuarterName = year + ".Q2";
                    quarterValid = true;
                    break;
                case 7: //Q3
                    findTallyQuarter.MonthOne = 7;
                    findTallyQuarter.MonthTwo = 8;
                    findTallyQuarter.MonthThree = 9;
                    findTallyQuarter.TallyQuarterName = year + ".Q3";
                    quarterValid = true;
                    break;
                case 10: //Q4
                    findTallyQuarter.MonthOne = 10;
                    findTallyQuarter.MonthTwo = 11;
                    findTallyQuarter.MonthThree = 12;
                    findTallyQuarter.TallyQuarterName = year + ".Q4";
                    quarterValid = true;
                    break;

            }

            if (quarterValid)
            {
                findTallyQuarter.Year = year;
                findTallyQuarter.Add();
                findTallyQuarter.Update("TallyQuarterName", findTallyQuarter.TallyQuarterName);
            }

            return findTallyQuarter;

        }

        public string GetBookName(bool quarterToDate)
        {
            string bookName = "";
            bookName = this.TallyQuarterName;
            
            
            if (quarterToDate)
            {
                bookName += ".QTD";
            }

            return bookName;
        }
        public static TallyQuarter[] GetMostRecent(TallyQuarter[] tallyQuarterList, int numMostRecent)
        {
            int checkCounter = 0;
            for (int counter = 0; counter < tallyQuarterList.Length; counter++)
            {
                TallyQuarter tallyQuarter = tallyQuarterList[counter];
                tallyQuarter.ValidRecord = false;

                if (checkCounter < numMostRecent)
                {
                    tallyQuarter.ValidRecord = true;
                    checkCounter++;
                }

            }

            tallyQuarterList = Array.FindAll(tallyQuarterList, x => x.ValidRecord == true);
            return tallyQuarterList;
        }
        public static TallyQuarter[] GetSpecificQuarter(TallyQuarter[] tallyQuarterList, int tallyQuarterID)
        {
            int checkCounter = 0;
            for (int counter = 0; counter < tallyQuarterList.Length; counter++)
            {
                TallyQuarter tallyQuarter = tallyQuarterList[counter];
                tallyQuarter.ValidRecord = false;

                if (tallyQuarter.TallyQuarterID == tallyQuarterID)
                {
                    tallyQuarter.ValidRecord = true;
                    checkCounter++;
                }

            }

            tallyQuarterList = Array.FindAll(tallyQuarterList, x => x.ValidRecord == true);
            return tallyQuarterList;
        }

        public static TallyQuarter[] YearOverYear(TallyQuarter[] tallyQuarterList)
        {
            int checkCounter = 0;
            TallyQuarter initialTallyQuarter = tallyQuarterList[0];
            initialTallyQuarter.ValidRecord = true;

            for (int counter = 1; counter < tallyQuarterList.Length; counter++)
            {
                TallyQuarter tallyQuarter = tallyQuarterList[counter];
                tallyQuarter.ValidRecord = false;

                if ((tallyQuarter.Year == (initialTallyQuarter.Year-1)) && (tallyQuarter.MonthOne == initialTallyQuarter.MonthOne))
                {
                    tallyQuarter.ValidRecord = true;
                    checkCounter++;
                }

            }

            tallyQuarterList = Array.FindAll(tallyQuarterList, x => x.ValidRecord == true);
            return tallyQuarterList;
        }
        #endregion
    }
}
