
namespace CMM
{
    public class OurProducts
    {

        /*************************************************************************/
        private const int CriticalMassMediaAppID = 82;
        /*************************************************************************/

        /*************************************************************************/
        //permissions
        /*************************************************************************/
        #region
        public static bool Access(Personnel personnel)
        {
            //let's check if the app is turned off
            #region
            CMM.CriticalMassMediaApp cmmApp = new CriticalMassMediaApp(OurProducts.CriticalMassMediaAppID);
            if (cmmApp.TurnOffApplication)
            {
                return false;
            }
            #endregion

            return true;


        }
        #endregion
    }
}
