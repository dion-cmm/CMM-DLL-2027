using System;
using System.Data;

using System.IO;

namespace CMM
{
    /****************************************************************************************************/
    public class TallyDataLogs
    {
        /*************************************************************************/
        private const int CriticalMassMediaAppID = 291;
        /*************************************************************************/

        /*************************************************************************/

        /*************************************************************************/
        public TallyDataLogs()
        {
        }

        public static void CleanUp()
        {
            //setup the app settings
            #region
            CMM.CriticalMassMediaApp cmmApp = new CriticalMassMediaApp(TallyDataLogs.CriticalMassMediaAppID);
            cmmApp.UpdateLastAccessed();

            //if we don't allow processing then abort
            if (!cmmApp.AllowProcessing())
            {
                cmmApp.TagStartingProcess();
                cmmApp.CurrentProcessingMessage = "Process Attempted: Allow Processing = No";
                cmmApp.UpdateProcessingLog();
                cmmApp.TagFinishedProcess();
                cmmApp.UpdateProcessingLog(true, true);
                return;
            }

            //tag the starting process
            cmmApp.TagStartingProcess();
            cmmApp.CurrentProcessingMessage = "Process has started";
            cmmApp.UpdateProcessingLog();
            #endregion


            string tallyLogFolder = GlobalSettings.GetValue(480);

            Functions.CleanFilesFromFolder(tallyLogFolder, 24);

            //Close the processing log
            #region
            cmmApp.TagFinishedProcess();
            cmmApp.CurrentProcessingMessage = "Completed";
            cmmApp.UpdateProcessingLog(true, true);
            #endregion
        }


    }

}
