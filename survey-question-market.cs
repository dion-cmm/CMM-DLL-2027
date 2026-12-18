using System;
using System.Data;


namespace CMM
{
    public class SurveyQuestionMarket
    {
        public const int MasterTableID = 250;


        public int SurveyQuestionMarketID = 0;
        public int SurveyQuestionID = 0;
        public int SurveyMarketID = 0;

        public SurveyQuestionMarket() { }

        public void LoadRecord(DataRow row)
        {
            try
            {
                this.SurveyQuestionMarketID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "SurveyQuestionMarketID"));
                this.SurveyQuestionID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "SurveyQuestionID"));
                this.SurveyMarketID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "SurveyMarketID"));
            }
            catch (Exception ex)
            {
                Log log = new Log("SurveyQuestionMarket.LoadRecord", Functions.WebsiteRootLocation());
                log.AddNote("Error", ex.Message);
                log.sendEmail = true;
                log.ErrorLog();
                
            }
        }
        public static SurveyQuestionMarket[] List(int surveyQuestionID)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            SurveyQuestionMarket[] list = null;
            int counter = 0;
            try
            {
                data.StoredProcedure = "SurveyQuestionMarket_Process";
                data.AddParam("@Type", "survey-question-market-list");
                data.AddParam("@SurveyQuestionID", surveyQuestionID);
                dt = data.GetData(true, "SurveyQuestionMarket.List");
                list = new SurveyQuestionMarket[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    list[counter] = new SurveyQuestionMarket();
                    list[counter].LoadRecord(row);
                    counter++;
                }
            }
            catch
            {

            }
            finally
            {
                data.Dispose();
            }

            return list;

        }
        public static SurveyQuestionMarket[] ListBySurveyMarketID(int surveyMarketID)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            SurveyQuestionMarket[] list = null;
            int counter = 0;
            try
            {
                data.StoredProcedure = "SurveyQuestionMarket_Process";
                data.AddParam("@Type", "survey-question-market-list-by-survey-market-id");
                data.AddParam("@SurveyMarketID", surveyMarketID);
                dt = data.GetData(true, "SurveyQuestionRoom.ListBySurveyRoomID");
                list = new SurveyQuestionMarket[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    list[counter] = new SurveyQuestionMarket();
                    list[counter].LoadRecord(row);
                    counter++;
                }
            }
            catch
            {

            }
            finally
            {
                data.Dispose();
            }

            return list;

        }
        public static DropDownData[] DropDownList(int surveyQuestionID, SurveyQuestionMarket[] list = null)
        {
            DropDownData[] dropDownList = null;
            int recordCounter = 0;

            if (list == null)
            {
                list = List(surveyQuestionID);
            }

            dropDownList = new DropDownData[list.Length];

            for (int counter = 0; counter < list.Length; counter++)
            {
                SurveyQuestionMarket surveyQuestionMarket = list[counter];
                dropDownList[recordCounter] = new DropDownData();
                dropDownList[recordCounter].DropDownValue = surveyQuestionMarket.SurveyMarketID.ToString();
                CMM.SurveyMarket surveyMarket = new CMM.SurveyMarket(surveyQuestionMarket.SurveyMarketID);
                CMM.Market market = new CMM.Market(surveyMarket.MarketID);
                dropDownList[recordCounter].DropDownDescription = market.MarketName;
                recordCounter++;
            }

            return dropDownList;

        }
        public void Add()
        {
            DatabaseConnect data = new DatabaseConnect();
            try
            {

                data.StoredProcedure = "SurveyQuestionMarket_Process";
                data.AddParam("@Type", "survey-question-market-add");
                data.AddParam("@SurveyQuestionID", this.SurveyQuestionID);
                data.AddParam("@SurveyMarketID", this.SurveyMarketID);
                data.AddParam("@UserName", Functions.CurrentUser());
                this.SurveyQuestionID = data.NewID(true);
            }
            catch (Exception ex)
            {

                Log log = new Log("SurveyQuestionMarket.Add", Functions.WebsiteRootLocation());
                log.AddNote("Error", ex.Message);
                log.sendEmail = true;
                log.ErrorLog();
                
            }
            finally
            {
                data.Dispose();
            }
        }
        public string Update(string fieldName, object fieldValue, bool trackChanges = false, bool validate = false)
        {
            string returnResponse = "";
            CMM.Data.UpdateField(SurveyQuestionMarket.MasterTableID, fieldName, this.SurveyQuestionMarketID, fieldValue);
            return returnResponse;

        }
        public void Remove()
        {
            this.Update("DateRemoved", "getdate()");
            this.Update("RemovedBy", Functions.CurrentUser());
        }



    }
}
