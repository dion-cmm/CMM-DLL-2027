using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;

namespace CMM
{
    public class TallyReportSpecialOption
    {

        #region
        /*************************************************************************/
        public const int MasterTableID = 608;
        /*************************************************************************/

        public int TallyReportSpecialOptionID = 0;
        public int TallyReportGroupID = 0;
        public int MarketID = 0;
        public int NielsenStationID = 0;
        public int TallyDemoStandardID = 0;
        public int TallyDayPartStandardID = 0;
        public int ShowOrder = 0;
        public string DateAdded = "";

        //non-db
        public NielsenStation NielsenStation = null;
        public CMM.TallyDemoStandard TallyDemoStandard = null;
        public CMM.TallyDayPartStandard TallyDayPartStandard = null;

        /*************************************************************************/
        public bool ValidRecord = false;

        #endregion

        #region
        public TallyReportSpecialOption(int tallyReportSpecialOptionID)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            string localFunction = "TallyReportSpecialOption(int)";

            try
            {
                data.StoredProcedure = "TallyReportSpecialOption_Process";
                data.AddParam("@Type", "tally-report-special-option-information");
                data.AddParam("@TallyReportSpecialOptionID", tallyReportSpecialOptionID);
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
                log.AddNote("TallyReportSpecialOptionID", TallyReportSpecialOptionID);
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
        public TallyReportSpecialOption()
        {

        }
        #endregion

        #region
        public void LoadRecord(DataRow row, string function)
        {
            string localFunction = "TallyReportSpecialOption.LoadRecord(" + function + ")";

            try
            {
                this.TallyReportSpecialOptionID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "TallyReportSpecialOptionID", localFunction));
                this.TallyReportGroupID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "TallyReportGroupID", localFunction));
                this.TallyReportGroupID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "TallyReportGroupID", localFunction));
                this.MarketID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "MarketID", localFunction));
                this.NielsenStationID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "NielsenStationID", localFunction));
                this.TallyDemoStandardID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "TallyDemoStandardID", localFunction));
                this.TallyDayPartStandardID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "TallyDayPartStandardID", localFunction));
                this.ShowOrder = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "ShowOrder", localFunction));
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
            CMM.Data.UpdateField(TallyReportSpecialOption.MasterTableID, fieldName, this.TallyReportSpecialOptionID, fieldValue, trackChanges);
        }
        public static string Update(int tallyReportSpecialOptionID, string fieldName, object fieldValue, bool trackChanges = false)
        {
            TallyReportSpecialOption TallyReportSpecialOption = new TallyReportSpecialOption(tallyReportSpecialOptionID);
            TallyReportSpecialOption.Update(fieldName, fieldValue, trackChanges);
            return CMM.JSON.jsonWrite(true, "success");
        }
        //++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++             

        //++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++             
        public static void Remove(int tallyReportSpecialOptionID)
        {
            TallyReportSpecialOption tallyReportSpecialOption = new TallyReportSpecialOption(tallyReportSpecialOptionID);
            tallyReportSpecialOption.Remove();
            ReOrder(tallyReportSpecialOption.TallyReportGroupID);

        }
        public string Remove()
        {
            string localFunction = "TallyReportSpecialOption.Remove()";
            DatabaseConnect data = new DatabaseConnect();
            try
            {

                data.StoredProcedure = "TallyReportSpecialOption_Process";
                data.AddParam("@Type", "tally-report-special-option-remove");
                data.AddParam("@TallyReportSpecialOptionID", this.TallyReportSpecialOptionID);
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
            string localFunction = "TallyReportSpecialOption.Add()";

            DatabaseConnect data = new DatabaseConnect();
            try
            {

                data.StoredProcedure = "TallyReportSpecialOption_Process";
                data.AddParam("@Type", "tally-report-special-option-add");
                data.AddParam("@TallyReportGroupID", this.TallyReportGroupID);
                data.AddParam("@MarketID", this.MarketID);
                data.AddParam("@TallyDemoStandardID", this.TallyDemoStandardID);
                data.AddParam("@TallyDayPartStandardID", this.TallyDayPartStandardID);
                data.AddParam("@NielsenStationID", this.NielsenStationID);
                this.TallyReportSpecialOptionID = data.NewID(true);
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

            if (this.TallyReportSpecialOptionID > 0)
            {
                return CMM.JSON.jsonWrite(true, this.TallyReportSpecialOptionID.ToString());
            }
            else
            {
                return CMM.JSON.jsonWrite(false, "There was a problem adding the record");
            }
        }
        public static void AddOption()
        {
            int tallyReportGroupID = CMM.Functions.FormDataNumber("TallyReportGroupID");
            int marketID = CMM.Functions.FormDataNumber("MarketID");
            int specialOptionType = CMM.Functions.FormDataNumber("SpecialOptionType");
            int nielsenStationID = 0;
            int tallyDemoStandardID = 0;
            int tallyDayPartStandardID = 0;
            int optionValue = CMM.Functions.FormDataNumber("OptionValue");
            switch (specialOptionType)
            {
                case 1: //station
                    nielsenStationID = optionValue;
                    break;
                case 2: //daypart
                    tallyDayPartStandardID = optionValue;
                    break;
                case 3: //demo
                    tallyDemoStandardID = optionValue;
                    break;

            }

            CMM.TallyReportSpecialOption addOption = new TallyReportSpecialOption();
            addOption.MarketID = marketID;
            addOption.TallyDemoStandardID = tallyDemoStandardID;
            addOption.TallyDayPartStandardID = tallyDayPartStandardID;
            addOption.NielsenStationID = nielsenStationID;
            addOption.TallyReportGroupID = tallyReportGroupID;
            addOption.Add();

            ReOrder(tallyReportGroupID);

        }
        #endregion
        //++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++             

        //++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++             
        public static string ReOrder(int tallyReportGroupID)
        {
            string localFunction = "TallyReportSpecialOption.ReOrder()";
            DatabaseConnect data = new DatabaseConnect();
            try
            {

                data.StoredProcedure = "TallyReportSpecialOption_Process";
                data.AddParam("@Type", "tally-report-special-option-reorder");
                data.AddParam("@TallyReportGroupID", tallyReportGroupID);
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

        #region
        //++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++             
        public static TallyReportSpecialOption[] List(int tallyReportGroupID, int marketID)
        {
            string localFunction = "TallyReportSpecialOption.List()";
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            int rowCounter = 0;
            TallyReportSpecialOption[] list = null;

            try
            {

                data.StoredProcedure = "TallyReportSpecialOption_Process";
                data.AddParam("@Type", "tally-report-special-option-list");
                data.AddParam("@MarketID", marketID);
                data.AddParam("@TallyReportGroupID", tallyReportGroupID);
                dt = data.GetData(true, localFunction);
                list = new TallyReportSpecialOption[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    list[rowCounter] = new TallyReportSpecialOption();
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

        public static TallyReportSpecialOption[] ListByType(int tallyReportGroupID, int marketID, int specialOptionType, bool loadOptions)
        {
            TallyReportSpecialOption[] optionList = List(tallyReportGroupID, marketID);

            switch (specialOptionType)
            {
                case 1: //station
                    optionList = Array.FindAll(optionList, x => x.NielsenStationID >0);
                    break;
                case 2: //daypart
                    optionList = Array.FindAll(optionList, x => x.TallyDayPartStandardID > 0);
                    break;
                case 3: //demo
                    optionList = Array.FindAll(optionList, x => x.TallyDemoStandardID > 0);
                    break;
            }

            if (loadOptions)
            {
                switch (specialOptionType)
                {
                    case 1: //station
                        NielsenStation[] nielsenStationList = NielsenStation.List();
                        for (int counter=  0; counter < optionList.Length; counter++)
                        {
                            TallyReportSpecialOption record = optionList[counter];
                            NielsenStation nielsenStation = NielsenStation.Find(nielsenStationList, record.NielsenStationID);
                            record.NielsenStation = nielsenStation;
                        }
                        break;
                    case 2: //daypart
                        CMM.TallyDayPartStandard[] dayPartList = TallyDayPartStandard.List();
                        for (int counter = 0; counter < optionList.Length; counter++)
                        {
                            TallyReportSpecialOption record = optionList[counter];
                            TallyDayPartStandard dayPart = TallyDayPartStandard.Find(dayPartList, record.TallyDayPartStandardID);
                            record.TallyDayPartStandard = dayPart;
                        }
                        break;
                    case 3: //demo
                        CMM.TallyDemoStandard[] demoList = TallyDemoStandard.TallyDemoList();
                        for (int counter = 0; counter < optionList.Length; counter++)
                        {
                            TallyReportSpecialOption record = optionList[counter];
                            TallyDemoStandard demo = TallyDemoStandard.Find(demoList, record.TallyDemoStandardID);
                            record.TallyDemoStandard = demo;
                        }
                        break;
                }
            }

            return optionList;
        }
        //++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++             

        #endregion
    }
}
