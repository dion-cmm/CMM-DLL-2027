using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;

namespace CMM
{
    public class TritonDigitalYOY
    {
        /*************************************************************************/
        private const int CriticalMassMediaAppID = 188;
        /*************************************************************************/


        public static string GetDownloadLink()
        {
            string link = "";

            string fileName = GlobalSettings.GetValue(266);

            FileDownloadLog fileDownloadLog = FileDownloadLog.Add(0);
            fileDownloadLog.Update("CriticalMassMediaAppID", CMM.TritonDigitalYOY.CriticalMassMediaAppID);
            fileDownloadLog.Update("FileName", fileName);

            //refresh
            fileDownloadLog = new CMM.FileDownloadLog(fileDownloadLog.PersonnelFileDownloadID);
            link = fileDownloadLog.CreateDownloadLink(FileDownloadLog.DOWNLOAD_TYPE_BUTTON);

            return link;

        }
        public static string LastUploadedDate()
        {
            string lastUploadedDate = Functions.cmm_date(GlobalSettings.GetValue(273));
            return lastUploadedDate;
        }
        public static bool Access(Personnel personnel, ConnectPermissions[] permissionStationList = null)
        {
            //let's check if the app is turned off
            #region
            CMM.CriticalMassMediaApp cmmApp = new CriticalMassMediaApp(TritonDigitalYOY.CriticalMassMediaAppID);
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

            //if they have global access the have access to everything
            if (personnel.TritonDigitalListeningYOYAllAccess)
            {
                return true;
            }
            
            //otherwise they have don't have aaccess
            return false;
        }

        public class UploadFile
        {
            public static string Process()
            {
                //get the project id we are working with
                bool fileUploaded = false;
                string fullPath = "";

                // DEFINE THE PATH WHERE WE WANT TO SAVE THE FILES.
                string tempUploadPath = CMM.Globals.TritonDigitalYoYFilePath();

                System.Web.HttpFileCollection hfc = System.Web.HttpContext.Current.Request.Files;

                // CHECK THE FILE COUNT.
                for (int iCnt = 0; iCnt <= hfc.Count - 1; iCnt++)
                {
                    System.Web.HttpPostedFile hpf = hfc[iCnt];

                    if (hpf.ContentLength > 0)
                    {

                        string fileName = Path.GetFileName(hpf.FileName);

                        fileName = Functions.CleanFileNameForDownload(fileName);
                        fullPath = tempUploadPath + fileName;

                        /* delete if it exists */
                        Functions.FileRemove(fullPath);

                        // CHECK IF THE SELECTED FILE(S) ALREADY EXISTS IN FOLDER. (AVOID DUPLICATE)
                        if (!File.Exists(fullPath))
                        {
                            // SAVE THE FILES IN THE FOLDER.
                            hpf.SaveAs(fullPath);
                            fileUploaded = true;

                            GlobalSettings.Update(266, "GlobalSettingValue", fileName);
                            GlobalSettings.Update(273, "GlobalSettingValue", "getdate()");
                            break;
                        }
                    }
                }

                // RETURN A MESSAGE.
                if (fileUploaded)
                {
                    return CMM.JSON.jsonWrite(true, "File Uploaded Successfully");
                }
                else
                {
                    return CMM.JSON.jsonWrite(false, "There was a problem");
                }
            }
        }
    }
}
