using System;
using System.Data;

namespace CMM
{
    public class SurveyMarket
    {

        #region
        public int MasterTableID = 248;
        

        public int SurveyMarketID = 0;
        public int MarketID = 0;
        public int ProjectID = 0;
        public int PriorityOrder = 0;

        //this is for Stats Count Logging
        public int TotalRecords = 0;
        public int TotalRecordsFiltered = 0;

        //dion_deletepublic int SalesOrderID = 0;

        public SurveyMarket() { }
        public SurveyMarket(int surveyMarketID)
        {
            string localFunction = "SurveyMarket()";
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;

            try
            {
               
                data.StoredProcedure = "SurveyMarket_Process";
                data.AddParam("@Type", "survey-market-information");
                data.AddParam("@SurveyMarketID", surveyMarketID);
                dt = data.GetData(true, localFunction);

                foreach (DataRow row in dt.Rows)
                {
                    this.LoadRecord(row);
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
        public void LoadRecord(DataRow row)
        {
            try
            {
                this.SurveyMarketID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "SurveyMarketID"));
                this.ProjectID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "ProjectID"));
                this.PriorityOrder = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "PriorityOrder"));
                this.MarketID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "MarketID"));
            }
            catch (Exception ex)
            {
                Log log = new Log("SurveyMarket.LoadRecord", Functions.WebsiteRootLocation());
                log.AddNote("Error", ex.Message);
                log.sendEmail = true;
                log.ErrorLog();
                
            }
        }
        public static SurveyMarket[] List(int projectID)
        {
            string localFunction = "SurveyMarket.List()";
            int numRows = 0;
            int counter = 0;
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            SurveyMarket[] theList = new SurveyMarket[0];

            try
            {
               
                data.StoredProcedure = "SurveyMarket_Process";
                data.AddParam("@Type", "survey-market-list-by-projectid");
                data.AddParam("@ProjectID", projectID);
                dt = data.GetData(true, localFunction);
                numRows = dt.Rows.Count;
                theList = new SurveyMarket[numRows];
                foreach (DataRow row in dt.Rows)
                {
                    theList[counter] = new SurveyMarket();
                    theList[counter].LoadRecord(row);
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

            return theList;

        }
        public static DropDownData[] DropDownList(SurveyMarket[] marketList, string headerTag = "--- None ---")
        {
            CMM.DropDownData[] dropDownList = new CMM.DropDownData[marketList.Length + 1];
            int recordCounter = 0;

            dropDownList[recordCounter] = new DropDownData();
            dropDownList[recordCounter].DropDownValue = "0";
            dropDownList[recordCounter].DropDownDescription = headerTag;
            recordCounter++;

            for (int counter = 0; counter < marketList.Length; counter++)
            {
                dropDownList[recordCounter] = new DropDownData();
                dropDownList[recordCounter].DropDownValue = marketList[counter].SurveyMarketID.ToString();
                CMM.Market market = new CMM.Market(marketList[counter].MarketID);

                dropDownList[recordCounter].DropDownDescription = market.MarketName;
                recordCounter++;
            }

            return dropDownList;

        }
        public void Update(string fieldName, object fieldValue, bool trackChanges = false)
        {
            CMM.Data.UpdateField(this.MasterTableID, fieldName, this.SurveyMarketID, fieldValue, trackChanges);
        }
        public static string Update(int surveyMarketID, string fieldName, object fieldValue, bool trackChanges = false)
        {
            SurveyMarket surveyMarket = new SurveyMarket(surveyMarketID);
            surveyMarket.Update(fieldName, fieldValue, trackChanges);
            return CMM.JSON.jsonWrite(true, "success");
        }

        public string Add()
        {
            string localFunction = "SurveyMarket.Add()";

            if (this.MarketID == 0)
            {
                return CMM.JSON.jsonWrite(false, "Please select a market");
            }
          

            DatabaseConnect data = new DatabaseConnect();

            try
            {
               
                data.StoredProcedure = "SurveyMarket_Process";
                data.AddParam("@Type", "survey-market-add");
                data.AddParam("@ProjectID", this.ProjectID);
                data.AddParam("@MarketID", this.MarketID);
                this.SurveyMarketID = data.NewID(true);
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

            if (this.SurveyMarketID > 0)
            {
                this.Update("MarketID", this.MarketID);
                ReOrder(this.ProjectID);

            }
            else
            {
                return CMM.JSON.jsonWrite(false, "Couldn't add the market");

            }

            return CMM.JSON.jsonWrite(true, "success");


        }        
         public string Remove()
        {

            DatabaseConnect data = new DatabaseConnect();

            try
            {

                data.StoredProcedure = "SurveyMarket_Process";
                data.AddParam("@Type", "survey-market-remove");
                data.AddParam("@SurveyMarketID", this.SurveyMarketID);
                data.Execute();
            }
            catch (Exception ex)
            {


            }
            finally
            {
                data.Dispose();
            }


            ReOrder(this.ProjectID);

            return CMM.JSON.jsonWrite(true, "success");
        }

        public static void ReOrder(int projectID, string surveyMarketIDList)
        {
            string[] surveyMarketIDArray = Functions.Split(surveyMarketIDList);

            int primaryOrder = 0;
            for (int counter = 0; counter < surveyMarketIDArray.Length; counter++)
            { 
                int surveyMarketID = Functions.cmm_cint(surveyMarketIDArray[counter]);
                if (surveyMarketID > 0)
                {
                    primaryOrder++;
                    SurveyMarket.Update(surveyMarketID, "PriorityOrder", primaryOrder);
                }
            }

            ReOrder(projectID);
        }
        public static void ReOrder(int projectID)
        {
            DatabaseConnect data = new DatabaseConnect();

            try
            {
                data.StoredProcedure = "SurveyMarket_Process";
                data.AddParam("@Type", "survey-market-reorder");
                data.AddParam("@ProjectID", projectID);
                data.Execute();
            }
            catch (Exception ex)
            {


            }
            finally
            {
                data.Dispose();
            }
        }



        //---------------------------------------------------------------------------
        //  DION_DELETE
        //---------------------------------------------------------------------------
        public static void DION_DELETE_Copy(int fromSalesOrderID, int toSalesOrderID)
        {
            string localFunction = "SurveyMarkt.Copy()";
            DatabaseConnect data = new DatabaseConnect();

            if ((fromSalesOrderID == 0) || (toSalesOrderID == 0))
            {
                return;
            }
            try
            {

                data.StoredProcedure = "SurveyMarket_Process";
                data.AddParam("@Type", "survey-market-copy-to-project-reset");
                data.AddParam("@ToSalesOrderID", toSalesOrderID);
                data.Execute(true);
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
        public static SurveyMarket DION_DELETE_FindMarketInList(SurveyMarket[] marketList, int marketID)
        {
            SurveyMarket surveyMarket = new SurveyMarket();

            for (int counter = 0; counter < marketList.Length; counter++)
            {
                SurveyMarket tempSurveyMarket = marketList[counter];
                if (tempSurveyMarket.MarketID == marketID)
                {
                    return tempSurveyMarket;
                }
            }

            return surveyMarket;

        }

        public bool DION_DELETE_MarketSelectedForQuestion(int surveyQuestionID, CMM.SurveyQuestionMarket[] surveyQuestionMarketList = null)
        {

            if (surveyQuestionMarketList == null)
            {
                surveyQuestionMarketList = CMM.SurveyQuestionMarket.List(surveyQuestionID);

            }

            for (int counter = 0; counter < surveyQuestionMarketList.Length; counter++)
            {
                SurveyQuestionMarket questionMarket = surveyQuestionMarketList[counter];
                if (questionMarket.SurveyMarketID == this.SurveyMarketID)
                {
                    return true;
                }

            }

            return false;

        }

        public static void DION_DELETE_UpdateRecordCount(SurveyMarket[] surveyMarketList, int marketID, bool filteredRecord)
        {

            for (int counter = 0; counter < surveyMarketList.Length; counter++)
            {
                SurveyMarket surveyMarket = surveyMarketList[counter];
                if (surveyMarket.MarketID == marketID)
                {
                    if (filteredRecord)
                    {
                        surveyMarket.TotalRecordsFiltered++;
                    }
                    else
                    {
                        surveyMarket.TotalRecords++;
                    }
                }
            }
        }

        //---------------------------------------------------------------------------
        public static int FirstMarket(int salesOrderID)
        {
            SurveyMarket[] surveyMarketList = List(salesOrderID);

            if (surveyMarketList.Length > 0)
            {
                return surveyMarketList[0].SurveyMarketID;
            }

            //otherwise, there is none
            return 0;
        }
        public static int FirstMarket(SurveyMarket[] surveyMarketList)
        {          
            if (surveyMarketList.Length > 0)
            {
                return surveyMarketList[0].SurveyMarketID;
            }

            //otherwise, there is none
            return 0;
        }

        //---------------------------------------------------------------------------
        public static int SurveyMarketIDFromMarketID(int salesOrderID, int marketID)
        {
            SurveyMarket[] surveyMarketList = SurveyMarket.List(salesOrderID);
            return SurveyMarketIDFromMarketID(surveyMarketList, marketID);
        }        
        public static int SurveyMarketIDFromMarketID(SurveyMarket[] surveyMarketList, int marketID)
        {
            for (int counter = 0; counter < surveyMarketList.Length; counter++)
            {
                SurveyMarket surveyMarket = surveyMarketList[counter];
                if (surveyMarket.MarketID == marketID)
                {
                    return surveyMarket.SurveyMarketID;
                }
            }
            return 0;
        }
        #endregion
    }
}
