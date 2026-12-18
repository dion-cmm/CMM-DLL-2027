using CMM.TallyService;
using System;
using System.Data;
namespace CMM
{

    public class ConnectPermissions
    {
        /**************************************************************************************************************************/
        /*    VARIABLES  */
        /**************************************************************************************************************************/
        #region
        public int ConnectPermissionID = 0;
        public string DateAdded = "";
        public string AddedBy = "";
        public int PersonnelID = 0;
        public int StationID = 0;
        public int MarketID = 0;
        public int FormatID = 0;
        public int ProjectID = 0;
       //dion_delete 6.10.26 public int IHeartProgrammingTypeID = 0; //6.18.23
        public int ConsolidatedReportID = 0;
        public int CriticalMassMediaAppID = 0;
        public bool SpecialPermissions = false;//11.21.24
        public bool InValidEntry = false;//11.21.24

        //
        public bool ValidRecord = false;
        #endregion

        /**************************************************************************************************************************/
        /*    CONSTURCTOR  */
        /**************************************************************************************************************************/
        #region
        public ConnectPermissions() { }
        #endregion

        /**************************************************************************************************************************/
        /*   MAING GET PERMISSIONS/CONVERT FROM JOBS to PERMISSION  */
        /**************************************************************************************************************************/
        #region
        public static ConnectPermissions[] GetPermissionList(int personnelID)
        {

            //10.22.25
            //Converted to PersonnelJobs - to make the transfer easiesr, I'm keeping the ConnectPermissions structure 
            //and just converting the Job Permissions to it

            //load the job titles
            CMM.Personnel.PersonnelJobs[] jobList = Personnel.PersonnelJobs.JobListByPersonnel(personnelID);

            //convert jobs list permissions list
            ConnectPermissions[] connectPermissionsList = ConvertFromJobList(jobList);

            //retun the list
            return connectPermissionsList;
        }
        private static ConnectPermissions[] ConvertFromJobList(Personnel.PersonnelJobs[] jobList)
        {

            CMM.ConnectPermissions[] connectPermissionsList = new ConnectPermissions[jobList.Length];

            for (int counter = 0; counter < jobList.Length; counter++)
            {
                CMM.Personnel.PersonnelJobs personnelJob = jobList[counter];

                connectPermissionsList[counter] = new ConnectPermissions();
                connectPermissionsList[counter].PersonnelID = personnelJob.PersonnelID;
                connectPermissionsList[counter].StationID = personnelJob.StationID;
                connectPermissionsList[counter].FormatID = personnelJob.FormatID;
                connectPermissionsList[counter].MarketID = personnelJob.MarketID;
                connectPermissionsList[counter].ProjectID = personnelJob.ProjectID;
                connectPermissionsList[counter].CriticalMassMediaAppID = personnelJob.CriticalMassMediaAppID;
                connectPermissionsList[counter].ConsolidatedReportID = personnelJob.ConsolidatedReportID;
            }

            return connectPermissionsList;
        }
        #endregion



        /**************************************************************************************************************************/
        /*  FILTER PROCESS  */
        /**************************************************************************************************************************/
        #region
        /**************************************************************************************************************************/
        /*  STATION OPTIONS  */
        /**************************************************************************************************************************/
        public static Station[] FilterListBasedOnPermission(Station[] stationList, Personnel personnel, bool productAllAcess, ConnectPermissions[] permissionList = null, bool keepStationIDZero = false)
        {

            //loop through all stations and turn off ShowRecord
            for (int stationCounter = 0; stationCounter < stationList.Length; stationCounter++)
            {
                Station station = stationList[stationCounter];
                station.ValidRecord = false;
                station.AccessByFormat = false;
                station.AccessByMarket = false;
                station.AccessByStation = false;

            }

            //if they have access to everything for this product
            //turn on all stations
            if ((productAllAcess) || (personnel.AllAccess))
            {
                for (int stationCounter = 0; stationCounter < stationList.Length; stationCounter++)
                {
                    Station station = stationList[stationCounter];
                    station.ValidRecord = true;
                }
                return stationList;
            }


            //if they aren't all access, let's load their permissions
            if (permissionList == null)
            {
                permissionList = ConnectPermissions.GetPermissionList(personnel.PersonnelID);
            }

            //get the competitor list
            CMM.StationCompetitor[] stationCompetitorList = CMM.StationCompetitor.CompleteList();

            //now loop through the permission list
            for (int permissionCounter = 0; permissionCounter < permissionList.Length; permissionCounter++)
            {
                ConnectPermissions permission = permissionList[permissionCounter];

                //now loop through all the stations, and if market, station, or format match, turn on ShowStation
                for (int stationCounter = 0; stationCounter < stationList.Length; stationCounter++)
                {
                    Station station = stationList[stationCounter];

                    //check station
                    if (permission.StationID > 0)
                    {
                        if (station.StationID == permission.StationID)
                        {
                            station.ValidRecord = true;
                            station.AccessByStation = true;
                        }
                        else
                        {
                            //let's look into competitors
                            CMM.StationCompetitor[] filteredCompeitotrList = stationCompetitorList = Array.FindAll(stationCompetitorList, x => x.StationID == permission.StationID);
                            for (int competitorCounter = 0; competitorCounter < filteredCompeitotrList.Length; competitorCounter++)
                            {
                                CMM.StationCompetitor tempCompettitor = filteredCompeitotrList[competitorCounter];
                                if (station.StationID == tempCompettitor.CompetitorStationID)
                                {
                                    station.ValidRecord = true;
                                    station.AccessByStation = true;
                                }
                            }



                        }
                    }

                    if (permission.ProjectID > 0)
                    {
                        CMM.Project project = new Project(permission.ProjectID);
                        CMM.SalesOrder salesOrder = new SalesOrder(project.SalesOrderID);

                        if (station.StationID == CMM.Globals.MARKET_STUDY_STATION)
                        {
                            if (salesOrder.StationID == station.StationID)
                            {
                                station.ValidRecord = true;

                            }

                        }
                    }

                    //check format
                    if (permission.FormatID > 0)
                    {
                        if (station.FormatID == permission.FormatID)
                        {
                            station.ValidRecord = true;
                            station.AccessByFormat = true;
                        }
                    }

                    //check market
                    if (permission.MarketID > 0)
                    {
                        if (station.MarketID == permission.MarketID)
                        {
                            station.ValidRecord = true;
                            station.AccessByMarket = true;
                        }

                    }

                }
            }

            //now that we have tagged all the valid stations, filgter them
            stationList = Array.FindAll(stationList, x => x.ValidRecord == true);

            //return the lsit

            return stationList;
        }
        public static Station[] FilterListBasedOnPermissionV2_WithApp(Station[] stationList, Personnel personnel, bool productAllAcess, CMM.CriticalMassMediaApp cmmApp, ConnectPermissions[] permissionList = null, bool keepStationIDZero = false)
        {

            //loop through all stations and turn off ShowRecord
            for (int stationCounter = 0; stationCounter < stationList.Length; stationCounter++)
            {
                Station station = stationList[stationCounter];
                station.ValidRecord = false;
                station.AccessByFormat = false;
                station.AccessByMarket = false;
                station.AccessByStation = false;

            }

            //if they have access to everything for this product
            //turn on all stations
            if ((productAllAcess) || (personnel.AllAccess))
            {
                for (int stationCounter = 0; stationCounter < stationList.Length; stationCounter++)
                {
                    Station station = stationList[stationCounter];
                    station.ValidRecord = true;
                }
                return stationList;
            }


            //if they aren't all access, let's load their permissions
            if (permissionList == null)
            {
                permissionList = ConnectPermissions.GetPermissionList(personnel.PersonnelID);
            }

            //get the competitor list
            CMM.StationCompetitor[] stationCompetitorList = CMM.StationCompetitor.CompleteList();

            //now loop through the permission list
            for (int permissionCounter = 0; permissionCounter < permissionList.Length; permissionCounter++)
            {
                ConnectPermissions permission = permissionList[permissionCounter];

                //now loop through all the stations, and if market, station, or format match, turn on ShowStation
                for (int stationCounter = 0; stationCounter < stationList.Length; stationCounter++)
                {
                    Station station = stationList[stationCounter];

                    //check station
                    if (permission.StationID > 0)
                    {
                        if ((permission.CriticalMassMediaAppID == 0) || (permission.CriticalMassMediaAppID == cmmApp.CriticalMassMediaAppID))
                        {
                            if (station.StationID == permission.StationID)
                            {
                                station.ValidRecord = true;
                                station.AccessByStation = true;
                            }
                            else
                            {
                                //let's look into competitors
                                CMM.StationCompetitor[] filteredCompeitotrList = stationCompetitorList = Array.FindAll(stationCompetitorList, x => x.StationID == permission.StationID);
                                for (int competitorCounter = 0; competitorCounter < filteredCompeitotrList.Length; competitorCounter++)
                                {
                                    CMM.StationCompetitor tempCompettitor = filteredCompeitotrList[competitorCounter];
                                    if (station.StationID == tempCompettitor.CompetitorStationID)
                                    {
                                        station.ValidRecord = true;
                                        station.AccessByStation = true;
                                    }
                                }



                            }
                        }
                    }

                    if (permission.ProjectID > 0)
                    {
                        if ((permission.CriticalMassMediaAppID == 0) || (permission.CriticalMassMediaAppID == cmmApp.CriticalMassMediaAppID))
                        {
                            CMM.Project project = new Project(permission.ProjectID);
                            CMM.SalesOrder salesOrder = new SalesOrder(project.SalesOrderID);

                            if (station.StationID == CMM.Globals.MARKET_STUDY_STATION)
                            {
                                if (salesOrder.StationID == station.StationID)
                                {
                                    station.ValidRecord = true;

                                }

                            }
                        }
                    }

                    //check format
                    if (permission.FormatID > 0)
                    {
                        if ((permission.CriticalMassMediaAppID == 0) || (permission.CriticalMassMediaAppID == cmmApp.CriticalMassMediaAppID))
                        {
                            if (station.FormatID == permission.FormatID)
                            {
                                station.ValidRecord = true;
                                station.AccessByFormat = true;
                            }
                        }
                    }

                    //check market
                    if (permission.MarketID > 0)
                    {
                        if ((permission.CriticalMassMediaAppID == 0) || (permission.CriticalMassMediaAppID == cmmApp.CriticalMassMediaAppID))
                        {
                            if (station.MarketID == permission.MarketID)
                            {
                                station.ValidRecord = true;
                                station.AccessByMarket = true;
                            }
                        }

                    }

                }
            }

            //now that we have tagged all the valid stations, filgter them
            stationList = Array.FindAll(stationList, x => x.ValidRecord == true);

            //return the lsit

            return stationList;
        }

        /**************************************************************************************************************************/
        /*  FORMAT OPTIONS  */
        /**************************************************************************************************************************/
        public static Format[] FilterListBasedOnPermission(Format[] formatList, Personnel personnel, bool productAllAcess, ConnectPermissions[] permissionList = null)
        {

            formatList = Format.ResetValidRecord(formatList, false);

            //if they have access to everything for this product
            //turn on all stations
            if ((productAllAcess) || (personnel.AllAccess))
            {
                for (int formatCounter = 0; formatCounter < formatList.Length; formatCounter++)
                {
                    Format cmmFormat = formatList[formatCounter];
                    cmmFormat.ValidRecord = true;
                }
                return formatList;
            }

            //if they aren't all access, let's load their permissions
            if (permissionList == null)
            {
                permissionList = ConnectPermissions.GetPermissionList(personnel.PersonnelID);
            }


            //now loop through the permission list
            for (int permissionCounter = 0; permissionCounter < permissionList.Length; permissionCounter++)
            {
                ConnectPermissions permission = permissionList[permissionCounter];

                CMM.Station[] stationList = null;

                if (permission.MarketID > 0)
                {
                    stationList = CMM.Market.StationList(permission.MarketID, false);
                    stationList = CMM.Station.FilterIHeartMediaOnly(stationList);
                }

                //get the station permission
                Station station = new Station(permission.StationID);

                //now loop through all the stations, and if market, station, or format match, turn on ShowStation
                for (int formatCounter = 0; formatCounter < formatList.Length; formatCounter++)
                {
                    Format cmmFormat = formatList[formatCounter];

                    //check station
                    if (station.MarketID > 0)
                    {
                        if (cmmFormat.FormatID == station.FormatID)
                        {
                            cmmFormat.ValidRecord = true;
                        }
                    }

                    //check market
                    if (permission.FormatID > 0)
                    {
                        if (cmmFormat.FormatID == permission.FormatID)
                        {
                            cmmFormat.ValidRecord = true;

                        }
                    }

                    if (permission.MarketID > 0)
                    {

                        for (int stationCounter = 0; stationCounter < stationList.Length; stationCounter++)
                        {
                            CMM.Station marketStation = stationList[stationCounter];
                            if (cmmFormat.FormatID == marketStation.FormatID)
                            {
                                cmmFormat.ValidRecord = true;

                            }
                        }
                    }
                }


            }

            //now that we have tagged all the valid market, filter them
            formatList = Array.FindAll(formatList, x => x.ValidRecord == true);

            //return the list
            return formatList;
        }

