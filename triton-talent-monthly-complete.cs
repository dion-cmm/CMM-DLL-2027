using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System.IO;
using static System.Windows.Forms.LinkLabel;
namespace CMM
{
    public class TritonDigitaTalentMonthlyComplete
    {

        /*************************************************************************/
        private const int CriticalMassMediaAppID = 212;
        /*************************************************************************/


        public TritonDigitaTalentMonthlyComplete()
        {


        }


        public static string GetDownloadLink()
        {
            //4.10.25
            string link = "";
            int personnelDownloadID = Functions.cmm_cint(GlobalSettings.GetValue(398));

            CMM.FileDownloadLog fileDownloadLog = new CMM.FileDownloadLog(personnelDownloadID);
            link = fileDownloadLog.CreateDownloadLink(FileDownloadLog.DOWNLOAD_TYPE_BUTTON);

            return link;
        }
        
      
        public static string LastUploadedDate()
        {
            int personnelFileDownload = Functions.cmm_cint(GlobalSettings.GetValue(398));
            CMM.FileDownloadLog fileDownloadLog = new FileDownloadLog(personnelFileDownload);

            string fileName = fileDownloadLog.FileName;
            string folder = GlobalSettings.GetValue(397);

            string fullPath = folder + "\\" + fileName;  
            return Functions.FileCreatedDate(fullPath);
        }
        public class Connect
        {
            public static bool Access(Personnel personnel, ConnectPermissions[] permissionStationList = null)
            {
                //let's check if the app is turned off
                #region
                CMM.CriticalMassMediaApp cmmApp = new CriticalMassMediaApp(TritonDigitaTalentMonthlyComplete.CriticalMassMediaAppID);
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
                if (personnel.TritonDigitalListeningMonthlyTalentAllAccess)
                {
                    return true;
                }

                //otherwise they have don't have aaccess
                return false;
            }

        }

        public class ReadFile
        {
            public static string Process()
            {
                //4.10.25

                //get the master location
                string masterFolder = GlobalSettings.GetValue(316);
                string finalFolder = GlobalSettings.GetValue(397);

                //get a list of files
                string[] fileEntries = Directory.GetFiles(masterFolder, "*.xlsm");
                foreach (string filePath in fileEntries)
                {
                    //get the file information
                    FileInfo fileInfo = new FileInfo(filePath);

                    //get the name of the file
                    string fileName = fileInfo.Name;

                    //build the destination path
                    string fullFinalPath = finalFolder + fileName;

                    //remove the file if it exists
                    Functions.FileRemove(fullFinalPath);

                    //copy the file
                    Functions.FileCopy(filePath, fullFinalPath, true);

                    //create 
                    FileDownloadLog fileDownloadLog = FileDownloadLog.Add(0);
                    fileDownloadLog.Update("CriticalMassMediaAppID", CMM.TritonDigitaTalentMonthlyComplete.CriticalMassMediaAppID);
                    fileDownloadLog.Update("FileName", fileName);

                    //update the file download id
                    CMM.GlobalSettings.Update(398, "GlobalSettingValue", fileDownloadLog.PersonnelFileDownloadID);
                }

                return CMM.JSON.jsonWrite(true, "File Processed Sucessfully");

            }
        }
        public class UploadFile
        {
            
        }
    }
}

