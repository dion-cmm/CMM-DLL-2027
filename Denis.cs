using System;
using System.Data;

namespace CMM
{
    public class Denis
    {

       
      

        public static string PullTAAScoreData(int marketID, string startDate, string endDate)
        {
            DatabaseConnect data = new DatabaseConnect();
            startDate = Functions.cmm_mondaysDate(startDate);
            endDate = Functions.cmm_mondaysDate(endDate);

            try
            {
             
                data.StoredProcedure = "Denis_TAAScore_Process";
                data.AddParam("@Type", "denis-taascore-create-table");
                data.AddParam("@MarketID", marketID);
                data.AddParam("@StartDate", startDate);
                data.AddParam("@EndDAte", endDate);
                data.Execute();

            }
            catch
            {

            }
            finally
            {
                data.Dispose();
            }

            return "Finished";
        }
    }
}