        /**************************************************************************************************************************/
        /*  MARKET OPTIONS  */
        /**************************************************************************************************************************/
        public static Market[] FilterListBasedOnPermissionV2_WithApp(Market[] marketList, Personnel personnel, bool productAccess, bool productAllAcess, CMM.CriticalMassMediaApp cmmApp, ConnectPermissions[] permissionList = null, bool keepStationIDZero = false)
        {

            //now loop through the permission list
            CMM.Market[] formatMarketList = null;

            //loop through all stations and turn off ShowRecord
            for (int marketCounter = 0; marketCounter < marketList.Length; marketCounter++)
            {
                Market market = marketList[marketCounter];
                market.ValidRecord = false;
            }

            //if they have access to everything for this product
            //turn on all stations
            if ((productAllAcess) || (personnel.AllAccess))
            {
                for (int marketCounter = 0; marketCounter < marketList.Length; marketCounter++)
                {
                    Market market = marketList[marketCounter];
                    market.ValidRecord = true;
                }
                return marketList;
            }


            //if they aren't all access, let's load their permissions
            if (permissionList == null)
            {
                permissionList = ConnectPermissions.GetPermissionList(personnel.PersonnelID);
            }

            //if there's any format permissions, then we wan to figure it out by format
            //and load the market list based on oall their formats
            for (int permissionCounter = 0; permissionCounter < permissionList.Length; permissionCounter++)
            {
                ConnectPermissions permission = permissionList[permissionCounter];
                if (permission.FormatID > 0)
                {
                    formatMarketList = CMM.Personnel.PersonnelJobs.MarketListbyFormat(personnel.PersonnelID);
                    break;
                }
            }


            //now loop through the permission list
            for (int permissionCounter = 0; permissionCounter < permissionList.Length; permissionCounter++)
            {
                ConnectPermissions permission = permissionList[permissionCounter];

                int marketID = 0;

                if (permission.StationID > 0)
                {
                    CMM.Station cmmStation = new Station(permission.StationID);
                    marketID = cmmStation.MarketID;
                }

                if (permission.MarketID > 0)
                {
                    marketID = permission.MarketID;
                }

                if (permission.FormatID > 0)
                {
                    //now loop through all the stations, and if market, station, or format match, turn on ShowStation
                    for (int marketCounter = 0; marketCounter < marketList.Length; marketCounter++)
                    {
                        Market market = marketList[marketCounter];

                        for (int formatMarketCounter = 0; formatMarketCounter < formatMarketList.Length; formatMarketCounter++)
                        {
                            CMM.Market formatMarket = formatMarketList[formatMarketCounter];

                            if (formatMarket.MarketID == market.MarketID)
                            {
                                market.ValidRecord = true;
                            }
                        }

                    }
                }



                if (marketID > 0)
                {

                    //now loop through all the stations, and if market, station, or format match, turn on ShowStation
                    for (int marketCounter = 0; marketCounter < marketList.Length; marketCounter++)
                    {
                        Market market = marketList[marketCounter];

                        //if it's a special permission for that app
                        if (permission.CriticalMassMediaAppID == cmmApp.CriticalMassMediaAppID)
                        {
                            if (marketID == market.MarketID)
                            {
                                market.ValidRecord = true;
                            }
                        }

                        if ((permission.CriticalMassMediaAppID == 0) && (productAccess) && (market.MarketID == marketID))
                        {
                            market.ValidRecord = true;
                        }
                    }
                }
            }

            //now that we have tagged all the valid stations, filgter them
            marketList = Array.FindAll(marketList, x => x.ValidRecord == true);

            //return the lsit

            return marketList;
        }
        public static Market[] FilterListBasedOnPermission(Market[] marketList, Personnel personnel, bool productAllAcess, ConnectPermissions[] permissionList = null)
        {

            //loop through all stations and turn off ShowRecord
            for (int marketCounter = 0; marketCounter < marketList.Length; marketCounter++)
            {
                Market market = marketList[marketCounter];
                market.ShowMarket = false;
            }

            //if they have access to everything for this product
            //turn on all stations
            if ((productAllAcess) || (personnel.AllAccess))
            {
                for (int marketCounter = 0; marketCounter < marketList.Length; marketCounter++)
                {
                    Market market = marketList[marketCounter];
                    market.ShowMarket = true;
                }
                return marketList;
            }

            //if they aren't all access, let's load their permissions
            if (permissionList == null)
            {
                permissionList = ConnectPermissions.GetPermissionList(personnel.PersonnelID);
            }

            //now loop through the permission list
            CMM.Station[] cmmStationList = CMM.Station.CompleteList();

            for (int permissionCounter = 0; permissionCounter < permissionList.Length; permissionCounter++)
            {
                ConnectPermissions permission = permissionList[permissionCounter];

                if (permission.StationID > 0)
                {
                    //get the station permission
                    Station station = CMM.Station.FindStation(cmmStationList, permission.StationID);


                    //now loop through all the stations, and if market, station, or format match, turn on ShowStation
                    for (int marketCounter = 0; marketCounter < marketList.Length; marketCounter++)
                    {
                        Market market = marketList[marketCounter];

                        //check station
                        if (station.MarketID > 0)
                        {
                            if (market.MarketID == station.MarketID)
                            {
                                market.ShowMarket = true;
                            }
                        }

                        //check market
                        if (permission.MarketID > 0)
                        {
                            if (market.MarketID == permission.MarketID)
                            {
                                market.ShowMarket = true;

                            }
                        }
                    }
                }

                if (permission.FormatID > 0)
                {
                    //now loop through all the stations, and if market, station, or format match, turn on ShowStation
                    for (int marketCounter = 0; marketCounter < marketList.Length; marketCounter++)
                    {
                        Market market = marketList[marketCounter];
                        CMM.Station[] filteredStationList = Array.FindAll(cmmStationList, x => x.MarketID == market.MarketID);

                        for (int stationCounter = 0; stationCounter < filteredStationList.Length; stationCounter++)
                        {
                            CMM.Station cmmStation = filteredStationList[stationCounter];

                            if ((cmmStation.FormatID == permission.FormatID) && (cmmStation.MarketID == market.MarketID))
                            {
                                market.ShowMarket = true;
                            }
                        }

                    }
                }

                if (permission.MarketID > 0)
                {
                    //now loop through all the stations, and if market, station, or format match, turn on ShowStation
                    for (int marketCounter = 0; marketCounter < marketList.Length; marketCounter++)
                    {
                        Market market = marketList[marketCounter];
                        if (permission.MarketID == market.MarketID)
                        {
                            market.ShowMarket = true;
                        }
                    }

                }
            }


            //now that we have tagged all the valid market, filter them
            marketList = Array.FindAll(marketList, x => x.ShowMarket == true);

            //return the list
            return marketList;
        }

        #endregion


        /***************************************************************************************/
        /* DELETE ME */
        /***************************************************************************************/
        #region
        public static ConnectPermissions[] DION_DELETE_PermissionListByStation(int stationID)
        {
            CMM.Personnel.PersonnelJobs[] jobList = CMM.Personnel.PersonnelJobs.CompleteList();
            jobList = Array.FindAll(jobList, x => x.StationID == stationID);

            CMM.ConnectPermissions[] theList = new ConnectPermissions[0]; //dion_delete ConvertFromJobList(jobList);

            return theList;

        }
        public static ConnectPermissions[] DION_DELETE_PermissionListByFormat(int formatID)
        {
            CMM.Personnel.PersonnelJobs[] jobList = CMM.Personnel.PersonnelJobs.CompleteList();
            jobList = Array.FindAll(jobList, x => x.FormatID == formatID);

            CMM.ConnectPermissions[] theList = new ConnectPermissions[0]; //dion_delete ConvertFromJobList(jobList);

            return theList;

        }
        public static ConnectPermissions[] DION_DELETE_PermissionListByMarket(int marketID)
        {
            CMM.Personnel.PersonnelJobs[] jobList = CMM.Personnel.PersonnelJobs.CompleteList();
            jobList = Array.FindAll(jobList, x => x.MarketID == marketID);

            CMM.ConnectPermissions[] theList = new ConnectPermissions[0]; //dion_delete ConvertFromJobList(jobList);

            return theList;
        }
        public static ConnectPermissions[] DION_DELETE_PermissionListByProgrammingType(int programmingTypeID)
        {
            //converted 10.22.25
            CMM.Personnel.PersonnelJobs[] completeJobList = CMM.Personnel.PersonnelJobs.CompleteList();

            CMM.ConnectPermissions[] permissionList = null; // CMM.ConnectPermissions.ConvertFromJobList(completeJobList);

            return permissionList;

        }
        public static ConnectPermissions[] DION_DELETE_PermissionListByPPMOnly(Personnel personnel, bool productAllAcess, ConnectPermissions[] permissionList)
        {
            //if they have access to everything for this product
            //turn on all stations
            if ((productAllAcess) || (personnel.AllAccess))
            {
                return permissionList;
            }

            CMM.Market[] marketList = CMM.Market.List();
            CMM.NielsenMarket[] nielsenMarketList = CMM.NielsenMarket.List();

            for (int counter = 0; counter < permissionList.Length; counter++)
            {
                ConnectPermissions connectPermission = permissionList[counter];
                connectPermission.ValidRecord = false;

                if (connectPermission.FormatID > 0)
                {
                    connectPermission.ValidRecord = true;
                }
                if (connectPermission.MarketID > 0)
                {
                    CMM.Market cmmMarket = CMM.Market.Find(marketList, connectPermission.MarketID);
                    CMM.NielsenMarket nielsenMarket = CMM.NielsenMarket.Find(nielsenMarketList, cmmMarket.NielsenMarketID);

                    if (nielsenMarket.NielsenPPMDiaryTypeID == 3) //3 =PPM
                    {
                        connectPermission.ValidRecord = true;
                    }
                }

                if (connectPermission.StationID > 0)
                {
                    CMM.Station cmmStation = new Station(connectPermission.StationID);
                    CMM.Market cmmMarket = CMM.Market.Find(marketList, cmmStation.MarketID);
                    CMM.NielsenMarket nielsenMarket = CMM.NielsenMarket.Find(nielsenMarketList, cmmMarket.NielsenMarketID);

                    if (nielsenMarket.NielsenPPMDiaryTypeID == 3)
                    {
                        connectPermission.ValidRecord = true;
                    }
                }

            }

            permissionList = Array.FindAll(permissionList, x => x.ValidRecord == true);

            return permissionList;
        }
        #endregion

    }


    public class ConnectPermissionReport
    {
        public int PersonnelID = 0;
        public string PersonnelName = "";
        public string PersonnelEmail = "";

        public bool CMMEmployee = false;

        public string LastConnectLogin = "";

        public int JobTitleID = 0;
        public string JobTitleName = "";

        public int StationID = 0;
        public string StationName = "";
        public int FormatID = 0;
        public string FormatName = "";
        public int MarketID = 0;
        public string MarketName = "";

        public bool GlobalAccess = false;
        public bool AllDataAccess = false;

        public bool SomeConnectAccess = false;

        public bool JobTitleRecord = false;
        public bool PermissionRecord = false;

        public bool AirplayLogAllAccess = false;

        public bool ArchitectureXRaySpecificAccess = false;
        public bool ArchitectureXRayAllAccess = false;
        public bool ArchitextureXRayWeeklyEmail = false;
        public bool ArchitectureXRayAccess = false; 

        public bool ArtistTestingAllAccess = false;

        public bool BINMeterDataReportAllAccess = false;

        public bool CalloutCalendarsSpecificAccess = false;
        public bool CalloutCalendarsAllAccess = false;

        public bool CalloutMontageHistorySpecificAccess = false;
        public bool CalloutMontageHistoryAllAccess = false;

        public bool CalloutScreenHistorySpecificAccess = false;
        public bool CalloutScreenHistoryAllAccess = false;

        public bool MontageAlertEmail = false;

        public bool ConsolidatedReportSpecificAccess = false;
        public bool ConsolidatedReportAllAccess = false;

        public bool CumeDensityReportSpecificAccess = false;
        public bool CumeDensityReportAllAccess = false;
        public bool CumeDensityReportEmail = false;

        public bool DemoDayPartReportSpecificAccess = false;
        public bool DemoDayPartReportAllAccess = false;
        public bool DemoDayPartReportSendEmailMulti = false;
        public bool DemoDayPartReportSendEmailSingle = false;

        public bool ExposureReportSpecificAccess = false;
        public bool ExposurereportAllAccess = false;

        public bool ExposureReportWebSpecificAccess = false;
        public bool ExposurereportWebAllAccess = false;
        public bool ExposurereportWebSummaryEmail = false;

        public bool GSelectorSpecificAccess = false;
        public bool GSelectorAllAccess = false;
        public bool GSelectorDeveloperAccess= false;

        public bool GSelectorTicketSystemAccess = false;
        public bool GSelectorTicketSystemAllAccess = false;
        public bool GSelectorTicketSystemAdminAccess = false; 
        public bool GSelectorTicketSystemOptOutOfWeeklyEmails = false;
        public bool GSelectorTicketSystemReceiveFullWeeklyReport = false;

        public bool IACMashupAllAccess = false;

        public bool IACReportAllAccess = false;

//dion_delete 05.03.36        public bool IHeartTrendReportAdminAccess = false;
        public bool IHeartTrendReportAccess = false; 
        public bool IHeartTrendReportAllAccess = false; 
    //dion_Delete    public bool IHeartTrendReportEmailWhenAvailable = false; 
     //dion_Delete 05.03.26   public bool IHeartTrendReportEmailByGroup = false; 
    //dion_delete 05.03.26    public bool IHeartTrendReportEmailWeekly = false;

        public bool KicksAndKicksSpecificAccess = false;
        public bool KicksAndKicksAllAccess = false;

        public bool LabelSongHistoryAllAccess = false;

        public bool MarketHighlightReportAccess = false; 
        public bool MarketHighlightReportAllAccess = false; 

        public bool MarketingPromotionsSurveyRequest = false;

        public bool MediabaseSongInformationAllAccess = false;

        public bool MediaMonitorMeterReportSpecificAccess = false;
        public bool MediaMonitorMeterReportAllAccess = false;
        public bool MediaMonitorMeterReportWeeklyEmail = false;
        public bool MediaMonitorMeterReportSummaryEmail = false;

        public bool MusicLabPreTestingAccess = false; 
        public bool MusicLabPreTestingAllAccess = false;

        public bool MyStationSpecificAccess = false;
        public bool MyStationAllAccess = false;

        public bool NielsenEarlyMonitorPredictorSpecificAccess  = false;
        public bool NielsenEarlyMonitorPredictorAllAccess = false;
        public bool NielsenEarlyMonitorPredictorWeeklyEmail = false;

        public bool NielsenSummaryReportAccess = false;
        public bool NielsenSummaryReportAllAccess = false;

        public bool NewHookApprovalAllAccess = false;
        public bool NewHookApprovalEmail = false;

        public bool NielsenDataCPRInsightSpecificAccess = false;
        public bool NielsenDataCPRInsightAllAccess = false;

        public bool PushConsolidatedStationBreakout = false;
        public bool PushConsolidatedAllAccess = false;

        public bool QHChartBuilderSpecificAccess = false;
        public bool QHChartBuilderAllAccess = false;

        public bool RatingsReportBuilderSpecificAccess = false;
        // public bool RatingsReportBuilderAllAccess = false;

        public bool QHChartBuilderSummaryAccess = false;

        //actually reach and freq
        public bool ResearchFrequencyAccess = false;
        public bool ResearchFrequencyAllAccess = false;
        public bool ResearchFrequencyEmail = false; //6.21.23


        public bool ResearchMashupAllAccess = false;

        public bool ResearchPlannerSpecificAccess = false;

        public bool ScopeAllAccess = false;

        public bool SideBySideLogsAllAccess = false;

        public bool SocialDashboardSpecificAccess = false;
        public bool SocialDashboardAllAccess = false;

        public bool SocialMediaAccountsSpecificAccess = false;
        public bool SocialMediaAccountsAllAccess = false;

        public bool SongAveragingSpecificAccess = false;
        public bool SongAveragingAllAccess = false;

        public bool SongHistoryAccess = false;

        public bool SongRotationTrackerSpecificAccess = false;
        public bool SongRotationTrackerAllAccess = false;

        public bool SongsToBeAddedSurvyeRequest = false;

        public bool SpinsToExcelAllAccess = false;

        public bool StationReviewSpecificAccess = false;
        public bool StationReviewAllAccess = false;

        public bool StrategicActionPlansSpecificAccess = false;
        public bool StrategicActionPlansAllAccess = false;

        public bool TallyDataPullAccess = false; 
        public bool TallyDataPullAllAccess = false; 
        public bool TallyAdminAccess = false;

        public bool TritonDigitalListeningSpecificAccess = false;
        public bool TritonDigitalListeningAllAccess = false;
        public bool TritonDigitalListeningYoYAccess = false;

        public bool VoiceTrackReportAccess = false;
        public bool VoiceTrackReportAllAccess = false;

        /*****************************************************************************************/
        /*****************************************************************************************/

        public ConnectPermissionReport() { }

