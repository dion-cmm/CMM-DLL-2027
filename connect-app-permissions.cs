using System;
using System.Data;
namespace CMM
{

    public class ConnectAppPermissions
    {
        /**************************************************************************************************************************/
        /*    VARIABLES  */
        /**************************************************************************************************************************/
        #region
        public int CriticalMassMediaAppID = 0;
        public string AppGroup = "";
        public string AppName = "";
        public string AppLink = "";


        //
        public bool ValidRecord = false;
        #endregion

        /**************************************************************************************************************************/
        /*    CONSTRUCTOR  */
        /**************************************************************************************************************************/
        #region
        public ConnectAppPermissions() { }
        #endregion

        public static ConnectAppPermissions[] Initialize(int numRecords)
        {
            CMM.ConnectAppPermissions[] appPermissions = new ConnectAppPermissions[numRecords];

            for (int counter =  0; counter < numRecords; counter++)
            {
                appPermissions[counter ] = new ConnectAppPermissions();
                appPermissions[counter].ValidRecord = false;
            }

            return appPermissions;
        }

        public static ConnectAppPermissions[] AddNewApp(CMM.ConnectAppPermissions[] appList, int appIndex, string appGroup, int criticalMassMediaAppID, CMM.CriticalMassMediaApp[] cmmAppList)
        {
            CMM.CriticalMassMediaApp cmmApp = CMM.CriticalMassMediaApp.Find(cmmAppList, criticalMassMediaAppID);

            if (cmmApp.CriticalMassMediaAppID > 0)
            {

                appList[appIndex].ValidRecord = true;
                appList[appIndex].AppGroup = appGroup;
                appList[appIndex].CriticalMassMediaAppID = criticalMassMediaAppID;
                appList[appIndex].AppName = cmmApp.ConnectAppTitle;
                appList[appIndex].AppLink = cmmApp.RedirectWebPage;

            }


            return appList;
        }


        public static ConnectAppPermissions[] GetAppPermissions(int personnelID)
        {
            CMM.CriticalMassMediaApp[] cmmAppList = CMM.CriticalMassMediaApp.List();

            CMM.ConnectAppPermissions[] appPermissionList = Initialize(300);
            CMM.ConnectPermissions[]  permissionList = CMM.ConnectPermissions.GetPermissionList(personnelID);
            CMM.Personnel personnel = new Personnel(personnelID);

            int appCounter = -1;
            string appGroup = "";

            //PRIORITY APPS
            #region
            //Action Plans
            if (CMM.ActionPlan.Access(personnel, permissionList))
            {
                appCounter++;
                appGroup = "Priority Apps";
                appPermissionList = AddNewApp(appPermissionList, appCounter, appGroup, CMM.ActionPlan.CriticalMassMediaAppID, cmmAppList);
            }

            //Selector Sync
            if (CMM.SelectorSync.Connect.Access(personnel, permissionList))
            {
                appCounter++;
                appGroup = "Priority Apps";
                appPermissionList = AddNewApp(appPermissionList, appCounter, appGroup, CMM.SelectorSync.CriticalMassMediaAppID, cmmAppList);
            }

            //My Station
            if (CMM.MyStation.Access(personnel, permissionList))
            {
                appCounter++;
                appGroup = "Priority Apps";
                appPermissionList = AddNewApp(appPermissionList, appCounter, appGroup, CMM.MyStation.CriticalMassMediaAppID, cmmAppList);
            }
            #endregion


            //SUBERBOWL

            #region
           
                //superbowl Square
            if (CMM.SuperBowlSquare.Connect.Access(personnel))
            {
                appCounter++;
                appGroup = "Superbowl Apps";
                appPermissionList = AddNewApp(appPermissionList, appCounter, appGroup, CMM.SuperBowlSquare.CriticalMassMediaAppID, cmmAppList);
            }

            //Super Bowl Admin
            if (CMM.SuperBowlSquare.Connect.Access(personnel))
            {
                appCounter++;
                appGroup = "Superbowl Apps";
                appPermissionList = AddNewApp(appPermissionList, appCounter, appGroup, CMM.SuperBowlSquare.CriticalMassMediaAdminAppID, cmmAppList);
            }

            #endregion

            //MARKET RATINGS REPORTS
            #region
            //Action Plans
            if (CMM.ActionPlan.Access(personnel, permissionList))
            {
                appCounter++;
                appGroup = "Priority Apps";
                appPermissionList = AddNewApp(appPermissionList, appCounter, appGroup, CMM.ActionPlan.CriticalMassMediaAppID, cmmAppList);
            }

            //Selector Sync
            if (CMM.SelectorSync.Connect.Access(personnel, permissionList))
            {
                appCounter++;
                appGroup = "Priority Apps";
                appPermissionList = AddNewApp(appPermissionList, appCounter, appGroup, CMM.SelectorSync.CriticalMassMediaAppID, cmmAppList);
            }

            //My Station
            if (CMM.MyStation.Access(personnel, permissionList))
            {
                appCounter++;
                appGroup = "Priority Apps";
                appPermissionList = AddNewApp(appPermissionList, appCounter, appGroup, CMM.MyStation.CriticalMassMediaAppID, cmmAppList);
            }
            #endregion



            appPermissionList = Array.FindAll(appPermissionList, x => x.ValidRecord);
            return appPermissionList;

        }
    }
}
