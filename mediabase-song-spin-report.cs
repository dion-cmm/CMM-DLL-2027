

namespace CMM
{
    public class MediabaseSongSpinReport
    {
        /*************************************************************************/
        private const int CriticalMassMediaAppID = 29;
        /*************************************************************************/

        public MediabaseSongSpinReport()
        { }

        public static bool Access(Personnel personnel)
        {
            //let's check if the app is turned off
            #region
            CMM.CriticalMassMediaApp cmmApp = new CriticalMassMediaApp(MediabaseSongSpinReport.CriticalMassMediaAppID);
            if (cmmApp.TurnOffApplication)
            {
                return false;
            }

            #endregion
            //if they have global access the have access to everything
            if ((personnel.GlobalAccess) || (personnel.MediabaseSongSpinAccess))
            {
                return true;
            }

            //otherwise they have don't have aaccess
            return false;
        }
    }
}
