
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
    public class TableauFeedbackRequest
    {
        /*************************************************************************/
        private const int CriticalMassMediaAppID = 287;
        /*************************************************************************/

       
        /*************************************************************************/
        public TableauFeedbackRequest()
        { }

        public static string GetReportLink()
        {
            string reportLink = GlobalSettings.GetValue(479);

            return reportLink;


        }
        /*************************************************************************/
        
        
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
                CMM.CriticalMassMediaApp cmmApp = new CriticalMassMediaApp(TableauFeedbackRequest.CriticalMassMediaAppID);
                if (cmmApp.TurnOffApplication)
                {
                    return false;
                }
                #endregion


                //if they have access
                if ((personnel.TableauFeedbackRequestAccess))
                {
                    return true;
                }


                return false;
            }
         
            #endregion

        }
    }
}
