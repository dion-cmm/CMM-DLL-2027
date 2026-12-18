using DocumentFormat.OpenXml.Presentation;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static CMM.MediaMonitorMeter;

namespace CMM
{
    public class NielsenBot
    {

        public static string NielsenFileUploadPath()
        {

            GlobalSettings connectUpload = new GlobalSettings(357); //old 326

            string path = connectUpload.GlobalSettingValue;
            Functions.DirectoryCreate(path);

            return path;

        }
        public static string NielsenFileUploadPathNewVersion()
        {

            GlobalSettings connectUpload = new GlobalSettings(391);

            string path = connectUpload.GlobalSettingValue;
            Functions.DirectoryCreate(path);

            return path;

        }


        /*************************************************************************/
        // The two functions below are used from connect
        /*************************************************************************/
        public static string UploadFiles()
        {
            int uploadCount = 0;

            // DEFINE THE PATH WHERE WE WANT TO SAVE THE FILES.
            string uploadPath = NielsenFileUploadPath();
            Functions.DirectoryCreate(uploadPath);

            System.Web.HttpFileCollection hfc = System.Web.HttpContext.Current.Request.Files;

            // CHECK THE FILE COUNT.
            for (int iCnt = 0; iCnt <= hfc.Count - 1; iCnt++)
            {
                System.Web.HttpPostedFile hpf = hfc[iCnt];

                if (hpf.ContentLength > 0)
                {
                    string fileName = Path.GetFileName(hpf.FileName);

                    // CHECK IF THE SELECTED FILE(S) ALREADY EXISTS IN FOLDER. (AVOID DUPLICATE)
                    if (!File.Exists(uploadPath + fileName))
                    {
                        // SAVE THE FILES IN THE FOLDER.
                        hpf.SaveAs(uploadPath + fileName);
                        uploadCount++;
                    }
                }
            }

            // RETURN A MESSAGE.
            if (uploadCount > 0)
            {
                return CMM.JSON.jsonWrite(true, uploadCount + " File(s) Have been uploaded");
            }
            else
            {
                return CMM.JSON.jsonWrite(false, "Upload Failed");
            }
        }

        public static string[] UploadedFileList()
        {
            /*************************************************************************/
            //get's a list of files that are in the upload folder 
            /*************************************************************************/
            string uploadPath = NielsenFileUploadPath();

            FileInfo[] todaysFiles = new DirectoryInfo(uploadPath).GetFiles();
            string[] fileList = new string[todaysFiles.Length];

            for (int counter = 0; counter < todaysFiles.Length; counter++)
            {
                FileInfo fileInfo = todaysFiles[counter];
                fileList[counter] = fileInfo.Name;
            }
            return fileList;
        }

        public static void SendOutMissingFilesEmail(string badFileMessage)
        {
            //check if the ignore emails setting is on
            //10.12.25
            #region
            bool ignoreEmails = Functions.cmm_cbool(GlobalSettings.GetValue(446));
            if (ignoreEmails) 
                {
                return;
                }
            #endregion
            CMM.NielsenMarket[] nielsenMarketList = CMM.NielsenMarket.List();

            //get only files that matter
            nielsenMarketList = Array.FindAll(nielsenMarketList, x => x.GroupNumber > 0);

            //
            int badMarketCount = 0;
            string marketNameList = "";
            string timeNow = DateTime.Now.ToString();

            for (int counter = 0; counter < nielsenMarketList.Length; counter++)
            {
                CMM.NielsenMarket nielsenMarket = nielsenMarketList[counter];

                //if it hasn't been processed
                if (!nielsenMarket.iHeartTrendReportWeeklyBotFileProcessed)
                {
                    //let's check the time
                    int dateDiff = Functions.cmm_dateDiff(nielsenMarket.iHeartTrendReportSendTime, timeNow, "h");
                    if ((dateDiff < 3) && (nielsenMarket.iHeartTrendReportWeeklyBotFileProcessedEmailSentCount < 4))
                    {
                        badMarketCount++;
                        marketNameList += "<strong>" + nielsenMarket.NielsenMarketName + "</strong><br>";

                        int numSends = nielsenMarket.iHeartTrendReportWeeklyBotFileProcessedEmailSentCount;
                        numSends++;
                        nielsenMarket.Update("iHeartTrendReportWeeklyBotFileProcessedEmailSentCount", numSends);
                    }
                }
            }

            if ((badMarketCount > 0) || (!string.IsNullOrEmpty(badFileMessage)))
            {
                //get email
                string nielsenEmail = GlobalSettings.GetValue(349);

                if (badMarketCount == 0 )
                {
                    marketNameList = "None";
                }

                if (string.IsNullOrEmpty(badFileMessage))
                {
                    badFileMessage = "None";
                }

                CMM.Email email = new Email(CMM.Email.CONNECT, 291);
                email.Message = Functions.cmm_replace(email.Message, "[MARKET_LIST]", marketNameList);
                email.Message = Functions.cmm_replace(email.Message, "[BAD_DATA_LIST]", badFileMessage);
                email.EmailRequestID = 202;
                email.To = nielsenEmail;
                email.Send();
            }

        }
    }
}
