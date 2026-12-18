using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace CMM
{
    public class PresetByStationReport
    {
        //* Added 1.29.25
        /*************************************************************************/
        public const int CriticalMassMediaAppID = 249;
        /*************************************************************************/

        /*************************************************************************/        
        public static string GetReportPath()
        {
            string serverPath = GlobalSettings.GetValue(379);
            return serverPath;
        }
        /*************************************************************************/



        /*************************************************************************/
        public static string ValidatePassword(string password = "")
        {
            if (string.IsNullOrEmpty(password))
            {
                password = Functions.FormData("Password");
            }

            if (string.IsNullOrEmpty(password))
            {
                 return JSON.jsonWrite(false, "Invalid Password");
            }

            string checkPassword = GlobalSettings.GetValue(408);
            
            if (checkPassword != password)
            {
                return JSON.jsonWrite(false, "Invalid Password");
            }

            return JSON.jsonWrite(true, "Valid Password");
        }
        /*************************************************************************/
        /*************************************************************************/
        public static ConnectSingleFileReport GetReport()
        {
            ConnectSingleFileReport getReport = ConnectSingleFileReport.GetReportByApp(PresetByStationReport.CriticalMassMediaAppID);
            return getReport;
        }
        public static string GetDownloadLink(ConnectSingleFileReport connectSingleFileReport, int linkType = FileDownloadLog.DOWNLOAD_TYPE_BUTTON)
        {
            string link = "";

            if (connectSingleFileReport.PersonnelFileDownloadID > 0)
            {
                CMM.FileDownloadLog fileDownloadLog = new CMM.FileDownloadLog(connectSingleFileReport.PersonnelFileDownloadID);
                link = fileDownloadLog.CreateDownloadLink(linkType);
            }

            return link;

        }
        public static string GetLastUploadDate(ConnectSingleFileReport connectSingleFileReport)
        {
            string lastUploadDate = CMM.Functions.cmm_date(connectSingleFileReport.DateAdded);


            return lastUploadDate;

        }
        /*************************************************************************/



        /*************************************************************************/
        /*************************************************************************/
        public class UploadFile
        {

            public static string Process()

            {
                string fileType = Functions.FormData("FileType");
                string returnMessage = "";

                switch (fileType)
                {
                    case "preset-by-station":
                        returnMessage = Process_PresetByStationReport();
                        break;
                    case "digital-cume-goal-tracker-upload":
                        returnMessage = CMM.LocalDigitalGoalsReport.UploadFile.Process();
                        break;
                    default:
                        returnMessage=  "{\"success\": \"false\", \"message\":\"Not A Valid File Type\"}";
                        break;

                }

                return returnMessage;
            }

            public static string Process_PresetByStationReport()
            {
                //get variables to work with
                string fullUploadPath = "";
                int filesUploaded = 0;

                //get the path to upload the file to
                string serverPath = PresetByStationReport.GetReportPath();

                try
                {
                    //get reference to files that were uploaded
                    System.Web.HttpFileCollection uploadFileList = System.Web.HttpContext.Current.Request.Files;

                    // loop through all the files in the list
                    for (int fileCount = 0; fileCount < uploadFileList.Count; fileCount++)
                    {
                        System.Web.HttpPostedFile uploadedFile = uploadFileList[fileCount];

                        if (uploadedFile.ContentLength > 0)
                        {
                            //get just the name (no path)
                            string fileName = Path.GetFileName(uploadedFile.FileName);

                            //get the full upload path name
                            fullUploadPath = serverPath + fileName;

                            //delete if it exists 
                            Functions.FileRemove(fullUploadPath);

                            //save the file to folder
                            uploadedFile.SaveAs(fullUploadPath);

                            //
                            filesUploaded++;

                            //built the report name
                            FileInfo fileInfo = new FileInfo(fullUploadPath);
                            string reportName = fileInfo.Name;
                            reportName = Functions.cmm_replace(reportName, fileInfo.Extension, "");


                            //get the filedownload log
                            FileDownloadLog fileDownloadLog = FileDownloadLog.Add(0);
                            fileDownloadLog.Update("CriticalMassMediaAppID", CMM.PresetByStationReport.CriticalMassMediaAppID);
                            fileDownloadLog.Update("FileName", fileName);

                            //add to SingleFile LOg
                            ConnectSingleFileReport connectSingleFileReport = new ConnectSingleFileReport();
                            connectSingleFileReport.CriticalMassMediaAppID = CMM.PresetByStationReport.CriticalMassMediaAppID;
                            connectSingleFileReport.AddedBy = Functions.CurrentUser();
                            connectSingleFileReport.FileName = fileName;
                            connectSingleFileReport.ReportName = reportName;
                            connectSingleFileReport.PersonnelFileDownloadID = fileDownloadLog.PersonnelFileDownloadID;
                            connectSingleFileReport.Add();

                            if (connectSingleFileReport.ConnectSingleReportFileID > 0)
                            {

                                //send the email
                                CMM.Email cmmEmail = new Email(Email.CONNECT, 332);
                                cmmEmail.EmailRequestID = 214;
                                cmmEmail.CriticalMassMediaAppID = PresetByStationReport.CriticalMassMediaAppID;

                                cmmEmail.Message = Functions.cmm_replace(cmmEmail.Message, "[FILE_NAME]", fileInfo.Name);

                                CMM.ConnectSingleFileReport report = CMM.PresetByStationReport.GetReport();
                                string downloadFileLink = CMM.PresetByStationReport.GetDownloadLink(report, FileDownloadLog.DOWNLOAD_TYPE_EMAIL);
                                cmmEmail.Message = Functions.cmm_replace(cmmEmail.Message, "[DOWNLOAD_FILE]", downloadFileLink);
                                
                                cmmEmail.Send();

                                return "{\"success\": \"true\", \"message\":\"Report Uploaded\"}";
                            }
                            else
                            {
                                return "{\"success\": \"false\", \"message\":\"There was a problem - E1\"}";
                            }
                        }
                    }
                }
                catch (Exception ex) 
                {
                    Console.WriteLine(ex.Message);
                    return "{\"success\": \"false\", \"message\":\"There was a problem - E2\"}";
                }

                return "{\"success\": \"false\", \"message\":\"There was a problem - E3\"}";

            }
        }

        /*************************************************************************/
        /*************************************************************************/
        public class Connect
        {
            /******************************************************************************************************/
            /* Permission */
            /******************************************************************************************************/
            #region
            public static bool Access(Personnel personnel, ConnectPermissions[] permissionStationList = null)
            {
                //let's check if the app is turned off
                #region
                CMM.CriticalMassMediaApp cmmApp = new CriticalMassMediaApp(PresetByStationReport.CriticalMassMediaAppID);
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
}
