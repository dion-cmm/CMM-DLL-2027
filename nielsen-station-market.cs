using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static CMM.TallyBookData.Schema;
using static GrapeCity.Documents.Pdf.FileSpecification;

namespace CMM
{
    /****************************************************************************************************/
    public class NielsenStationMarket
    {
        /*************************************************************************/
        //public const int MasterTableID = 507;
        /*************************************************************************/

        /*************************************************************************/
        public int NielsenStationMarketID = 0;
        public int InternalNielsenStationID = 0;
        public int NielsenMarketID = 0;

        /*************************************************************************/

        /*************************************************************************/
        public NielsenStationMarket()
        {
        }

        public void LoadRecord(DataRow row, string function)
        {
            string localFunction = "NielsenStationMarket.LoadRecord(" + function + ")";
            try
            {
                this.NielsenStationMarketID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "NielsenStationMarketID", localFunction));
                this.InternalNielsenStationID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "InternalNielsenStationID", localFunction));
                this.NielsenMarketID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "NielsenMarketID", localFunction));

            }
            catch (Exception ex)
            {
                Log log = new Log(localFunction, Functions.WebsiteRootLocation());
                log.AddNote("Error", ex.Message);
                log.sendEmail = true;
                log.ErrorLog();

            }
        }
        /*************************************************************************/

        /*************************************************************************/
        public static void Add(int internalNielsenStationID, int nielsenMarketID)
        {
            DatabaseConnect data = new DatabaseConnect();

            if ((internalNielsenStationID == 0) || (nielsenMarketID == 0))
            {
                return;
            }

            bool foundRecord = Find(internalNielsenStationID, nielsenMarketID);
            if (foundRecord)
            {
                return;
            }

            try
            {

                data.StoredProcedure = "NielsenStationMarket_Process";
                data.AddParam("@Type", "nielsen-station-market-add");
                data.AddParam("@NielsenMarketID", nielsenMarketID);
                data.AddParam("@InternalNielsenStationID", internalNielsenStationID);
                data.Execute();
            }
            catch (Exception ex)
            {
                return;
            }
            finally
            {
                data.Dispose();
            }

            return;
        }

        public static bool Find(int internalNielsenStationID, int nielsenMarketID)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            string localFunction = "NielsenStationMarket.Find(int)";
            CMM.NielsenStationMarket nielsenStationMarket = new NielsenStationMarket();

            if ((internalNielsenStationID == 0) || (nielsenMarketID == 0))
                    {
                return true;
            }


            try
            {
                data.StoredProcedure = "NielsenStation_Process";
                data.AddParam("@Type", "nielsen-station-market-add");
                data.AddParam("@InternalNielsenStationID", internalNielsenStationID);
                data.AddParam("@NielsenMarketID", nielsenMarketID);
                dt = data.GetData(true, localFunction);
                foreach (DataRow row in dt.Rows)
                {
                    nielsenStationMarket.LoadRecord(row, localFunction);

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

            if (nielsenStationMarket.NielsenStationMarketID > 0)
            {
                return true;
            }
            else
            {
                return false;
            }                
        }


    }



    

}
