using System;
using System.Data;

namespace CMM
{
    public class CalloutCalendar
    {
        /*************************************************************************/
        private const int CriticalMassMediaAppID = 4;
        /*************************************************************************/

        /*************************************************************************/
        public CalloutCalendar() { }
        /*************************************************************************/


        //****************************************************************************************************************
        //                                             ACCESS AND PERMISSIONS
        //****************************************************************************************************************
        #region

        public static Personnel[] FullPersonnelList()
        {
            Personnel[] personnelList = Personnel.CompleteList();
            Personnel[] productPersonneList = Array.FindAll(personnelList, x => x.CalloutCalendarAccess == true || x.GlobalAccess == true);
            
            //first get a list of available stations for that product line
            Station[] productStationList = FullStationList();


            for (int counter = 0; counter < productPersonneList.Length; counter++)
            {
                Personnel personnel = productPersonneList[counter];

                //now filter out the stations that the user has access to from the list of available stations
                Station[] filteredStationList = StationPermissionList(personnel, productStationList);

                //    Station[] stationList = StationPermissionList(personnel);

            }



            return productPersonneList;
        }
        public static bool Access(Personnel personnel)
        {
            //let's check if the app is turned off
            #region
            CMM.CriticalMassMediaApp cmmApp = new CriticalMassMediaApp(CalloutCalendar.CriticalMassMediaAppID);
            if (cmmApp.TurnOffApplication)
            {
                return false;
            }
            #endregion

            //if they have global access the have access to everything
            if ((personnel.GlobalAccess))                
            {
                return true;
            }

            //if they have calendar all access
            if ((personnel.CalloutCalendarAllAccess))
            {
                return true;
            }
        
            //if they have access to the app, then they don't get access
            if (personnel.CalloutCalendarAccess)
            {
                return true;
            }

            return false;
        }       
        public static Station[] FullStationList()
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            Station[] list = new Station[0];

            int counter = 0;
            try
            {

                data.StoredProcedure = "CalloutCalendar_Processes";
                data.AddParam("@Type", "connect-calendar-full-station-list");
                dt = data.GetData(true, "ConnectCalendar.CalendarStationList");
                list = new Station[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    list[counter] = new Station();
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
        public static Station[] StationPermissionList(Personnel personnel, Station[] productStationList = null)
        {
            //first get a list of available stations for that product line
            if (productStationList == null)
            {
                productStationList = FullStationList();
            }

            //now filter out the stations that the user has access to from the list of available stations
            Station[] filteredStationList = ConnectPermissions.FilterListBasedOnPermission(productStationList, personnel, personnel.CalloutCalendarAllAccess);

            //return the list
            return filteredStationList;

        }
        #endregion

        public static Project[] FullProjectList()
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            Project[] list = new Project[0];

            int counter = 0;
            try
            {

                data.StoredProcedure = "CalloutCalendar_Processes";
                data.AddParam("@Type", "calendar-all-projects");
                dt = data.GetData(true, "ConnectCalendar.FullProjectList");
                list = new Project[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    list[counter] = new Project();
                    list[counter].LoadRecord(row);
                    list[counter].LoadSalesOrder();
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
    
        public static Project[] StationCalendarDates(Personnel personnel, int stationID)
        {
            Project[] fullProjectList = FullProjectList();
            fullProjectList = Array.FindAll(fullProjectList, x => x.salesOrder.StationID == stationID);
            return fullProjectList;
        }
        public static Project[] MarketCalendarDates(Personnel personnel, int marketID)
        {
            //get the ufull projecdt list
            Project[] fullProjectList = FullProjectList();

            //get their station list
            Station[] stationList = StationPermissionList(personnel);
            stationList = Array.FindAll(stationList, x => x.MarketID == marketID);
            //filter out the market

            //now loop through each project and 
            for (int projectCounter = 0; projectCounter < fullProjectList.Length; projectCounter++)
            {
                Project project = fullProjectList[projectCounter];
                project.ShowRecord = false;

                for (int stationCounter = 0; stationCounter < stationList.Length; stationCounter++)
                {
                    Station station = stationList[stationCounter];
                    if (project.salesOrder.StationID == station.StationID)
                    {
                        project.ShowRecord = true;
                    }
                }
            }
            
            fullProjectList = Array.FindAll(fullProjectList, x => x.ShowRecord == true);
            return fullProjectList;
        }
        public static Project[] FormatCalendarDates(Personnel personnel, int formatID)
        {
            //get the ufull projecdt list
            Project[] fullProjectList = FullProjectList();

            //get their station list
            Station[] stationList = StationPermissionList(personnel);
            stationList = Array.FindAll(stationList, x => x.FormatID == formatID);
            //filter out the market

            //now loop through each project and 
            for (int projectCounter = 0; projectCounter < fullProjectList.Length; projectCounter++)
            {
                Project project = fullProjectList[projectCounter];
                project.ShowRecord = false;

                for (int stationCounter = 0; stationCounter < stationList.Length; stationCounter++)
                {
                    Station station = stationList[stationCounter];
                    if (project.salesOrder.StationID == station.StationID)
                    {
                        project.ShowRecord = true;
                    }
                }
            }

            fullProjectList = Array.FindAll(fullProjectList, x => x.ShowRecord == true);
            return fullProjectList;
        }
        public static Project[] MasterFormatCalendarDates(Personnel personnel, int masterFormatID)
        {
            //get the ufull projecdt list
            Project[] fullProjectList = FullProjectList();

            //get their station list
            Station[] stationList = StationPermissionList(personnel);
            stationList = Array.FindAll(stationList, x => x.FormatID == masterFormatID);
            //filter out the market

            //now loop through each project and 
            for (int projectCounter = 0; projectCounter < fullProjectList.Length; projectCounter++)
            {
                Project project = fullProjectList[projectCounter];
                project.ShowRecord = false;

                for (int stationCounter = 0; stationCounter < stationList.Length; stationCounter++)
                {
                    Station station = stationList[stationCounter];
                    if (project.salesOrder.StationID == station.StationID)
                    {
                        project.ShowRecord = true;
                    }
                }
            }

            fullProjectList = Array.FindAll(fullProjectList, x => x.ShowRecord == true);
            return fullProjectList;
        }

        public static Station[] FormatScreenHistory(Personnel personnel, int formatID)
        {
            Station[] stationList = StationPermissionList(personnel);
            stationList = Array.FindAll(stationList, x => x.FormatID == formatID);
            return stationList;
        }
        public static Station[] MarketScreenHistory(Personnel personnel, int marketID)
        {
            Station[] stationList = StationPermissionList(personnel);
            stationList = Array.FindAll(stationList, x => x.MarketID == marketID);
            return stationList;

        }

        public static Station[] FormatMontageHistory(Personnel personnel, int formatID)
        {
            Station[] stationList = StationPermissionList(personnel);
            stationList = Array.FindAll(stationList, x => x.FormatID == formatID);          
            return stationList;
        }
        public static Station[] MarketMontageHistory(Personnel personnel, int marketID)
        {
            Station[] stationList = StationPermissionList(personnel);
            stationList = Array.FindAll(stationList, x => x.MarketID == marketID);
            return stationList;
        }
    }
}
