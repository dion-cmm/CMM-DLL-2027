using Amazon.S3.Model;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMM
{
    public class TroubleTicketSystemStation
    {
        /*************************************************************************/
        public const int MasterTableID = 635;
        public const int CriticalMassMediaAppID = 0;
        /*************************************************************************/

        /*************************************************************************/
        #region
        public int TroubleTicketSystemStationID = 0;
        public int TroubleTicketSystemID = 0;
        public int CMMStationID = 0;
        #endregion
        /*************************************************************************/

        /*************************************************************************/
        #region
        public TroubleTicketSystemStation() { }
       
        public void LoadRecord(DataRow row, string function)
        {
            string localFunction = "TroubleTicketSystemStation.LoadRecord(" + function + ")";

            try
            {
                this.TroubleTicketSystemStationID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "TroubleTicketSystemStationID", localFunction));
                this.TroubleTicketSystemID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "TroubleTicketSystemID", localFunction));
                this.CMMStationID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "CMMStationID", localFunction));
             }
            catch (Exception ex)
            {
                Log log = new Log(localFunction, Functions.WebsiteRootLocation());
                log.AddNote("Error", ex.Message);
                log.sendEmail = true;
                log.ErrorLog();

            }
        }

        #endregion
        /*************************************************************************/

        /*************************************************************************/
        public static TroubleTicketSystemStation[] List(int troubleTicketSystemID)
        {
            TroubleTicketSystemStation[] list = new TroubleTicketSystemStation[0];
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            string localFunction = "TroubleTicketSystemStation.List()";

            int counter = 0;
            try
            {
                data.StoredProcedure = "TroubleTicketSystemStation_Process";
                data.AddParam("@Type", "trouble-ticket-system-station-list");
                data.AddParam("@TroubleTicketSystemID", troubleTicketSystemID);
                dt = data.GetData(true, localFunction);
                list = new TroubleTicketSystemStation[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    list[counter] = new TroubleTicketSystemStation();
                    list[counter].LoadRecord(row, localFunction);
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
                data.Dispose();
            }


            return list;
        }
        public static void Add(int troubleTicketSystemID, int cmmStationID)
        {
            DatabaseConnect data = new DatabaseConnect();
            string localFunction = "TroubleTicketSystemStation.Add()";

            try
            {
                data.StoredProcedure = "TroubleTicketSystemStation_Process";
                data.AddParam("@Type", "trouble-ticket-system-station-add");
                data.AddParam("@TroubleTicketSystemID", troubleTicketSystemID);
                data.AddParam("@CMMStationID", cmmStationID);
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
        public static void Remove(int troubleTicketSystemStationID)
        {
            DatabaseConnect data = new DatabaseConnect();
            string localFunction = "TroubleTicketSystemStation.Remove()";

            try
            {
                data.StoredProcedure = "TroubleTicketSystemStation_Process";
                data.AddParam("@Type", "trouble-ticket-system-station-remove");
                data.AddParam("@TroubleTicketSystemStationID", troubleTicketSystemStationID);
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

    }
}
