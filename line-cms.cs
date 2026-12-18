
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static CMM.MusicLabPreTesting;
using static CMM.TritonDigitalLog;

namespace CMM
{
    public class LinerCMS
    {
        /*************************************************************************/
        private const int CriticalMassMediaAppID = 246;
        /*************************************************************************/

        public int PersonnelID = 0;

        public string StartDate = "";
        public string EndDate = "";

        public bool MultiStationReport = false;

        public bool ProcessValid = false;
        public string ProcessMessage = "";
        public int PersonnelFileDownloadID = 0;

        public LinerCMS()
        { }


        public class Connect
        {
            //****************************************************************************************************************
            //                                             ACCESS AND PERMISSIONS
            //****************************************************************************************************************
            #region

            public static bool Access(Personnel personnel, ConnectPermissions[] permissionList = null)
            {
                //let's check if the app is turned off
                #region
                CMM.CriticalMassMediaApp cmmApp = new CriticalMassMediaApp(LinerCMS.CriticalMassMediaAppID);
                if (cmmApp.TurnOffApplication)
                {
                    return false;
                }
                #endregion

                //if they have global access the have access to everything
                if (personnel.GlobalAccess)
                {
                    return true;
                }

                //if they have access
                if ((personnel.LinerCMSAccess))
                {
                    return true;
                }


                return false;
            }

            public static CMM.Station[] FullStationList()
            {
                DatabaseConnect data = new DatabaseConnect();
                DataTable dt = null;
                CMM.Station[] list = new CMM.Station[0];
                string localFunction = "Worksheet3m.FullStationList";

                int counter = 0;
                try
                {

                    data.StoredProcedure = "Worksheet3m_Processes";
                    data.AddParam("@Type", "voice-track-report-full-station-list");
                    dt = data.GetData(true, localFunction);
                    list = new CMM.Station[dt.Rows.Count];

                    foreach (DataRow row in dt.Rows)
                    {
                        list[counter] = new CMM.Station();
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
            public static CMM.Station[] StationPermissionList(Personnel personnel, CMM.Station[] productStationList = null)
            {
                //first get a list of available stations for that product line
                if (productStationList == null)
                {
                    productStationList = FullStationList();
                }

                //now filter out the stations that the user has access to from the list of available stations
                CMM.Station[] filteredStationList = ConnectPermissions.FilterListBasedOnPermission(productStationList, personnel, false);

                //return the list
                return filteredStationList;

            }
            #endregion

        }

    }
}
