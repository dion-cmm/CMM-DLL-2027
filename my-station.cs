using System;
using System.Data;

namespace CMM
{
    public class MyStation
    {

        /*************************************************************************/
        public const int CriticalMassMediaAppID = 174;
        /*************************************************************************/

        /*************************************************************************/
        /*                          ACCESS                                       */
        /*************************************************************************/
        public static bool Access(Personnel personnel, ConnectPermissions[] permissionStationList = null)
        {
            //let's check if the app is turned off
            #region
            CMM.CriticalMassMediaApp cmmApp = new CriticalMassMediaApp(MyStation.CriticalMassMediaAppID);
            if (cmmApp.TurnOffApplication)
            {
                return false;
            }
            #endregion

            #region

            if (personnel.GlobalAccess)
            {
                return true;
            }

            if (personnel.MyStationAccess)
            {
                return true;
            }

            if (personnel.MyStationAllAccess)
            {
                return true;
            }
            #endregion
            return false;

        }
        public static CMM.Station[] FullStationList()
        {
            string localFunction = "MyStation.FullStationList";
            CMM.Station[] list = new CMM.Station[0];
            DatabaseConnect data = new DatabaseConnect();
            System.Data.DataTable dt = null;
            int counter = 0;

            try
            {
                data.StoredProcedure = "MyStation_Processes";
                data.AddParam("@Type", "mystation-full-station-list");
                dt = data.GetData(true, localFunction);
                list = new CMM.Station[dt.Rows.Count];
                foreach (DataRow row in dt.Rows)
                {
                    list[counter] = new CMM.Station();
                    list[counter].LoadRecord(row);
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

            return list;
        }
        public static CMM.Station[] StationPermissionList(Personnel personnel, bool showAllStations)
        {
            //first get a list of available stations for that product line
            CMM.Station[] fullStationList = FullStationList();

            if (!showAllStations)
            {
                //now filter out the stations that the user has access to from the list of available stations
                fullStationList = ConnectPermissions.FilterListBasedOnPermission(fullStationList, personnel, personnel.MyStationAllAccess);
            }


            //return the list
            return fullStationList;
        }
        public static CMM.Format[] FormatPermissionList(Personnel personnel, bool showAllStations)
        {
            CMM.Station[] stationList = StationPermissionList(personnel, showAllStations);
            CMM.Format[] formatList = CMM.Format.ListFromStationList(stationList);


            return formatList;

        }
        /*************************************************************************/

        public static CMM.Market[] MarketPermissionList(Personnel personnel, bool showAllStations)
        {
            CMM.Station[] stationList = StationPermissionList(personnel, showAllStations);
            CMM.Market[] marketList = CMM.Market.ListFromStationList(stationList);


            return marketList;

        }
        /*************************************************************************/

    }
}
