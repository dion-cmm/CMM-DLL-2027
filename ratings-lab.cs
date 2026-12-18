using System;
using System.Data;
using System.IO;
using System.IO.Compression;

namespace CMM
{
    public class RatingsLab
    {
        /*************************************************************************/
        public const int CriticalMassMediaAppID = 215;
        /*************************************************************************/

        /*************************************************************************/
        /*  Fields */
        /*************************************************************************/
        #region
        public int RatingsLabID = 0;
        public int MarketID = 0;
        public int Month = 0;
        public int Year = 0;
        public int NielsenCalendarID = 0;
        public string ReportName = "";
        public bool CurrentReport = false;
        public int PersonnelFileDownloadID = 0;

        //for Filtering
        public bool ValidRecord = false;
        #endregion
        //******************************************************************************

        /*************************************************************************/
        /*  Loaders */
        /*************************************************************************/
        #region
        public RatingsLab() { }
        public RatingsLab(int RatingsLabID)
        {
            string localFunction = "RatingsLab()";
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;

            try
            {
                data.StoredProcedure = "RatingsLab_Process";
                data.AddParam("@Type", "demo-daypart-report-information");
                data.AddParam("@RatingsLabID", RatingsLabID);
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
        public static RatingsLab ReportByDownloadID(int personnelFileDownloadID)
        {
            string localFunction = "RatingsLab.ReportByDownloadID()";
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            CMM.RatingsLab report = new RatingsLab();

            try
            {

                data.StoredProcedure = "RatingsLab_Process";
                data.AddParam("@Type", "demo-daypart-report-by-filedownloadid");
                data.AddParam("@PersonnelFileDownloadID", personnelFileDownloadID);
                dt = data.GetData(true, localFunction);

                foreach (DataRow row in dt.Rows)
                {
                    report.LoadRecord(row);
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

            return report;
        }
        public void LoadRecord(DataRow row)
        {
            string localFunction = "RatingsLab.LoadRecord()";

            try
            {
                this.RatingsLabID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "RatingsLabID"));
                this.MarketID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "MarketID"));
                this.Month = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "Month"));
                this.Year = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "Year"));
                this.ReportName = DatabaseConnect.DataRowField(row, "ReportName");
                this.PersonnelFileDownloadID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "PersonnelFileDownloadID"));
                this.NielsenCalendarID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "NielsenCalendarID"));
                this.CurrentReport = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "CurrentReport"));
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
        //******************************************************************************


        /********************************************************************************************/
        /********************************************************************************************/
        public class Connect
        {
            public static bool Access(Personnel personnel, ConnectPermissions[] permissionStationList = null)
            {
                /*************************************************************************/
                //Get Access to the current Application
                /*************************************************************************/
                CMM.CriticalMassMediaApp cmmApp = new CriticalMassMediaApp(RatingsLab.CriticalMassMediaAppID);

                if (personnel.RatingsLabAccess)
                {

                    return true;
                }

                return false;
               
            }


        }
    }

}