        public static void GenerateReport()
        {

            //get a list of all personnel Job titles
            CMM.Personnel.PersonnelJobs[] personnelJobTitleList = CMM.Personnel.PersonnelJobs.CompleteList();

            //get a list of all personnel with a newtork login
            Personnel[] networkPersonnelList = CMM.Personnel.PersonnelJobs.UserListWithNetworkLogin();

            //get a list of all permissions
            CMM.ConnectPermissions[] completePermissionList = new ConnectPermissions[0]; //dion_Delete CMM.ConnectPermissions.PermissionListAll();

            int completeReportCounter = -1;
            CMM.ConnectPermissionReport[] connectPermissionReportList = new ConnectPermissionReport[0];

            //get rid of people that shouldn't be in report
            networkPersonnelList = Array.FindAll(networkPersonnelList, x => x.HideFromConnectAnalysisReport == false);


            //loop through each user
            for (int personnelCounter = 0; personnelCounter < networkPersonnelList.Length; personnelCounter++)
            {
                CMM.ConnectPermissionReport[] personnelPermissionReportList = new ConnectPermissionReport[0];
                int reportPermissionCounter = -1;

                //get reference to personnel
                CMM.Personnel personnel = networkPersonnelList[personnelCounter];


                //get the filtered job list
                CMM.Personnel.PersonnelJobs[] filteredPersonnelJobList = Array.FindAll(personnelJobTitleList, x => x.PersonnelID == personnel.PersonnelID);

                //get the filtered list
                CMM.ConnectPermissions[] filteredPermissionList = Array.FindAll(completePermissionList, x => x.PersonnelID == personnel.PersonnelID);

                //if they have neither then create a single record
                if ((filteredPersonnelJobList.Length == 0) && (filteredPermissionList.Length == 0))
                {
                    reportPermissionCounter++;
                    personnelPermissionReportList = new ConnectPermissionReport[1];
                    personnelPermissionReportList[reportPermissionCounter] = new ConnectPermissionReport();
                }
                else
                {
                    //loop through all their job titles
                    for (int jobTitleCounter = 0; jobTitleCounter < filteredPersonnelJobList.Length; jobTitleCounter++)
                    {
                        CMM.Personnel.PersonnelJobs personnelJobTitle = filteredPersonnelJobList[jobTitleCounter];

                        int permissonTracker = 0;

                        //now loop through personnel permissions and see if we can find any
                        for (int permissionCounter = 0; permissionCounter < filteredPermissionList.Length; permissionCounter++)
                        {
                            CMM.ConnectPermissions permission = filteredPermissionList[permissionCounter];
                            
                            if ((personnelJobTitle.StationID > 0) && (personnelJobTitle.StationID == permission.StationID))
                            {
                                permissonTracker++;
                                permission.ValidRecord = true;
                                Array.Resize(ref personnelPermissionReportList, personnelPermissionReportList.Length + 1);
                                reportPermissionCounter++;
                                personnelPermissionReportList[reportPermissionCounter] = new ConnectPermissionReport();
                                personnelPermissionReportList[reportPermissionCounter].JobTitleID = personnelJobTitle.JobTitleID;
                                personnelPermissionReportList[reportPermissionCounter].StationID = personnelJobTitle.StationID;
                                personnelPermissionReportList[reportPermissionCounter].JobTitleRecord = true;
                                personnelPermissionReportList[reportPermissionCounter].PermissionRecord = true;
                            }

                            if ((personnelJobTitle.MarketID > 0) && (personnelJobTitle.MarketID == permission.MarketID))
                            {
                                permissonTracker++;
                                permission.ValidRecord = true;
                                Array.Resize(ref personnelPermissionReportList, personnelPermissionReportList.Length + 1);
                                reportPermissionCounter++;
                                personnelPermissionReportList[reportPermissionCounter] = new ConnectPermissionReport();
                                personnelPermissionReportList[reportPermissionCounter].JobTitleID = personnelJobTitle.JobTitleID;
                                personnelPermissionReportList[reportPermissionCounter].MarketID = personnelJobTitle.MarketID;
                                personnelPermissionReportList[reportPermissionCounter].JobTitleRecord = true;
                                personnelPermissionReportList[reportPermissionCounter].PermissionRecord = true;
                            }

                            if ((personnelJobTitle.FormatID > 0) && (personnelJobTitle.FormatID == permission.FormatID))
                            {
                                permissonTracker++;
                                permission.ValidRecord = true;
                                Array.Resize(ref personnelPermissionReportList, personnelPermissionReportList.Length + 1);
                                reportPermissionCounter++;
                                personnelPermissionReportList[reportPermissionCounter] = new ConnectPermissionReport();
                                personnelPermissionReportList[reportPermissionCounter].JobTitleID = personnelJobTitle.JobTitleID;
                                personnelPermissionReportList[reportPermissionCounter].FormatID = personnelJobTitle.FormatID;
                                personnelPermissionReportList[reportPermissionCounter].JobTitleRecord = true;
                                personnelPermissionReportList[reportPermissionCounter].PermissionRecord = true;
                            }
                        }

                        //if we found no permissios, then we need to add a record for job title
                        if (permissonTracker == 0 )
                        {
                            Array.Resize(ref personnelPermissionReportList, personnelPermissionReportList.Length + 1);
                            reportPermissionCounter++;
                            personnelPermissionReportList[reportPermissionCounter] = new ConnectPermissionReport();
                            personnelPermissionReportList[reportPermissionCounter].JobTitleID = personnelJobTitle.JobTitleID;
                            personnelPermissionReportList[reportPermissionCounter].StationID = personnelJobTitle.StationID;
                            personnelPermissionReportList[reportPermissionCounter].MarketID = personnelJobTitle.MarketID;
                            personnelPermissionReportList[reportPermissionCounter].FormatID = personnelJobTitle.FormatID;
                            personnelPermissionReportList[reportPermissionCounter].JobTitleRecord = true;
                        }
                    }

                    //filter out records used and add additional 
                    if (!personnel.AllAccess)
                    {
                        filteredPermissionList = Array.FindAll(filteredPermissionList, x => x.ValidRecord == false);
                        for (int permissionCounter = 0; permissionCounter < filteredPermissionList.Length; permissionCounter++)
                        {
                            CMM.ConnectPermissions permission = filteredPermissionList[permissionCounter];

                            if (permission.StationID > 0)
                            {
                                permission.ValidRecord = true;
                                Array.Resize(ref personnelPermissionReportList, personnelPermissionReportList.Length + 1);
                                reportPermissionCounter++;
                                personnelPermissionReportList[reportPermissionCounter] = new ConnectPermissionReport();
                                personnelPermissionReportList[reportPermissionCounter].JobTitleID = 0;
                                personnelPermissionReportList[reportPermissionCounter].JobTitleName = "N/A";
                                personnelPermissionReportList[reportPermissionCounter].StationID = permission.StationID;
                                personnelPermissionReportList[reportPermissionCounter].PermissionRecord = true;
                            }

                            if (permission.MarketID > 0)
                            {
                                permission.ValidRecord = true;
                                Array.Resize(ref personnelPermissionReportList, personnelPermissionReportList.Length + 1);
                                reportPermissionCounter++;
                                personnelPermissionReportList[reportPermissionCounter] = new ConnectPermissionReport();
                                personnelPermissionReportList[reportPermissionCounter].JobTitleID = 0;
                                personnelPermissionReportList[reportPermissionCounter].JobTitleName = "N/A";
                                personnelPermissionReportList[reportPermissionCounter].MarketID = permission.MarketID;
                                personnelPermissionReportList[reportPermissionCounter].PermissionRecord = true;
                            }

                            if (permission.FormatID > 0)
                            {
                                permission.ValidRecord = true;
                                Array.Resize(ref personnelPermissionReportList, personnelPermissionReportList.Length + 1);
                                reportPermissionCounter++;
                                personnelPermissionReportList[reportPermissionCounter] = new ConnectPermissionReport();
                                personnelPermissionReportList[reportPermissionCounter].JobTitleID = 0;
                                personnelPermissionReportList[reportPermissionCounter].JobTitleName = "N/A";
                                personnelPermissionReportList[reportPermissionCounter].FormatID = permission.FormatID;
                                personnelPermissionReportList[reportPermissionCounter].PermissionRecord = true;
                            }
                        }
                    }

                }

                //now that we are done we can setup the rest of the records
                for (int pesonnelPermissionConter = 0; pesonnelPermissionConter < personnelPermissionReportList.Length; pesonnelPermissionConter++)
                {
                    CMM.ConnectPermissionReport personnelPermissionReport = personnelPermissionReportList[pesonnelPermissionConter];
                    personnelPermissionReport.PersonnelID = personnel.PersonnelID;
                    personnelPermissionReport.PersonnelName = personnel.Name;
                    personnelPermissionReport.PersonnelEmail = personnel.Email;
                    personnelPermissionReport.LastConnectLogin = Functions.cmm_date(personnel.LastConnectActivity);

                    personnelPermissionReport.CMMEmployee = personnel.CMMEmployee;

                    personnelPermissionReport.AllDataAccess = personnel.AllAccess;

                    personnelPermissionReport.GlobalAccess = personnel.GlobalAccess;
                    if (personnelPermissionReport.GlobalAccess)
                    {
                        personnelPermissionReport.SomeConnectAccess = true;
                    }

                    personnelPermissionReport.AirplayLogAllAccess = personnel.AirplayLogAccess;
                    if (personnelPermissionReport.AirplayLogAllAccess)
                    {
                        personnelPermissionReport.SomeConnectAccess = true;
                    }
                    
                    personnelPermissionReport.ArchitectureXRaySpecificAccess = personnel.CategoryArchitectureExposureReportAccess;
                    personnelPermissionReport.ArchitectureXRayAllAccess = personnel.CategoryArchitectureExposureReportAllAccess;
                    personnelPermissionReport.ArchitextureXRayWeeklyEmail = personnel.CategoryArchitectureExposureReportSendWeeklyEmail;
                    if ((personnelPermissionReport.AirplayLogAllAccess) || (personnelPermissionReport.ArchitectureXRayAllAccess))
                    {
                        personnelPermissionReport.SomeConnectAccess = true;
                    }

                    personnelPermissionReport.ArtistTestingAllAccess = personnel.ArtistResearchAllAccess;
                    if ((personnelPermissionReport.ArtistTestingAllAccess))
                    {
                        personnelPermissionReport.SomeConnectAccess = true;
                    }

                    personnelPermissionReport.BINMeterDataReportAllAccess = personnel.BINMeterDataReportAllAccess;
                    if ((personnelPermissionReport.BINMeterDataReportAllAccess))
                    {
                        personnelPermissionReport.SomeConnectAccess = true;
                    }

                    personnelPermissionReport.CalloutCalendarsSpecificAccess = personnel.CalloutCalendarAccess;
                    personnelPermissionReport.CalloutCalendarsAllAccess = personnel.CalloutCalendarAllAccess;
                    if ((personnelPermissionReport.CalloutCalendarsSpecificAccess) || (personnelPermissionReport.CalloutCalendarsAllAccess))
                    {
                        personnelPermissionReport.SomeConnectAccess = true;
                    }

                    personnelPermissionReport.CalloutMontageHistorySpecificAccess = personnel.CalloutMontageHistoryAccess;
                    personnelPermissionReport.CalloutMontageHistoryAllAccess = personnel.CalloutMontageHistoryAllAccess;
                    if ((personnelPermissionReport.CalloutMontageHistorySpecificAccess) || (personnelPermissionReport.CalloutMontageHistoryAllAccess))
                    {
                        personnelPermissionReport.SomeConnectAccess = true;
                    }

                    personnelPermissionReport.CalloutScreenHistorySpecificAccess = personnel.CalloutScreenHistoryAccess;
                    personnelPermissionReport.CalloutScreenHistoryAllAccess = personnel.CalloutScreenHistoryAllAccess;
                    if ((personnelPermissionReport.CalloutScreenHistorySpecificAccess) || (personnelPermissionReport.CalloutScreenHistoryAllAccess))
                    {
                        personnelPermissionReport.SomeConnectAccess = true;
                    }

                    personnelPermissionReport.MontageAlertEmail = personnel.MontageAlertEmail;
                    if (personnelPermissionReport.MontageAlertEmail)
                    {
                        personnelPermissionReport.SomeConnectAccess = true;
                    }

                    personnelPermissionReport.ConsolidatedReportSpecificAccess = personnel.ConsolidatedReportAccess;
                    personnelPermissionReport.ConsolidatedReportAllAccess = personnel.ConsolidatedReportAllAccess;
                    if ((personnelPermissionReport.ConsolidatedReportSpecificAccess) || (personnelPermissionReport.ConsolidatedReportAllAccess))
                    {
                        personnelPermissionReport.SomeConnectAccess = true;
                    }


                    personnelPermissionReport.ExposureReportSpecificAccess = personnel.ExposureReportAccess;
                    personnelPermissionReport.ExposurereportAllAccess = personnel.ExposureReportAllAccess;
                    if ((personnelPermissionReport.ExposureReportSpecificAccess) || (personnelPermissionReport.ExposurereportAllAccess))
                    {
                        personnelPermissionReport.SomeConnectAccess = true;
                    }

                    personnelPermissionReport.ExposureReportWebSpecificAccess = personnel.ExposureReportWebAccess;
                    personnelPermissionReport.ExposurereportWebAllAccess = personnel.ExposureReportWebAllAccess;
                    personnelPermissionReport.ExposurereportWebSummaryEmail = personnel.ExposureReportFormatSummarySendEmail;
                    if ((personnelPermissionReport.ExposureReportWebSpecificAccess) || (personnelPermissionReport.ExposurereportWebAllAccess))
                    {
                        personnelPermissionReport.SomeConnectAccess = true;
                    }

                    personnelPermissionReport.GSelectorSpecificAccess = personnel.GSelectorAccess;
                    personnelPermissionReport.GSelectorAllAccess = personnel.GSelectorAllAccess;
                    personnelPermissionReport.GSelectorDeveloperAccess = personnel.GSelectorDeveloperAccess;
                    if ((personnelPermissionReport.GSelectorSpecificAccess) || (personnelPermissionReport.GSelectorAllAccess) || (personnelPermissionReport.GSelectorAllAccess))
                    {
                        personnelPermissionReport.SomeConnectAccess = true;
                    }


                    personnelPermissionReport.GSelectorTicketSystemAccess = personnel.GSelectorTicketSystemAccess;
                    personnelPermissionReport.GSelectorTicketSystemAllAccess = personnel.GSelectorTicketSystemAllAccess;
                    personnelPermissionReport.GSelectorTicketSystemAdminAccess = personnel.GSelectorTicketSystemAdminAccess;
                    personnelPermissionReport.GSelectorTicketSystemOptOutOfWeeklyEmails = personnel.GSelectorTicketSystemOptOutOfWeeklyEmails;
                    personnelPermissionReport.GSelectorTicketSystemReceiveFullWeeklyReport = personnel.GSelectorTicketSystemReceiveFullWeeklyReport;
                    if ((personnelPermissionReport.GSelectorTicketSystemAccess) || (personnelPermissionReport.GSelectorTicketSystemAllAccess) || (personnelPermissionReport.GSelectorAllAccess))
                    {
                        personnelPermissionReport.SomeConnectAccess = true;
                    }
                    
                    personnelPermissionReport.IACMashupAllAccess = personnel.IACMashupAccess;
                    if ((personnelPermissionReport.IACMashupAllAccess))
                    {
                        personnelPermissionReport.SomeConnectAccess = true;
                    }

                    personnelPermissionReport.IACReportAllAccess = personnel.IACReportAllAccess;
                    if ((personnelPermissionReport.IACReportAllAccess))
                    {
                        personnelPermissionReport.SomeConnectAccess = true;
                    }

                    personnelPermissionReport.IHeartTrendReportAccess = personnel.IHeartTrendReportAccess;
                    personnelPermissionReport.IHeartTrendReportAllAccess = personnel.IHeartTrendReportAllAccess;
                    if ((personnelPermissionReport.IHeartTrendReportAccess) || (personnelPermissionReport.IHeartTrendReportAllAccess))
                    {
                        personnelPermissionReport.SomeConnectAccess = true;
                    }

                    personnelPermissionReport.KicksAndKicksSpecificAccess = personnel.KicksAndKissesReportAccess;
                    personnelPermissionReport.KicksAndKicksAllAccess = personnel.KicksAndKissesReportAllAccess;
                    if ((personnelPermissionReport.KicksAndKicksSpecificAccess) || (personnelPermissionReport.KicksAndKicksAllAccess))
                    {
                        personnelPermissionReport.SomeConnectAccess = true;
                    }

                    personnelPermissionReport.LabelSongHistoryAllAccess = personnel.LabelHistoryAccess;
                    if ((personnelPermissionReport.LabelSongHistoryAllAccess))
                    {
                        personnelPermissionReport.SomeConnectAccess = true;
                    }

                    personnelPermissionReport.MarketingPromotionsSurveyRequest = personnel.MarketingPromotionsSurveyRequestAccess;
                    if ((personnelPermissionReport.MarketingPromotionsSurveyRequest))
                    {
                        personnelPermissionReport.SomeConnectAccess = true;
                    }

                    personnelPermissionReport.MediabaseSongInformationAllAccess = personnel.MediabaseSongSpinAccess;
                    if ((personnelPermissionReport.MediabaseSongInformationAllAccess))
                    {
                        personnelPermissionReport.SomeConnectAccess = true;
                    }

                    personnelPermissionReport.MediaMonitorMeterReportSpecificAccess = personnel.MediaMonitorMeterReportAccess;
                    personnelPermissionReport.MediaMonitorMeterReportAllAccess = personnel.MediaMonitorMeterReportAllAccess;
                    personnelPermissionReport.MediaMonitorMeterReportWeeklyEmail = personnel.MediaMonitorMeterReportSendEmail;
                    personnelPermissionReport.MediaMonitorMeterReportSummaryEmail = personnel.MediaMonitorMeterSummaryReportSendEmail;
                    if ((personnelPermissionReport.MediaMonitorMeterReportSpecificAccess) || (personnelPermissionReport.MediaMonitorMeterReportAllAccess))
                    {
                        personnelPermissionReport.SomeConnectAccess = true;
                    }
                    if ((personnelPermissionReport.MediaMonitorMeterReportWeeklyEmail) || (personnelPermissionReport.MediaMonitorMeterReportSummaryEmail))
                    {
                        personnelPermissionReport.SomeConnectAccess = true;
                    }

                    personnelPermissionReport.MusicLabPreTestingAccess = personnel.MusicLabPreTestingAccess;
                    personnelPermissionReport.MusicLabPreTestingAllAccess = personnel.MusicLabPreTestingAllAccess;
                    if ((personnelPermissionReport.MusicLabPreTestingAccess) || (personnelPermissionReport.MusicLabPreTestingAllAccess))
                    {
                        personnelPermissionReport.SomeConnectAccess = true;
                    }

                    personnelPermissionReport.MyStationSpecificAccess = personnel.MyStationAccess;
                    personnelPermissionReport.MyStationAllAccess = personnel.MyStationAllAccess;
                    if ((personnelPermissionReport.MyStationSpecificAccess) || (personnelPermissionReport.MyStationAllAccess))
                    {
                        personnelPermissionReport.SomeConnectAccess = true;
                    }

                    personnelPermissionReport.NewHookApprovalAllAccess = personnel.HookApprovalEmail;
                    personnelPermissionReport.NewHookApprovalEmail = personnel.HookApprovalEmail;
                    if ((personnelPermissionReport.NewHookApprovalAllAccess) || (personnelPermissionReport.NewHookApprovalEmail))
                    {
                        personnelPermissionReport.SomeConnectAccess = true;
                    }

                    personnelPermissionReport.NielsenDataCPRInsightSpecificAccess = personnel.NielsendDataAccess;
                    personnelPermissionReport.NielsenDataCPRInsightAllAccess = personnel.NielsenDataAllAccess;
                    if ((personnelPermissionReport.NielsenDataCPRInsightSpecificAccess) || (personnelPermissionReport.NielsenDataCPRInsightAllAccess))
                    {
                        personnelPermissionReport.SomeConnectAccess = true;
                    }

                    personnelPermissionReport.NielsenEarlyMonitorPredictorSpecificAccess = personnel.TonyTravattoReportAccess;
                    personnelPermissionReport.NielsenEarlyMonitorPredictorAllAccess = personnel.TonyTravattoReportAllAccess;
                    personnelPermissionReport.NielsenEarlyMonitorPredictorWeeklyEmail = personnel.TonyTravattoReportSendEmail;
                    if ((personnelPermissionReport.NielsenEarlyMonitorPredictorSpecificAccess) || (personnelPermissionReport.NielsenEarlyMonitorPredictorAllAccess))
                    {
                        personnelPermissionReport.SomeConnectAccess = true;
                    }

                    personnelPermissionReport.NielsenSummaryReportAccess = personnel.NielsenSummaryReportAccess;
                    personnelPermissionReport.NielsenSummaryReportAllAccess = personnel.NielsenSummaryReportAllAccess;
                    if ((personnelPermissionReport.NielsenSummaryReportAccess) || (personnelPermissionReport.NielsenSummaryReportAllAccess))
                    {
                        personnelPermissionReport.SomeConnectAccess = true;
                    }

                    personnelPermissionReport.PushConsolidatedStationBreakout = personnel.ConsolidatedPushReportStationBreakout ;
                    personnelPermissionReport.PushConsolidatedAllAccess = personnel.ConsolidatedPushReportAccess;
                    if ((personnelPermissionReport.PushConsolidatedStationBreakout) || (personnelPermissionReport.PushConsolidatedAllAccess))
                    {
                        personnelPermissionReport.SomeConnectAccess = true;
                    }

                    personnelPermissionReport.RatingsReportBuilderSpecificAccess = personnel.RatingsBuilderReportAccess;
                    if ((personnelPermissionReport.RatingsReportBuilderSpecificAccess))
                    {
                        personnelPermissionReport.SomeConnectAccess = true;
                    }

                    personnelPermissionReport.ResearchFrequencyAccess = personnel.ResearchFrequencyAccess;
                    personnelPermissionReport.ResearchFrequencyAllAccess = personnel.ResearchFrequencyAllAccess;
                    personnelPermissionReport.ResearchFrequencyEmail = personnel.ResearchFrequencyEmail;
                    if ((personnelPermissionReport.ResearchFrequencyAccess) || (personnelPermissionReport.ResearchFrequencyAllAccess))
                    {
                        personnelPermissionReport.SomeConnectAccess = true;
                    }

                    personnelPermissionReport.ResearchMashupAllAccess = personnel.ResearchMashupAccess;
                    if ((personnelPermissionReport.ResearchMashupAllAccess))
                    {
                        personnelPermissionReport.SomeConnectAccess = true;
                    }

                    personnelPermissionReport.ResearchPlannerSpecificAccess = personnel.ResearchPlannerAccess;
                    if ((personnelPermissionReport.ResearchPlannerSpecificAccess))
                    {
                        personnelPermissionReport.SomeConnectAccess = true;
                    }

                    personnelPermissionReport.ScopeAllAccess = personnel.ScopeAccess;
                    if ((personnelPermissionReport.ScopeAllAccess))
                    {
                        personnelPermissionReport.SomeConnectAccess = true;
                    }

                    personnelPermissionReport.SideBySideLogsAllAccess = personnel.SideBySideLogAllAccess;
                    if ((personnelPermissionReport.SideBySideLogsAllAccess))
                    {
                        personnelPermissionReport.SomeConnectAccess = true;
                    }

                    personnelPermissionReport.SocialDashboardSpecificAccess = personnel.SocialDashboardAccess;
                    personnelPermissionReport.SocialDashboardAllAccess = personnel.SocialDashboardAllAccess;
                    if ((personnelPermissionReport.SocialDashboardSpecificAccess) || (personnelPermissionReport.SocialDashboardAllAccess))
                    {
                        personnelPermissionReport.SomeConnectAccess = true;
                    }

                    personnelPermissionReport.SocialMediaAccountsAllAccess = personnel.SocialMediaHandleAllAccess;
                    if ((personnelPermissionReport.SocialMediaAccountsSpecificAccess) || (personnelPermissionReport.SocialMediaAccountsAllAccess))
                    {
                        personnelPermissionReport.SomeConnectAccess = true;
                    }

                    personnelPermissionReport.SongAveragingSpecificAccess = personnel.SongAveragingAccess;
                    personnelPermissionReport.SongAveragingAllAccess = personnel.SongAveragingAllAccess;
                    if ((personnelPermissionReport.SongAveragingSpecificAccess) || (personnelPermissionReport.SongAveragingAllAccess))
                    {
                        personnelPermissionReport.SomeConnectAccess = true;
                    }

                    personnelPermissionReport.SongHistoryAccess = personnel.SongHistoryAccess;
                    if ((personnelPermissionReport.SongHistoryAccess))
                    {
                        personnelPermissionReport.SomeConnectAccess = true;
                    }

                    personnelPermissionReport.SongRotationTrackerSpecificAccess = personnel.SongRotationTrackerAccess;
                    personnelPermissionReport.SongRotationTrackerAllAccess = personnel.SongRotationTrackerAllAccess;
                    if ((personnelPermissionReport.SongRotationTrackerSpecificAccess) || (personnelPermissionReport.SongRotationTrackerAllAccess))
                    {
                        personnelPermissionReport.SomeConnectAccess = true;
                    }

                    personnelPermissionReport.SongsToBeAddedSurvyeRequest = personnel.SongsToBeAddedSurveyRequestAccess;
                    if ((personnelPermissionReport.SongsToBeAddedSurvyeRequest))
                    {
                        personnelPermissionReport.SomeConnectAccess = true;
                    }

                    personnelPermissionReport.SpinsToExcelAllAccess = personnel.SpinsToExcelAccess;
                    if ((personnelPermissionReport.SpinsToExcelAllAccess))
                    {
                        personnelPermissionReport.SomeConnectAccess = true;
                    }

                    personnelPermissionReport.StationReviewSpecificAccess = personnel.StationReviewAccess;
                    personnelPermissionReport.StationReviewAllAccess = personnel.StationReviewAllAccess;
                    if ((personnelPermissionReport.StationReviewSpecificAccess) || (personnelPermissionReport.StationReviewAllAccess))
                    {
                        personnelPermissionReport.SomeConnectAccess = true;
                    }

                    personnelPermissionReport.StrategicActionPlansSpecificAccess = personnel.ActionPlanAccess;
                    personnelPermissionReport.StrategicActionPlansAllAccess = personnel.ActionPlanAllAccess;
                    if ((personnelPermissionReport.StrategicActionPlansSpecificAccess) || (personnelPermissionReport.StrategicActionPlansAllAccess))
                    {
                        personnelPermissionReport.SomeConnectAccess = true;
                    }

                    personnelPermissionReport.TallyDataPullAccess = false ;
                    personnelPermissionReport.TallyDataPullAllAccess = personnel.iHeartTrendsCustomReportsAllAccess;
                    personnelPermissionReport.TallyAdminAccess = false;
                    if ((personnelPermissionReport.TallyDataPullAccess) || (personnelPermissionReport.TallyDataPullAllAccess) || (personnelPermissionReport.TallyAdminAccess))
                    {
                        personnelPermissionReport.SomeConnectAccess = true;
                    }   

                    personnelPermissionReport.TritonDigitalListeningSpecificAccess = personnel.TritonDigitalListeningAccess;
                    personnelPermissionReport.TritonDigitalListeningAllAccess = personnel.TritonDigitalListeningAllAccess;
                    personnelPermissionReport.TritonDigitalListeningYoYAccess = personnel.TritonDigitalListeningYOYAllAccess;
                    if ((personnelPermissionReport.TritonDigitalListeningSpecificAccess) || (personnelPermissionReport.TritonDigitalListeningAllAccess) || (personnelPermissionReport.TritonDigitalListeningYoYAccess))
                    {
                        personnelPermissionReport.SomeConnectAccess = true;
                    }

                }

                for (int pesonnelPermissionConter = 0; pesonnelPermissionConter < personnelPermissionReportList.Length; pesonnelPermissionConter++)
                {
                    CMM.ConnectPermissionReport personnelPermissionReport = personnelPermissionReportList[pesonnelPermissionConter];

                    //now combine it with the master list
                    Array.Resize(ref connectPermissionReportList, connectPermissionReportList.Length + 1);
                    completeReportCounter++;
                    connectPermissionReportList[completeReportCounter] = personnelPermissionReport;
                }
            }

            //get a list of all job titles
            CMM.JobTitle[] jobTitleList = CMM.JobTitle.List();

            CMM.Market[] marketList = CMM.Market.List();

            CMM.Format[] formatList = CMM.Format.List();

            for (int completeCounter = 0; completeCounter < connectPermissionReportList.Length; completeCounter++)
            {
                CMM.ConnectPermissionReport completePermission = connectPermissionReportList[completeCounter];

                if (completePermission.JobTitleID > 0)
                {
                    CMM.JobTitle jobTitle = CMM.JobTitle.Find(jobTitleList, completePermission.JobTitleID);
                    completePermission.JobTitleName = jobTitle.JobTitleName;
                }

                if (completePermission.MarketID > 0 )
                {
                    CMM.Market cmmMarket = CMM.Market.Find(marketList, completePermission.MarketID);
                    completePermission.MarketName = cmmMarket.MarketName;
                }

                if (completePermission.FormatID > 0)
                {
                    CMM.Format cmmFormat = CMM.Format.Find(formatList, completePermission.FormatID);
                    completePermission.FormatName = cmmFormat.FormatName;
                }

                if ((completePermission.StationID > 0) && (string.IsNullOrEmpty(completePermission.StationName)))
                {
                    CMM.Station cmmStation = new CMM.Station(completePermission.StationID);
                    completePermission.StationName = cmmStation.StationName;

                    CMM.Market tempMarket = Market.Find(marketList, cmmStation.MarketID);
                    CMM.Format tempFormat = Format.Find(formatList, cmmStation.FormatID);

                    completePermission.MarketName = tempMarket.MarketName + "(by Station)";
                    completePermission.FormatName = tempFormat.FormatName + "(by Station)";

                    for (int counter2 = 0; counter2 < connectPermissionReportList.Length; counter2++)
                    {
                        CMM.ConnectPermissionReport completePermission2 = connectPermissionReportList[counter2];

                        if ((completePermission2.StationID > 0) && (string.IsNullOrEmpty(completePermission2.StationName)))
                        {
                            if (completePermission2.StationID == completePermission.StationID)
                            {
                                completePermission2.StationName = cmmStation.StationName;
                                completePermission2.MarketName = tempMarket.MarketName + "(by Station)";
                                completePermission2.FormatName = tempFormat.FormatName + "(by Station)";
                            }
                        }
                    }

                }

            }

            CMM.CMMExcel cmmExcel = ConnectPermissionReport.Excel.GenerateExcelFile(connectPermissionReportList);

            //now send out the email
            int personnelID = Functions.IntranetUserID();
            CMM.Personnel emailPersonnel = new Personnel(personnelID);
            CMM.Email cmmEmail = new Email(Email.INTRANET, 274);
            cmmEmail.To = emailPersonnel.Email;
            if (cmmExcel.ProcessSuccess)
            {
                cmmEmail.Message = Functions.cmm_replace(cmmEmail.Message, "[MESSAGE]", "File is attached<br><br>Enjoy!");
                cmmEmail.AttachmentLocation = cmmExcel.SaveFileName;
            }
            else
            {
                cmmEmail.Message = Functions.cmm_replace(cmmEmail.Message, "[MESSAGE]", "There was a problem in creating file");
            }
            cmmEmail.Send();
        }
        /************************************************************************************************/
        /* Excel Process
        /************************************************************************************************/
        public class Excel
        {
            public static CMM.CMMExcel GenerateExcelFile(ConnectPermissionReport[] reportList)
            {
                int rowIndex = -1;
                int columnIndex = 0;
                int maxColumnIndex = 0;

                int personnelID = Functions.IntranetUserID();

                string folderPath = Globals.TemporaryProcessingPath();
                string completePath = folderPath + "\\Connect_Activity_Report_" + Functions.DateTimeStamp() + ".xlsx";

                //create the reference to the file
                CMM.CMMExcel cmmExcelFile = new CMM.CMMExcel(completePath, false, 1);
                cmmExcelFile.UpdateTabName("The List");
                cmmExcelFile.FreezePane(1,2);
                cmmExcelFile.SetZoom(80);
                cmmExcelFile.CreateStyle("ALTERNATE_ROW_ODD", 0, true);
                cmmExcelFile.CreateStyle("ALTERNATE_ROW_EVEN", 0, true);


                try
                {
                    /******************************************************************************************/
                    /*******    HEADER                                                                  *******/
                    /******************************************************************************************/
                    #region
                    columnIndex = -1;
                    rowIndex = -1;

                    rowIndex = 0;
                    columnIndex++;
                    cmmExcelFile.WriteCellHeader(rowIndex, columnIndex, "ID", "ID");

                    columnIndex++;
                    cmmExcelFile.WriteCellHeader(rowIndex, columnIndex, "Name", "Name");

                    columnIndex++;
                    cmmExcelFile.WriteCellHeader(rowIndex, columnIndex, "Email", "Email");

                    columnIndex++;
                    cmmExcelFile.WriteCellHeader(rowIndex, columnIndex, "Last\nConnect\nActivity", "Date");

                    columnIndex++;
                    cmmExcelFile.WriteCellHeader(rowIndex, columnIndex, "CMM\nEmployee", "bool");

                    columnIndex++;
                    cmmExcelFile.WriteCellHeader(rowIndex, columnIndex, "Global\nAccess", "bool");

                    columnIndex++;
                    cmmExcelFile.WriteCellHeader(rowIndex, columnIndex, "All Data\nAccess", "bool");

                    columnIndex++;
                    cmmExcelFile.WriteCellHeader(rowIndex, columnIndex, "Connect\nAccess", "bool");

                    columnIndex++;
                    cmmExcelFile.WriteCellHeader(rowIndex, columnIndex, "Job\nTitle", "Email");

                    columnIndex++;
                    cmmExcelFile.WriteCellHeader(rowIndex, columnIndex, "Station", "station");

                    columnIndex++;
                    cmmExcelFile.WriteCellHeader(rowIndex, columnIndex, "Format", "format");

                    columnIndex++;
                    cmmExcelFile.WriteCellHeader(rowIndex, columnIndex, "Market", "market");

                    columnIndex++;
                    cmmExcelFile.WriteCellHeader(rowIndex, columnIndex, "Job\nTitle\nRecord", "bool");

                    columnIndex++;
                    cmmExcelFile.WriteCellHeader(rowIndex, columnIndex, "Permissions\nRecord", "bool");


                    columnIndex++;
                    cmmExcelFile.WriteCellHeader(rowIndex, columnIndex, "Airplay\nLog\nAll Access", "bool");

                    columnIndex++;
                    cmmExcelFile.WriteCellHeader(rowIndex, columnIndex, "Arch\nXRay\nAccess", "bool");
                    columnIndex++;
                    cmmExcelFile.WriteCellHeader(rowIndex, columnIndex, "Arch\nXRay\nAll Access", "bool");
                    columnIndex++;
                    cmmExcelFile.WriteCellHeader(rowIndex, columnIndex, "Arch\nXRay\nWeekly Email", "bool");

                    columnIndex++;
                    cmmExcelFile.WriteCellHeader(rowIndex, columnIndex, "Artist\nTesting\nAll Access", "bool");

                    columnIndex++;
                    cmmExcelFile.WriteCellHeader(rowIndex, columnIndex, "BIN Meter\nReport\nAll Access", "bool");

                    columnIndex++;
                    cmmExcelFile.WriteCellHeader(rowIndex, columnIndex, "Callout\nCalendars\nAccess", "bool");
                    columnIndex++;
                    cmmExcelFile.WriteCellHeader(rowIndex, columnIndex, "Callout\nCalendars\nAll Access", "bool");


                    columnIndex++;
                    cmmExcelFile.WriteCellHeader(rowIndex, columnIndex, "Callout\nMontage Hist\nAccess", "bool");
                    columnIndex++;
                    cmmExcelFile.WriteCellHeader(rowIndex, columnIndex, "Callout\nMontage Hist\nAll Access", "bool");

                    columnIndex++;
                    cmmExcelFile.WriteCellHeader(rowIndex, columnIndex, "Callout\nScreen Hist\nAccess", "bool");
                    columnIndex++;
                    cmmExcelFile.WriteCellHeader(rowIndex, columnIndex, "Callout\nScreen Hist\nAll Access", "bool");

                    columnIndex++;
                    cmmExcelFile.WriteCellHeader(rowIndex, columnIndex, "Montage\nAlert\nEmail", "bool");

                    columnIndex++;
                    cmmExcelFile.WriteCellHeader(rowIndex, columnIndex, "Consolidated\nReport\nAccess", "bool");
                    columnIndex++;
                    cmmExcelFile.WriteCellHeader(rowIndex, columnIndex, "Consolidated\nReport\nAllAccess", "bool");

                    columnIndex++;
                    cmmExcelFile.WriteCellHeader(rowIndex, columnIndex, "Cume\nDensity Report\nAccess", "bool");
                    columnIndex++;
                    cmmExcelFile.WriteCellHeader(rowIndex, columnIndex, "Cume\nDensity Report\nAll Access", "bool");
                    columnIndex++;
                    cmmExcelFile.WriteCellHeader(rowIndex, columnIndex, "Cume\nDensity Report\nEmail", "bool");

                    columnIndex++;
                    cmmExcelFile.WriteCellHeader(rowIndex, columnIndex, "Demo Daypart\nReport\nAccess", "bool");
                    columnIndex++;
                    cmmExcelFile.WriteCellHeader(rowIndex, columnIndex, "Demo Daypart\nReport\nAll Access", "bool");
                    columnIndex++;
                    cmmExcelFile.WriteCellHeader(rowIndex, columnIndex, "Demo Daypart\nReport\nEmail (Multi)", "bool");
                    columnIndex++;
                    cmmExcelFile.WriteCellHeader(rowIndex, columnIndex, "Demo Daypart\nReport\nEmail (Single)", "bool");

                    columnIndex++;
                    cmmExcelFile.WriteCellHeader(rowIndex, columnIndex, "Exposure\nReport\nAccess", "bool");
                    columnIndex++;
                    cmmExcelFile.WriteCellHeader(rowIndex, columnIndex, "Exposure\nReport\nAll Access", "bool");

                    columnIndex++;
                    cmmExcelFile.WriteCellHeader(rowIndex, columnIndex, "Exposure\nReport Web\nAccess", "bool");
                    columnIndex++;
                    cmmExcelFile.WriteCellHeader(rowIndex, columnIndex, "Exposure\nReport Web\nAll Access", "bool");
                    columnIndex++;
                    cmmExcelFile.WriteCellHeader(rowIndex, columnIndex, "Exposure\nReport Web\nEmail", "bool");

                    columnIndex++;
                    cmmExcelFile.WriteCellHeader(rowIndex, columnIndex, "GSelector\nAccess", "bool");
                    columnIndex++;
                    cmmExcelFile.WriteCellHeader(rowIndex, columnIndex, "GSelector\nAll Access", "bool");
                    columnIndex++;
                    cmmExcelFile.WriteCellHeader(rowIndex, columnIndex, "GSelector\nDeveloper\nAccess", "bool");

                    columnIndex++;
                    cmmExcelFile.WriteCellHeader(rowIndex, columnIndex, "GSelector\nTicket\nAccess", "bool");
                    columnIndex++;
                    cmmExcelFile.WriteCellHeader(rowIndex, columnIndex, "GSelector\nTicket\nAll Access", "bool");
                    columnIndex++;
                    cmmExcelFile.WriteCellHeader(rowIndex, columnIndex, "GSelector\nTicket\nAdmin Access", "bool");
                    columnIndex++;
                    cmmExcelFile.WriteCellHeader(rowIndex, columnIndex, "GSelector\nTicket\nOpt Out Emails", "bool");
                    columnIndex++;
                    cmmExcelFile.WriteCellHeader(rowIndex, columnIndex, "GSelector\nTicket\nFull Report", "bool");

                    columnIndex++;
                    cmmExcelFile.WriteCellHeader(rowIndex, columnIndex, "IAC\nMashup\nAll Access", "bool");

                    columnIndex++;
                    cmmExcelFile.WriteCellHeader(rowIndex, columnIndex, "IAC\nReport\nAll Access", "bool");

                    columnIndex++;
                    cmmExcelFile.WriteCellHeader(rowIndex, columnIndex, "iHeart Trend\nReport\nAdmin Access", "bool");
                    columnIndex++;
                    cmmExcelFile.WriteCellHeader(rowIndex, columnIndex, "iHeart Trend\nReport\nAccess", "bool");
                    columnIndex++;
                    cmmExcelFile.WriteCellHeader(rowIndex, columnIndex, "iHeart Trend\nReport\nAll Access", "bool");
                    columnIndex++;
                
                    cmmExcelFile.WriteCellHeader(rowIndex, columnIndex, "iHeart Trend\nEmail\nBy Group", "bool");
                    columnIndex++;
                    cmmExcelFile.WriteCellHeader(rowIndex, columnIndex, "iHeart Trend\nEmail\nWeekly", "bool");

                    columnIndex++;
                    cmmExcelFile.WriteCellHeader(rowIndex, columnIndex, "Kicks And\nKicks\nAccess", "bool");
                    columnIndex++;
                    cmmExcelFile.WriteCellHeader(rowIndex, columnIndex, "Kicks And\nKicks\nAll Access", "bool");

                    columnIndex++;
                    cmmExcelFile.WriteCellHeader(rowIndex, columnIndex, "Label Song\nHistory\nAll Access", "bool");

                    columnIndex++;
                    cmmExcelFile.WriteCellHeader(rowIndex, columnIndex, "Mkt Highlight\nReport\nAccess", "bool");
                    columnIndex++;
                    cmmExcelFile.WriteCellHeader(rowIndex, columnIndex, "Mkt Highlight\nReport\nAll Access", "bool");

                    columnIndex++;
                    cmmExcelFile.WriteCellHeader(rowIndex, columnIndex, "Marketing Promotions\nSurvey\nRequest", "bool");

                    columnIndex++;
                    cmmExcelFile.WriteCellHeader(rowIndex, columnIndex, "Mediabase\nSong Info\nAccess", "bool");

                    columnIndex++;
                    cmmExcelFile.WriteCellHeader(rowIndex, columnIndex, "Media Monitor\nReport\nAccess", "bool");
                    columnIndex++;
                    cmmExcelFile.WriteCellHeader(rowIndex, columnIndex, "Media Monitor\nReport\nAll Access", "bool");
                    columnIndex++;
                    cmmExcelFile.WriteCellHeader(rowIndex, columnIndex, "Media Monitor\nWeekly\nEmail", "bool");
                    columnIndex++;
                    cmmExcelFile.WriteCellHeader(rowIndex, columnIndex, "Media Monitor\nSummary\nEmail", "bool");

                    columnIndex++;
                    cmmExcelFile.WriteCellHeader(rowIndex, columnIndex, "Music Lab\nPre-Testing\nAccess", "bool");
                    columnIndex++;
                    cmmExcelFile.WriteCellHeader(rowIndex, columnIndex, "Music lab\nPre-Testing\nAll Access", "bool");

                    columnIndex++;
                    cmmExcelFile.WriteCellHeader(rowIndex, columnIndex, "My Station\nAccess", "bool");
                    columnIndex++;
                    cmmExcelFile.WriteCellHeader(rowIndex, columnIndex, "My Station\nAll Access", "bool");

                    columnIndex++;
                    cmmExcelFile.WriteCellHeader(rowIndex, columnIndex, "New Hook\nApproval\nAll Access", "bool");
                    columnIndex++;
                    cmmExcelFile.WriteCellHeader(rowIndex, columnIndex, "New Hook\nApproval\nEmail", "bool");

                    columnIndex++;
                    cmmExcelFile.WriteCellHeader(rowIndex, columnIndex, "Nielsen\nCPR-Insight\nAccess", "bool");
                    columnIndex++;
                    cmmExcelFile.WriteCellHeader(rowIndex, columnIndex, "Nielsen\nCPR-Insight\nAll Access", "bool");

                    columnIndex++;
                    cmmExcelFile.WriteCellHeader(rowIndex, columnIndex, "Nielsen Early\nPredictor\nAccess", "bool");
                    columnIndex++;
                    cmmExcelFile.WriteCellHeader(rowIndex, columnIndex, "Nielsen Early\nPredictor\nAll Access", "bool");
                    columnIndex++;
                    cmmExcelFile.WriteCellHeader(rowIndex, columnIndex, "Nielsen Early\nPredictor\nWeekly\nEmail", "bool");

                    columnIndex++;
                    cmmExcelFile.WriteCellHeader(rowIndex, columnIndex, "Nielsen Summary\nReport\nAccess", "bool");
                    columnIndex++;
                    cmmExcelFile.WriteCellHeader(rowIndex, columnIndex, "Nielsen Summary\nReport\nAll Access", "bool");

                    columnIndex++;
                    cmmExcelFile.WriteCellHeader(rowIndex, columnIndex, "Push\nConsolidated\nAccess", "bool");
                    columnIndex++;
                    cmmExcelFile.WriteCellHeader(rowIndex, columnIndex, "Push\nConsolidated\nAll Access", "bool");

                    columnIndex++;
                    cmmExcelFile.WriteCellHeader(rowIndex, columnIndex, "QH Chart\nBuilder\nAccess", "bool");
                    columnIndex++;
                    cmmExcelFile.WriteCellHeader(rowIndex, columnIndex, "QH Chart\nBuilder\nAll Access", "bool");

                    columnIndex++;
                    cmmExcelFile.WriteCellHeader(rowIndex, columnIndex, "Ratings\nReport Builder\nAccess", "bool");
                    columnIndex++;
                    cmmExcelFile.WriteCellHeader(rowIndex, columnIndex, "Ratings\nReport Builder\nAll Access", "bool");

                    columnIndex++;
                    cmmExcelFile.WriteCellHeader(rowIndex, columnIndex, "Reach & Freq\nReport\nAccess", "bool");
                    columnIndex++;
                    cmmExcelFile.WriteCellHeader(rowIndex, columnIndex, "Reach & Freq\nReport\nAll Access", "bool");
                    columnIndex++;
                    cmmExcelFile.WriteCellHeader(rowIndex, columnIndex, "Reach & Freq\nReport\nEmail", "bool");

                    columnIndex++;
                    cmmExcelFile.WriteCellHeader(rowIndex, columnIndex, "Research\nMashup\nAll Access", "bool");

                    columnIndex++;
                    cmmExcelFile.WriteCellHeader(rowIndex, columnIndex, "Research\nPlanner\nAccess", "bool");

                    columnIndex++;
                    cmmExcelFile.WriteCellHeader(rowIndex, columnIndex, "Scope\nAll Access", "bool");

                    columnIndex++;
                    cmmExcelFile.WriteCellHeader(rowIndex, columnIndex, "Side By Side\nLog\nAll Access", "bool");

                    columnIndex++;
                    cmmExcelFile.WriteCellHeader(rowIndex, columnIndex, "Social\nDashboard\nAccess", "bool");
                    columnIndex++;
                    cmmExcelFile.WriteCellHeader(rowIndex, columnIndex, "Social\nDashboard\nAll Access", "bool");

                    columnIndex++;
                    cmmExcelFile.WriteCellHeader(rowIndex, columnIndex, "Social Media\nAccounts\nAccess", "bool");
                    columnIndex++;
                    cmmExcelFile.WriteCellHeader(rowIndex, columnIndex, "Social Media\nAccounts\nAll Access", "bool");

                    columnIndex++;
                    cmmExcelFile.WriteCellHeader(rowIndex, columnIndex, "Song\nAveraging\nAccess", "bool");
                    columnIndex++;
                    cmmExcelFile.WriteCellHeader(rowIndex, columnIndex, "Song\nAveraging\nAll Access", "bool");
                    
                    columnIndex++;
                    cmmExcelFile.WriteCellHeader(rowIndex, columnIndex, "Song\nHistory\nAll Access", "bool");

                    columnIndex++;
                    cmmExcelFile.WriteCellHeader(rowIndex, columnIndex, "Song Rotation\nTracker\nAccess", "bool");
                    columnIndex++;
                    cmmExcelFile.WriteCellHeader(rowIndex, columnIndex, "Song Rotation\nTracker\nAll Access", "bool");

                    columnIndex++;
                    cmmExcelFile.WriteCellHeader(rowIndex, columnIndex, "Songs To Be\nAdded\nSurvey", "bool");

                    columnIndex++;
                    cmmExcelFile.WriteCellHeader(rowIndex, columnIndex, "Spins\nTo Excel\nAccess", "bool");

                    columnIndex++;
                    cmmExcelFile.WriteCellHeader(rowIndex, columnIndex, "Station\nReview\nAccess", "bool");
                    columnIndex++;
                    cmmExcelFile.WriteCellHeader(rowIndex, columnIndex, "Station\nReview\nAll Access", "bool");

                    columnIndex++;
                    cmmExcelFile.WriteCellHeader(rowIndex, columnIndex, "Strategic\nAction Plan\nAccess", "bool");
                    columnIndex++;
                    cmmExcelFile.WriteCellHeader(rowIndex, columnIndex, "Strategic\nAction Plan\nAll Access", "bool");

                    columnIndex++;
                    cmmExcelFile.WriteCellHeader(rowIndex, columnIndex, "Tally\nReport\nAccess", "bool");
                    columnIndex++;
                    cmmExcelFile.WriteCellHeader(rowIndex, columnIndex, "Tally\nReport\nAll Access", "bool");
                    columnIndex++;
                    cmmExcelFile.WriteCellHeader(rowIndex, columnIndex, "Tally\nReport\nAdmin", "bool");

                    columnIndex++;
                    cmmExcelFile.WriteCellHeader(rowIndex, columnIndex, "Triton Digital\nListening\nAccess", "bool");
                    columnIndex++;
                    cmmExcelFile.WriteCellHeader(rowIndex, columnIndex, "Triton Digital\nListening\nAll Access", "bool");
                    columnIndex++;
                    cmmExcelFile.WriteCellHeader(rowIndex, columnIndex, "Triton Digital\nListening\nYoY Access", "bool");

                    columnIndex++;
                    cmmExcelFile.WriteCellHeader(rowIndex, columnIndex, "VoiceTracker\nReport\nAccess", "bool");
                    columnIndex++;
                    cmmExcelFile.WriteCellHeader(rowIndex, columnIndex, "VoiceTracker\nReport\nAll Access", "bool");

                    maxColumnIndex = columnIndex;
                    maxColumnIndex++; //add one more for the length
                                      
                  
                    #endregion


                    /**********************************************************/
                    /*******    Records                 *******/
                    /**********************************************************/
                    for (int recordCounter = 0; recordCounter < reportList.Length; recordCounter++)
                    {
                        CMM.ConnectPermissionReport record = reportList[recordCounter];
                        string writeStyleName = "";

                        //reset values
                        rowIndex++;
                        columnIndex = -1;

                        columnIndex++;
                        string hyperLink = "https://intranet.criticalmassmedia.com/personnel/personnel-home.aspx?PersonnelID=" + record.PersonnelID;
                        cmmExcelFile.WriteCellDataHyperLink(rowIndex, columnIndex, hyperLink, record.PersonnelID.ToString(), writeStyleName);
                        cmmExcelFile.SetCellWidth(rowIndex, columnIndex, 70);

                        columnIndex++;
                        cmmExcelFile.WriteCellData(rowIndex, columnIndex, record.PersonnelName,"", writeStyleName);
                        cmmExcelFile.SetCellWidth(rowIndex, columnIndex, 250);

                        columnIndex++;
                        cmmExcelFile.WriteCellData(rowIndex, columnIndex, record.PersonnelEmail, "", writeStyleName);
                        cmmExcelFile.SetCellWidth(rowIndex, columnIndex, 330);

                        columnIndex++;
                        cmmExcelFile.WriteCellData(rowIndex, columnIndex, record.LastConnectLogin, "date", writeStyleName);
                        cmmExcelFile.SetCellWidth(rowIndex, columnIndex, 200);

                        columnIndex++;
                        cmmExcelFile.WriteCellData(rowIndex, columnIndex, Functions.CBoolToText(record.CMMEmployee), "center", writeStyleName);
                        cmmExcelFile.SetCellWidth(rowIndex, columnIndex, 125);

                        columnIndex++;
                        cmmExcelFile.WriteCellData(rowIndex, columnIndex, Functions.CBoolToText(record.GlobalAccess), "center", writeStyleName);
                        cmmExcelFile.SetCellWidth(rowIndex, columnIndex, 125);

                        columnIndex++;
                        cmmExcelFile.WriteCellData(rowIndex, columnIndex, Functions.CBoolToText(record.AllDataAccess), "center", writeStyleName);
                        cmmExcelFile.SetCellWidth(rowIndex, columnIndex, 125);

                        columnIndex++;
                        cmmExcelFile.WriteCellData(rowIndex, columnIndex, Functions.CBoolToText(record.SomeConnectAccess), "center", writeStyleName);
                        cmmExcelFile.SetCellWidth(rowIndex, columnIndex, 125);

                        columnIndex++;
                        cmmExcelFile.WriteCellData(rowIndex, columnIndex, record.JobTitleName, writeStyleName);
                        cmmExcelFile.SetCellWidth(rowIndex, columnIndex, 275);

                        columnIndex++;
                        cmmExcelFile.WriteCellData(rowIndex, columnIndex, record.StationName, writeStyleName);
                        cmmExcelFile.SetCellWidth(rowIndex, columnIndex, 125);
                        cmmExcelFile.CellAlignment(rowIndex, columnIndex, "center");

                        columnIndex++;
                        cmmExcelFile.WriteCellData(rowIndex, columnIndex, record.FormatName, writeStyleName);
                        cmmExcelFile.SetCellWidth(rowIndex, columnIndex, 325);

                        columnIndex++;
                        cmmExcelFile.WriteCellData(rowIndex, columnIndex, record.MarketName, writeStyleName);
                        cmmExcelFile.SetCellWidth(rowIndex, columnIndex, 275);

                        columnIndex++;
                        cmmExcelFile.WriteCellData(rowIndex, columnIndex, Functions.CBoolToText(record.JobTitleRecord), "center", writeStyleName);
                        cmmExcelFile.SetCellWidth(rowIndex, columnIndex, 125);

                        columnIndex++;
                        cmmExcelFile.WriteCellData(rowIndex, columnIndex, Functions.CBoolToText(record.PermissionRecord), "center", writeStyleName);
                        cmmExcelFile.SetCellWidth(rowIndex, columnIndex, 125);

                        columnIndex++;
                        cmmExcelFile.WriteCellData(rowIndex, columnIndex, Functions.CBoolToText(record.AirplayLogAllAccess), "center", writeStyleName);
                        cmmExcelFile.SetCellWidth(rowIndex, columnIndex, 150);

                        columnIndex++;
                        cmmExcelFile.WriteCellData(rowIndex, columnIndex, Functions.CBoolToText(record.ArchitectureXRaySpecificAccess), "center", writeStyleName);
                        cmmExcelFile.SetCellWidth(rowIndex, columnIndex, 150);
                        columnIndex++;
                        cmmExcelFile.WriteCellData(rowIndex, columnIndex, Functions.CBoolToText(record.ArchitectureXRayAllAccess), "center", writeStyleName);
                        cmmExcelFile.SetCellWidth(rowIndex, columnIndex, 150);
                        columnIndex++;
                        cmmExcelFile.WriteCellData(rowIndex, columnIndex, Functions.CBoolToText(record.ArchitextureXRayWeeklyEmail), "center", writeStyleName);
                        cmmExcelFile.SetCellWidth(rowIndex, columnIndex, 150);

                        columnIndex++;
                        cmmExcelFile.WriteCellData(rowIndex, columnIndex, Functions.CBoolToText(record.ArtistTestingAllAccess), "center", writeStyleName);
                        cmmExcelFile.SetCellWidth(rowIndex, columnIndex, 150);

                        columnIndex++;
                        cmmExcelFile.WriteCellData(rowIndex, columnIndex, Functions.CBoolToText(record.BINMeterDataReportAllAccess), "center", writeStyleName);
                        cmmExcelFile.SetCellWidth(rowIndex, columnIndex, 150);

                        columnIndex++;
                        cmmExcelFile.WriteCellData(rowIndex, columnIndex, Functions.CBoolToText(record.CalloutCalendarsSpecificAccess), "center", writeStyleName);
                        cmmExcelFile.SetCellWidth(rowIndex, columnIndex, 150);
                        columnIndex++;
                        cmmExcelFile.WriteCellData(rowIndex, columnIndex, Functions.CBoolToText(record.CalloutCalendarsAllAccess), "center", writeStyleName);
                        cmmExcelFile.SetCellWidth(rowIndex, columnIndex, 150);


                        columnIndex++;
                        cmmExcelFile.WriteCellData(rowIndex, columnIndex, Functions.CBoolToText(record.CalloutMontageHistorySpecificAccess), "center", writeStyleName);
                        cmmExcelFile.SetCellWidth(rowIndex, columnIndex, 150);
                        columnIndex++;
                        cmmExcelFile.WriteCellData(rowIndex, columnIndex, Functions.CBoolToText(record.CalloutMontageHistoryAllAccess), "center", writeStyleName);
                        cmmExcelFile.SetCellWidth(rowIndex, columnIndex, 150);

                        columnIndex++;
                        cmmExcelFile.WriteCellData(rowIndex, columnIndex, Functions.CBoolToText(record.CalloutScreenHistorySpecificAccess), "center", writeStyleName);
                        cmmExcelFile.SetCellWidth(rowIndex, columnIndex, 150);
                        columnIndex++;
                        cmmExcelFile.WriteCellData(rowIndex, columnIndex, Functions.CBoolToText(record.CalloutScreenHistoryAllAccess), "center", writeStyleName);
                        cmmExcelFile.SetCellWidth(rowIndex, columnIndex, 150);

                        columnIndex++;
                        cmmExcelFile.WriteCellData(rowIndex, columnIndex, Functions.CBoolToText(record.MontageAlertEmail), "center", writeStyleName);
                        cmmExcelFile.SetCellWidth(rowIndex, columnIndex, 150);

                        columnIndex++;
                        cmmExcelFile.WriteCellData(rowIndex, columnIndex, Functions.CBoolToText(record.ConsolidatedReportSpecificAccess), "center", writeStyleName);
                        cmmExcelFile.SetCellWidth(rowIndex, columnIndex, 150);
                        columnIndex++;
                        cmmExcelFile.WriteCellData(rowIndex, columnIndex, Functions.CBoolToText(record.ConsolidatedReportAllAccess), "center", writeStyleName);
                        cmmExcelFile.SetCellWidth(rowIndex, columnIndex, 150);

                        columnIndex++;
                        cmmExcelFile.WriteCellData(rowIndex, columnIndex, Functions.CBoolToText(record.CumeDensityReportSpecificAccess), "center", writeStyleName);
                        cmmExcelFile.SetCellWidth(rowIndex, columnIndex, 150);
                        columnIndex++;
                        cmmExcelFile.WriteCellData(rowIndex, columnIndex, Functions.CBoolToText(record.CumeDensityReportAllAccess), "center", writeStyleName);
                        cmmExcelFile.SetCellWidth(rowIndex, columnIndex, 150);
                        columnIndex++;
                        cmmExcelFile.WriteCellData(rowIndex, columnIndex, Functions.CBoolToText(record.CumeDensityReportEmail), "center", writeStyleName);
                        cmmExcelFile.SetCellWidth(rowIndex, columnIndex, 150);

                        columnIndex++;
                        cmmExcelFile.WriteCellData(rowIndex, columnIndex, Functions.CBoolToText(record.DemoDayPartReportSpecificAccess), "center", writeStyleName);
                        cmmExcelFile.SetCellWidth(rowIndex, columnIndex, 150);
                        columnIndex++;
                        cmmExcelFile.WriteCellData(rowIndex, columnIndex, Functions.CBoolToText(record.DemoDayPartReportAllAccess), "center", writeStyleName);
                        cmmExcelFile.SetCellWidth(rowIndex, columnIndex, 150);
                        columnIndex++;
                        cmmExcelFile.WriteCellData(rowIndex, columnIndex, Functions.CBoolToText(record.DemoDayPartReportSendEmailMulti), "center", writeStyleName);
                        cmmExcelFile.SetCellWidth(rowIndex, columnIndex, 150);
                        columnIndex++;
                        cmmExcelFile.WriteCellData(rowIndex, columnIndex, Functions.CBoolToText(record.DemoDayPartReportSendEmailSingle), "center", writeStyleName);
                        cmmExcelFile.SetCellWidth(rowIndex, columnIndex, 150);

                        columnIndex++;
                        cmmExcelFile.WriteCellData(rowIndex, columnIndex, Functions.CBoolToText(record.ExposureReportSpecificAccess), "center", writeStyleName);
                        cmmExcelFile.SetCellWidth(rowIndex, columnIndex, 150);
                        columnIndex++;
                        cmmExcelFile.WriteCellData(rowIndex, columnIndex, Functions.CBoolToText(record.ExposurereportAllAccess), "center", writeStyleName);
                        cmmExcelFile.SetCellWidth(rowIndex, columnIndex, 150);

                        columnIndex++;
                        cmmExcelFile.WriteCellData(rowIndex, columnIndex, Functions.CBoolToText(record.ExposureReportWebSpecificAccess), "center", writeStyleName);
                        cmmExcelFile.SetCellWidth(rowIndex, columnIndex, 150);
                        columnIndex++;
                        cmmExcelFile.WriteCellData(rowIndex, columnIndex, Functions.CBoolToText(record.ExposurereportWebAllAccess), "center", writeStyleName);
                        cmmExcelFile.SetCellWidth(rowIndex, columnIndex, 150);
                        columnIndex++;
                        cmmExcelFile.WriteCellData(rowIndex, columnIndex, Functions.CBoolToText(record.ExposurereportWebSummaryEmail), "center", writeStyleName);
                        cmmExcelFile.SetCellWidth(rowIndex, columnIndex, 150);

                        columnIndex++;
                        cmmExcelFile.WriteCellData(rowIndex, columnIndex, Functions.CBoolToText(record.GSelectorSpecificAccess), "center", writeStyleName);
                        cmmExcelFile.SetCellWidth(rowIndex, columnIndex, 150);
                        columnIndex++;
                        cmmExcelFile.WriteCellData(rowIndex, columnIndex, Functions.CBoolToText(record.GSelectorAllAccess), "center", writeStyleName);
                        cmmExcelFile.SetCellWidth(rowIndex, columnIndex, 150);
                        columnIndex++;
                        cmmExcelFile.WriteCellData(rowIndex, columnIndex, Functions.CBoolToText(record.GSelectorDeveloperAccess), "center", writeStyleName);
                        cmmExcelFile.SetCellWidth(rowIndex, columnIndex, 150);


                        columnIndex++;
                        cmmExcelFile.WriteCellData(rowIndex, columnIndex, Functions.CBoolToText(record.GSelectorTicketSystemAccess), "center", writeStyleName);
                        cmmExcelFile.SetCellWidth(rowIndex, columnIndex, 150);
                        columnIndex++;
                        cmmExcelFile.WriteCellData(rowIndex, columnIndex, Functions.CBoolToText(record.GSelectorTicketSystemAllAccess), "center", writeStyleName);
                        cmmExcelFile.SetCellWidth(rowIndex, columnIndex, 150);
                        columnIndex++;
                        cmmExcelFile.WriteCellData(rowIndex, columnIndex, Functions.CBoolToText(record.GSelectorTicketSystemAdminAccess), "center", writeStyleName);
                        cmmExcelFile.SetCellWidth(rowIndex, columnIndex, 150);
                        columnIndex++;
                        cmmExcelFile.WriteCellData(rowIndex, columnIndex, Functions.CBoolToText(record.GSelectorTicketSystemOptOutOfWeeklyEmails), "center", writeStyleName);
                        cmmExcelFile.SetCellWidth(rowIndex, columnIndex, 150);
                        columnIndex++;
                        cmmExcelFile.WriteCellData(rowIndex, columnIndex, Functions.CBoolToText(record.GSelectorTicketSystemReceiveFullWeeklyReport), "center", writeStyleName);
                        cmmExcelFile.SetCellWidth(rowIndex, columnIndex, 150);

                        columnIndex++;
                        cmmExcelFile.WriteCellData(rowIndex, columnIndex, Functions.CBoolToText(record.IACMashupAllAccess), "center", writeStyleName);
                        cmmExcelFile.SetCellWidth(rowIndex, columnIndex, 150);


                        columnIndex++;
                        cmmExcelFile.WriteCellData(rowIndex, columnIndex, Functions.CBoolToText(record.IACReportAllAccess), "center", writeStyleName);
                        cmmExcelFile.SetCellWidth(rowIndex, columnIndex, 150);

                        columnIndex++;
                        //dion_delete cmmExcelFile.WriteCellData(rowIndex, columnIndex, Functions.CBoolToText(record.IHeartTrendReportAdminAccess), "center", writeStyleName);
                        //dion_delete cmmExcelFile.SetCellWidth(rowIndex, columnIndex, 150);
                        columnIndex++;
                        cmmExcelFile.WriteCellData(rowIndex, columnIndex, Functions.CBoolToText(record.IHeartTrendReportAccess), "center", writeStyleName);
                        cmmExcelFile.SetCellWidth(rowIndex, columnIndex, 150);
                        columnIndex++;
                        cmmExcelFile.WriteCellData(rowIndex, columnIndex, Functions.CBoolToText(record.IHeartTrendReportAllAccess), "center", writeStyleName);
                        cmmExcelFile.SetCellWidth(rowIndex, columnIndex, 150);
                        columnIndex++;
                        // dion_delete   cmmExcelFile.WriteCellData(rowIndex, columnIndex, Functions.CBoolToText(record.IHeartTrendReportEmailWhenAvailable), "center", writeStyleName);
                        //  cmmExcelFile.SetCellWidth(rowIndex, columnIndex, 150);
                        //columnIndex++;
                        //dion_delete  cmmExcelFile.WriteCellData(rowIndex, columnIndex, Functions.CBoolToText(record.IHeartTrendReportEmailByGroup), "center", writeStyleName);
                        //dion_delete cmmExcelFile.SetCellWidth(rowIndex, columnIndex, 150);
                        columnIndex++;
                       //dion_Delete cmmExcelFile.WriteCellData(rowIndex, columnIndex, Functions.CBoolToText(record.IHeartTrendReportEmailWeekly), "center", writeStyleName);
                        //dion_delete cmmExcelFile.SetCellWidth(rowIndex, columnIndex, 150);

                        columnIndex++;
                        cmmExcelFile.WriteCellData(rowIndex, columnIndex, Functions.CBoolToText(record.KicksAndKicksSpecificAccess), "center", writeStyleName);
                        cmmExcelFile.SetCellWidth(rowIndex, columnIndex, 150);
                        columnIndex++;
                        cmmExcelFile.WriteCellData(rowIndex, columnIndex, Functions.CBoolToText(record.KicksAndKicksAllAccess), "center", writeStyleName);
                        cmmExcelFile.SetCellWidth(rowIndex, columnIndex, 150);

                        columnIndex++;
                        cmmExcelFile.WriteCellData(rowIndex, columnIndex, Functions.CBoolToText(record.LabelSongHistoryAllAccess), "center", writeStyleName);
                        cmmExcelFile.SetCellWidth(rowIndex, columnIndex, 150);

                        columnIndex++;
                        cmmExcelFile.WriteCellData(rowIndex, columnIndex, Functions.CBoolToText(record.MarketHighlightReportAccess), "center", writeStyleName);
                        cmmExcelFile.SetCellWidth(rowIndex, columnIndex, 150);
                        columnIndex++;
                        cmmExcelFile.WriteCellData(rowIndex, columnIndex, Functions.CBoolToText(record.MarketHighlightReportAllAccess), "center", writeStyleName);
                        cmmExcelFile.SetCellWidth(rowIndex, columnIndex, 150);

                        columnIndex++;
                        cmmExcelFile.WriteCellData(rowIndex, columnIndex, Functions.CBoolToText(record.MarketingPromotionsSurveyRequest), "center", writeStyleName);
                        cmmExcelFile.SetCellWidth(rowIndex, columnIndex, 150);

                        columnIndex++;
                        cmmExcelFile.WriteCellData(rowIndex, columnIndex, Functions.CBoolToText(record.MediabaseSongInformationAllAccess), "center", writeStyleName);
                        cmmExcelFile.SetCellWidth(rowIndex, columnIndex, 150);

                        columnIndex++;
                        cmmExcelFile.WriteCellData(rowIndex, columnIndex, Functions.CBoolToText(record.MediaMonitorMeterReportSpecificAccess), "center", writeStyleName);
                        cmmExcelFile.SetCellWidth(rowIndex, columnIndex, 150);
                        columnIndex++;
                        cmmExcelFile.WriteCellData(rowIndex, columnIndex, Functions.CBoolToText(record.MediaMonitorMeterReportAllAccess), "center", writeStyleName);
                        cmmExcelFile.SetCellWidth(rowIndex, columnIndex, 150);
                        columnIndex++;
                        cmmExcelFile.WriteCellData(rowIndex, columnIndex, Functions.CBoolToText(record.MediaMonitorMeterReportWeeklyEmail), "center", writeStyleName);
                        cmmExcelFile.SetCellWidth(rowIndex, columnIndex, 150);
                        columnIndex++;
                        cmmExcelFile.WriteCellData(rowIndex, columnIndex, Functions.CBoolToText(record.MediaMonitorMeterReportSummaryEmail), "center", writeStyleName);
                        cmmExcelFile.SetCellWidth(rowIndex, columnIndex, 150);

                        columnIndex++;
                        cmmExcelFile.WriteCellData(rowIndex, columnIndex, Functions.CBoolToText(record.MusicLabPreTestingAccess), "center", writeStyleName);
                        cmmExcelFile.SetCellWidth(rowIndex, columnIndex, 150);
                        columnIndex++;
                        cmmExcelFile.WriteCellData(rowIndex, columnIndex, Functions.CBoolToText(record.MusicLabPreTestingAllAccess), "center", writeStyleName);
                        cmmExcelFile.SetCellWidth(rowIndex, columnIndex, 150);

                        columnIndex++;
                        cmmExcelFile.WriteCellData(rowIndex, columnIndex, Functions.CBoolToText(record.MyStationSpecificAccess), "center", writeStyleName);
                        cmmExcelFile.SetCellWidth(rowIndex, columnIndex, 150);
                        columnIndex++;
                        cmmExcelFile.WriteCellData(rowIndex, columnIndex, Functions.CBoolToText(record.MyStationAllAccess), "center", writeStyleName);
                        cmmExcelFile.SetCellWidth(rowIndex, columnIndex, 150);

                        columnIndex++;
                        cmmExcelFile.WriteCellData(rowIndex, columnIndex, Functions.CBoolToText(record.NewHookApprovalAllAccess), "center", writeStyleName);
                        cmmExcelFile.SetCellWidth(rowIndex, columnIndex, 150);
                        columnIndex++;
                        cmmExcelFile.WriteCellData(rowIndex, columnIndex, Functions.CBoolToText(record.NewHookApprovalEmail), "center", writeStyleName);
                        cmmExcelFile.SetCellWidth(rowIndex, columnIndex, 150);
                        
                        columnIndex++;
                        cmmExcelFile.WriteCellData(rowIndex, columnIndex, Functions.CBoolToText(record.NielsenDataCPRInsightSpecificAccess), "center", writeStyleName);
                        cmmExcelFile.SetCellWidth(rowIndex, columnIndex, 150);
                        columnIndex++;
                        cmmExcelFile.WriteCellData(rowIndex, columnIndex, Functions.CBoolToText(record.NielsenDataCPRInsightAllAccess), "center", writeStyleName);
                        cmmExcelFile.SetCellWidth(rowIndex, columnIndex, 150);

                        columnIndex++;
                        cmmExcelFile.WriteCellData(rowIndex, columnIndex, Functions.CBoolToText(record.NielsenEarlyMonitorPredictorSpecificAccess), "center", writeStyleName);
                        cmmExcelFile.SetCellWidth(rowIndex, columnIndex, 150);
                        columnIndex++;
                        cmmExcelFile.WriteCellData(rowIndex, columnIndex, Functions.CBoolToText(record.NielsenEarlyMonitorPredictorAllAccess), "center", writeStyleName);
                        cmmExcelFile.SetCellWidth(rowIndex, columnIndex, 150);
                        columnIndex++;
                        cmmExcelFile.WriteCellData(rowIndex, columnIndex, Functions.CBoolToText(record.NielsenEarlyMonitorPredictorWeeklyEmail), "center", writeStyleName);
                        cmmExcelFile.SetCellWidth(rowIndex, columnIndex, 150);

                        columnIndex++;
                        cmmExcelFile.WriteCellData(rowIndex, columnIndex, Functions.CBoolToText(record.NielsenSummaryReportAccess), "center", writeStyleName);
                        cmmExcelFile.SetCellWidth(rowIndex, columnIndex, 150);
                        columnIndex++;
                        cmmExcelFile.WriteCellData(rowIndex, columnIndex, Functions.CBoolToText(record.NielsenSummaryReportAllAccess), "center", writeStyleName);
                        cmmExcelFile.SetCellWidth(rowIndex, columnIndex, 150);

                        columnIndex++;
                        cmmExcelFile.WriteCellData(rowIndex, columnIndex, Functions.CBoolToText(record.PushConsolidatedStationBreakout), "center", writeStyleName);
                        cmmExcelFile.SetCellWidth(rowIndex, columnIndex, 150);
                        columnIndex++;
                        cmmExcelFile.WriteCellData(rowIndex, columnIndex, Functions.CBoolToText(record.PushConsolidatedAllAccess), "center", writeStyleName);
                        cmmExcelFile.SetCellWidth(rowIndex, columnIndex, 150);

                        columnIndex++;
                        cmmExcelFile.WriteCellData(rowIndex, columnIndex, Functions.CBoolToText(record.QHChartBuilderSpecificAccess), "center", writeStyleName);
                        cmmExcelFile.SetCellWidth(rowIndex, columnIndex, 150);
                        columnIndex++;
                        cmmExcelFile.WriteCellData(rowIndex, columnIndex, Functions.CBoolToText(record.QHChartBuilderAllAccess), "center", writeStyleName);
                        cmmExcelFile.SetCellWidth(rowIndex, columnIndex, 150);


                        columnIndex++;
                        cmmExcelFile.WriteCellData(rowIndex, columnIndex, Functions.CBoolToText(record.RatingsReportBuilderSpecificAccess), "center", writeStyleName);
                        cmmExcelFile.SetCellWidth(rowIndex, columnIndex, 150);
                        
                        columnIndex++;
                        cmmExcelFile.WriteCellData(rowIndex, columnIndex, Functions.CBoolToText(record.QHChartBuilderSummaryAccess), "center", writeStyleName);
                        cmmExcelFile.SetCellWidth(rowIndex, columnIndex, 150);

                        columnIndex++;
                        cmmExcelFile.WriteCellData(rowIndex, columnIndex, Functions.CBoolToText(record.ResearchFrequencyAccess), "center", writeStyleName);
                        cmmExcelFile.SetCellWidth(rowIndex, columnIndex, 150);
                        columnIndex++;
                        cmmExcelFile.WriteCellData(rowIndex, columnIndex, Functions.CBoolToText(record.ResearchFrequencyAllAccess), "center", writeStyleName);
                        cmmExcelFile.SetCellWidth(rowIndex, columnIndex, 150);
                        columnIndex++;
                        cmmExcelFile.WriteCellData(rowIndex, columnIndex, Functions.CBoolToText(record.ResearchFrequencyEmail), "center", writeStyleName);
                        cmmExcelFile.SetCellWidth(rowIndex, columnIndex, 150);

                        columnIndex++;
                        cmmExcelFile.WriteCellData(rowIndex, columnIndex, Functions.CBoolToText(record.ResearchMashupAllAccess), "center", writeStyleName);
                        cmmExcelFile.SetCellWidth(rowIndex, columnIndex, 150);

                        columnIndex++;
                        cmmExcelFile.WriteCellData(rowIndex, columnIndex, Functions.CBoolToText(record.ResearchPlannerSpecificAccess), "center", writeStyleName);
                        cmmExcelFile.SetCellWidth(rowIndex, columnIndex, 150);

                        columnIndex++;
                        cmmExcelFile.WriteCellData(rowIndex, columnIndex, Functions.CBoolToText(record.ScopeAllAccess), "center", writeStyleName);
                        cmmExcelFile.SetCellWidth(rowIndex, columnIndex, 150);


                        columnIndex++;
                        cmmExcelFile.WriteCellData(rowIndex, columnIndex, Functions.CBoolToText(record.SideBySideLogsAllAccess), "center", writeStyleName);
                        cmmExcelFile.SetCellWidth(rowIndex, columnIndex, 150);

                        columnIndex++;
                        cmmExcelFile.WriteCellData(rowIndex, columnIndex, Functions.CBoolToText(record.SocialDashboardSpecificAccess), "center", writeStyleName);
                        cmmExcelFile.SetCellWidth(rowIndex, columnIndex, 150);
                        columnIndex++;
                        cmmExcelFile.WriteCellData(rowIndex, columnIndex, Functions.CBoolToText(record.SocialDashboardAllAccess), "center", writeStyleName);
                        cmmExcelFile.SetCellWidth(rowIndex, columnIndex, 150);

                        columnIndex++;
                        cmmExcelFile.WriteCellData(rowIndex, columnIndex, Functions.CBoolToText(record.SocialMediaAccountsSpecificAccess), "center", writeStyleName);
                        cmmExcelFile.SetCellWidth(rowIndex, columnIndex, 150);
                        columnIndex++;
                        cmmExcelFile.WriteCellData(rowIndex, columnIndex, Functions.CBoolToText(record.SocialMediaAccountsAllAccess), "center", writeStyleName);
                        cmmExcelFile.SetCellWidth(rowIndex, columnIndex, 150);

                        columnIndex++;
                        cmmExcelFile.WriteCellData(rowIndex, columnIndex, Functions.CBoolToText(record.SongAveragingSpecificAccess), "center", writeStyleName);
                        cmmExcelFile.SetCellWidth(rowIndex, columnIndex, 150);
                        columnIndex++;
                        cmmExcelFile.WriteCellData(rowIndex, columnIndex, Functions.CBoolToText(record.SongAveragingAllAccess), "center", writeStyleName);
                        cmmExcelFile.SetCellWidth(rowIndex, columnIndex, 150);

                        columnIndex++;
                        cmmExcelFile.WriteCellData(rowIndex, columnIndex, Functions.CBoolToText(record.SongHistoryAccess), "center", writeStyleName);
                        cmmExcelFile.SetCellWidth(rowIndex, columnIndex, 150);
                        
                        columnIndex++;
                        cmmExcelFile.WriteCellData(rowIndex, columnIndex, Functions.CBoolToText(record.SongRotationTrackerSpecificAccess), "center", writeStyleName);
                        cmmExcelFile.SetCellWidth(rowIndex, columnIndex, 150);
                        columnIndex++;
                        cmmExcelFile.WriteCellData(rowIndex, columnIndex, Functions.CBoolToText(record.SongRotationTrackerAllAccess), "center", writeStyleName);
                        cmmExcelFile.SetCellWidth(rowIndex, columnIndex, 150);

                        columnIndex++;
                        cmmExcelFile.WriteCellData(rowIndex, columnIndex, Functions.CBoolToText(record.SongsToBeAddedSurvyeRequest), "center", writeStyleName);
                        cmmExcelFile.SetCellWidth(rowIndex, columnIndex, 150);

                        columnIndex++;
                        cmmExcelFile.WriteCellData(rowIndex, columnIndex, Functions.CBoolToText(record.SpinsToExcelAllAccess), "center", writeStyleName);
                        cmmExcelFile.SetCellWidth(rowIndex, columnIndex, 150);

                        columnIndex++;
                        cmmExcelFile.WriteCellData(rowIndex, columnIndex, Functions.CBoolToText(record.StationReviewSpecificAccess), "center", writeStyleName);
                        cmmExcelFile.SetCellWidth(rowIndex, columnIndex, 150);
                        columnIndex++;
                        cmmExcelFile.WriteCellData(rowIndex, columnIndex, Functions.CBoolToText(record.StationReviewAllAccess), "center", writeStyleName);
                        cmmExcelFile.SetCellWidth(rowIndex, columnIndex, 150);


                        columnIndex++;
                        cmmExcelFile.WriteCellData(rowIndex, columnIndex, Functions.CBoolToText(record.StrategicActionPlansSpecificAccess), "center", writeStyleName);
                        cmmExcelFile.SetCellWidth(rowIndex, columnIndex, 150);
                        columnIndex++;
                        cmmExcelFile.WriteCellData(rowIndex, columnIndex, Functions.CBoolToText(record.StrategicActionPlansAllAccess), "center", writeStyleName);
                        cmmExcelFile.SetCellWidth(rowIndex, columnIndex, 150);

                        columnIndex++;
                        cmmExcelFile.WriteCellData(rowIndex, columnIndex, Functions.CBoolToText(record.TallyDataPullAccess), "center", writeStyleName);
                        cmmExcelFile.SetCellWidth(rowIndex, columnIndex, 150);
                        columnIndex++;
                        cmmExcelFile.WriteCellData(rowIndex, columnIndex, Functions.CBoolToText(record.TallyDataPullAllAccess), "center", writeStyleName);
                        cmmExcelFile.SetCellWidth(rowIndex, columnIndex, 150);
                        columnIndex++;
                        cmmExcelFile.WriteCellData(rowIndex, columnIndex, Functions.CBoolToText(record.TallyAdminAccess), "center", writeStyleName);
                        cmmExcelFile.SetCellWidth(rowIndex, columnIndex, 150);

                        columnIndex++;
                        cmmExcelFile.WriteCellData(rowIndex, columnIndex, Functions.CBoolToText(record.TritonDigitalListeningSpecificAccess), "center", writeStyleName);
                        cmmExcelFile.SetCellWidth(rowIndex, columnIndex, 150);
                        columnIndex++;
                        cmmExcelFile.WriteCellData(rowIndex, columnIndex, Functions.CBoolToText(record.TritonDigitalListeningAllAccess), "center", writeStyleName);
                        cmmExcelFile.SetCellWidth(rowIndex, columnIndex, 150);
                        columnIndex++;
                        cmmExcelFile.WriteCellData(rowIndex, columnIndex, Functions.CBoolToText(record.TritonDigitalListeningYoYAccess), "center", writeStyleName);
                        cmmExcelFile.SetCellWidth(rowIndex, columnIndex, 150);

                        columnIndex++;
                        cmmExcelFile.WriteCellData(rowIndex, columnIndex, Functions.CBoolToText(record.VoiceTrackReportAccess), "center", writeStyleName);
                        cmmExcelFile.SetCellWidth(rowIndex, columnIndex, 150);
                        columnIndex++;
                        cmmExcelFile.WriteCellData(rowIndex, columnIndex, Functions.CBoolToText(record.VoiceTrackReportAllAccess), "center", writeStyleName);
                        cmmExcelFile.SetCellWidth(rowIndex, columnIndex, 150);
                        

                    }

                    int filterRowCount = rowIndex + 1;
                    cmmExcelFile.SetFilter(0, filterRowCount, 0, maxColumnIndex);


                    //create no Activity
                    #region
                    cmmExcelFile.NewWorkSheet(1, "No Activity");
                    cmmExcelFile.SetZoom(90);
                    rowIndex = -1;
                    columnIndex = -1;

                    #endregion



                    //create the how to use tab
                    #region
                    cmmExcelFile.NewWorkSheet(2, "How To Use");
                    cmmExcelFile.SetZoom(90);
                    rowIndex = -1;
                    columnIndex = -1;

                    rowIndex++;
                    columnIndex++;
                    cmmExcelFile.WriteCellDataHeader(columnIndex, "Column Name");
                    columnIndex++;
                    cmmExcelFile.WriteCellDataHeader(columnIndex, "Column Explanation");

                    columnIndex = -1;

                    rowIndex++;
                    columnIndex++;
                    cmmExcelFile.WriteCellData(rowIndex, columnIndex, "CMM Employee");
                    cmmExcelFile.SetCellWidth(rowIndex, columnIndex, 225);
                    columnIndex++;
                    cmmExcelFile.WriteCellData(rowIndex, columnIndex, "Yes = They are tagged as an employee on the intranet");
                    cmmExcelFile.SetCellWidth(rowIndex, columnIndex, 1100);

                    columnIndex = -1;
                    rowIndex++;
                    columnIndex++;
                    cmmExcelFile.WriteCellData(rowIndex, columnIndex, "CMM Employee");
                    columnIndex++;
                    cmmExcelFile.WriteCellData(rowIndex, columnIndex, "This value is pulled directly from the Intranet so will be the same for every user record of the same Name/ID");


                    columnIndex = -1;
                    rowIndex++;
                    columnIndex++;
                    cmmExcelFile.WriteCellData(rowIndex, columnIndex, "Global Access");
                    columnIndex++;
                    cmmExcelFile.WriteCellData(rowIndex, columnIndex, "Yes = They have access to all the Apps on Connect, regardless of individual app settings");

                    columnIndex = -1;
                    rowIndex++;
                    columnIndex++;
                    cmmExcelFile.WriteCellData(rowIndex, columnIndex, "Global Access");
                    columnIndex++;
                    cmmExcelFile.WriteCellData(rowIndex, columnIndex, "This value is pulled directly from the Intranet so will be the same for every user record of the same Name/ID");


                    columnIndex = -1;
                    rowIndex++;
                    columnIndex++;
                    cmmExcelFile.WriteCellData(rowIndex, columnIndex, "All Data Access");
                    columnIndex++;
                    cmmExcelFile.WriteCellData(rowIndex, columnIndex, "Yes = They have access to All Station/Format/Market data for Apps that have accesss to, regardless of their Data Permissions");

                    columnIndex = -1;
                    rowIndex++;
                    columnIndex++;
                    cmmExcelFile.WriteCellData(rowIndex, columnIndex, "All Data Access");
                    columnIndex++;
                    cmmExcelFile.WriteCellData(rowIndex, columnIndex, "This value is pulled directly from the Intranet so will be the same for every user record of the same Name/ID");

                    columnIndex = -1;
                    rowIndex++;
                    columnIndex++;
                    cmmExcelFile.WriteCellData(rowIndex, columnIndex, "Connect Access");
                    columnIndex++;
                    cmmExcelFile.WriteCellData(rowIndex, columnIndex, "Yes = Means that they have access to one or more Apps on Connect");

                    columnIndex = -1;
                    rowIndex++;
                    columnIndex++;
                    cmmExcelFile.WriteCellData(rowIndex, columnIndex, "(by Station)");
                    columnIndex++;
                    cmmExcelFile.WriteCellData(rowIndex, columnIndex, "If this is shown next to Format or Market, it is based on the station, but doesn't mean they have access to the full format/market");

                    columnIndex = -1;
                    rowIndex++;
                    columnIndex++;
                    cmmExcelFile.WriteCellData(rowIndex, columnIndex, "Job Title Record");
                    columnIndex++;
                    cmmExcelFile.WriteCellData(rowIndex, columnIndex, "Yes = means this record how a Job Title associated with it");

                    columnIndex = -1;
                    rowIndex++;
                    columnIndex++;
                    cmmExcelFile.WriteCellData(rowIndex, columnIndex, "Permissions Record");
                    columnIndex++;
                    cmmExcelFile.WriteCellData(rowIndex, columnIndex, "Yes = means this record how a data permission record associated with it");

                    columnIndex = -1;
                    rowIndex++;
                    columnIndex++;
                    cmmExcelFile.WriteCellData(rowIndex, columnIndex, "Permissions Record");
                    columnIndex++;
                    cmmExcelFile.WriteCellData(rowIndex, columnIndex, "No - means this records Station/Format/Market doesn't have a Data Permission for this user");

                    columnIndex = -1;
                    rowIndex++;
                    columnIndex++;
                    cmmExcelFile.WriteCellData(rowIndex, columnIndex, "Jobe Title/Permissions Record");
                    columnIndex++;
                    cmmExcelFile.WriteCellData(rowIndex, columnIndex, "If both options are YES, then there was a match between the Station/Format/Market in both Job Title and Data Permissions");

                    columnIndex = -1;
                    rowIndex++;
                    columnIndex++;
                    cmmExcelFile.WriteCellData(rowIndex, columnIndex, "Jobe Title/Permissions Record");
                    columnIndex++;
                    cmmExcelFile.WriteCellData(rowIndex, columnIndex, "If both options are NO, then this user doesn't have any specific Job Title and no specific Data Permissions");

                    columnIndex = -1;
                    rowIndex++;
                    columnIndex++;
                    cmmExcelFile.WriteCellData(rowIndex, columnIndex, "All Access");
                    columnIndex++;
                    cmmExcelFile.WriteCellData(rowIndex, columnIndex, "Any App that has All Access and the record value is YES means that that user has access to all the data regardless of the specific Data Permissions");

                    rowIndex++;
                    rowIndex++;
                    columnIndex =1;
                    cmmExcelFile.WriteCellDataHeader(rowIndex, columnIndex, "Notes");

                    rowIndex++;
                    columnIndex = 1;
                    cmmExcelFile.WriteCellData(rowIndex, columnIndex, "The list consists of everyone in the intranet that has a USA\\ login, regardless if they have permissions or job titles");

                    rowIndex++;
                    columnIndex = 1;
                    cmmExcelFile.WriteCellData(rowIndex, columnIndex, "All App Settings are based on the users Intranet settings for that App and aren't recalculated based on Global Access");

                    rowIndex++;
                    columnIndex = 1;
                    cmmExcelFile.WriteCellData(rowIndex, columnIndex, "If the App Setting is no, but they have Global Access, they will have access to that App");
                    rowIndex++;
                    columnIndex = 1;
                    cmmExcelFile.WriteCellData(rowIndex, columnIndex, "You can click on the User ID to go to their Intranet Page");

                    #endregion

                    cmmExcelFile.Save();
                    cmmExcelFile.ProcessSuccess = true;
                }

                catch (Exception ex)
                {
                    Log log = new Log("CMM.ResearchMashup.Excel.Generate", Functions.WebsiteRootLocation());
                    log.AddNote("Error", ex.Message);
                    log.sendEmail = true;
                   log.ErrorLog();
                    cmmExcelFile.ProcessSuccess = false;


                }


                return cmmExcelFile;

            }
        }
    }

}
