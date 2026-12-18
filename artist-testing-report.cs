using System;
using System.Data;
using System.IO;

namespace CMM
{
    public class ArtistTestingReport
    {

        /*************************************************************************/
        private const int CriticalMassMediaAppID = 163;
        /*************************************************************************/
        /*************************************************************************/
        public const int MasterTableID = 456;
        /*************************************************************************/

        //fields setup
        /*************************************************************************/
        public int ArtistTestingReportFileListID = 0;
        public string FileDescription = "";
        public string FileName = "";
        public string DateAdded = "";
        public string AddedBy = "";
        public string DateRemoved = "";
        public string RemovedBy = "";
        public int PersonnelFileDownloadID = 0;

        public bool ValidRecord = false;
        /*************************************************************************/

        /*************************************************************************/
        public ArtistTestingReport() { }
        public ArtistTestingReport(int artistTestingReportFileListID)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            string localFunction = "ArtistTestingReport(int)";
            try
            {

                data.StoredProcedure = "ArtistTestingReport_Process";
                data.AddParam("@Type", "artist-testing-report-information");
                data.AddParam("@ArtistTestingReportFileListID", artistTestingReportFileListID);
                dt = data.GetData(true, localFunction);

                foreach (DataRow row in dt.Rows)
                {
                    this.LoadRecord(row, localFunction);
                    break;
                }
            }
            catch (Exception ex)
            {
                Log log = new Log(localFunction, Functions.WebsiteRootLocation());
                log.AddNote("Error", ex.Message);
                log.sendEmail = true;
                log.ErrorLog();
                
            }
            finally
            {
                dt.Dispose();
                data.Dispose();
            }
        }
        public void LoadRecord(DataRow row, string function)
        {
            string localFunction = "AritistTestingReport.LoadRecord(" + function + ")";
            try
            {
                this.ArtistTestingReportFileListID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "ArtistTestingReportFileListID", localFunction));
                this.FileDescription = DatabaseConnect.DataRowField(row, "FileDescription", localFunction);
                this.FileName = DatabaseConnect.DataRowField(row, "FileName", localFunction);
                this.DateAdded = DatabaseConnect.DataRowField(row, "DateAdded", localFunction);
                this.AddedBy = DatabaseConnect.DataRowField(row, "AddedBy", localFunction);
                this.DateRemoved = DatabaseConnect.DataRowField(row, "DateRemoved", localFunction);
                this.RemovedBy = DatabaseConnect.DataRowField(row, "RemovedBy", localFunction);
                this.PersonnelFileDownloadID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "PersonnelFileDownloadID", localFunction));                
            }
            catch (Exception ex)
            {
                Log log = new Log(localFunction, Functions.WebsiteRootLocation());
                log.AddNote("Error", ex.Message);
                log.sendEmail = true;
                log.ErrorLog();
                
            }
        }
        /*************************************************************************/

        /*************************************************************************/
        public void Update(string fieldName, object fieldValue, bool trackChanges = false)
        {
            CMM.Data.UpdateField(ArtistTestingReport.MasterTableID, fieldName, this.ArtistTestingReportFileListID, fieldValue);
        }
        public static void Update(int artistTestingReportID, string fieldName, object fieldValue, bool trackChanges = false)
        {
            ArtistTestingReport artistTestingReport = new ArtistTestingReport(artistTestingReportID);
            artistTestingReport.Update(fieldName, fieldValue, trackChanges);
        }
        public string Add()
        {
            DatabaseConnect data = new DatabaseConnect();
            try
            {
                data.StoredProcedure = "ArtistTestingReport_Process";
                data.AddParam("@Type", "artist-testing-report-add");
                data.AddParam("@FileDescription", this.FileDescription);
                data.AddParam("@FileName", this.FileName);
                data.AddParam("@UserName", Functions.CurrentUser());
                this.ArtistTestingReportFileListID = data.NewID(true);
            }
            catch (Exception ex)
            {
                return CMM.JSON.jsonWrite(false, "There was a problem: " + ex.Message);
            }
            finally
            {
                data.Dispose();
            }

            return CMM.JSON.jsonWrite(true, this.ArtistTestingReportFileListID.ToString());
        }
        public void Remove()
        {
            this.Update("DateRemoved", "getdate()");
            this.Update("RemovedBy", Functions.CurrentUser());
        }
        /*************************************************************************/

        /*************************************************************************/
        public static ArtistTestingReport[] List()
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            ArtistTestingReport[] list = null;
            int counter = 0;
            string localFunction = "ArtistTestingReport.List()";

            try
            {
                data.StoredProcedure = "ArtistTestingReport_Process";
                data.AddParam("@Type", "artist-testing-report-list");
                dt = data.GetData(true, localFunction);
                list = new ArtistTestingReport[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    list[counter] = new ArtistTestingReport();
                    list[counter].LoadRecord(row, localFunction);
                    counter++;
                }
            }
            catch (Exception ex)
            {
                Log log = new Log(localFunction, Functions.WebsiteRootLocation());
                log.AddNote("Error", ex.Message);
                log.sendEmail = true;
                log.ErrorLog();
                
            }
            finally
            {
                dt.Dispose();
                data.Dispose();
            }

            return list;
        }

        public string GetDownloadLink(int downloadType = CMM.FileDownloadLog.DOWNLOAD_TYPE_ICON)
        {
            CMM.CriticalMassMediaApp cmmApp = new CriticalMassMediaApp(ArtistTestingReport.CriticalMassMediaAppID);
            cmmApp.LoadHelpList();

            string link = "";

            if (this.PersonnelFileDownloadID > 0)
            {
                CMM.FileDownloadLog fileDownloadLog = new CMM.FileDownloadLog(this.PersonnelFileDownloadID);

                string linkText = cmmApp.GetHelpText(3516, false);
                link = fileDownloadLog.CreateDownloadLink(downloadType, linkText);
            }

            return link;
        }

        /*******************************************************************************************************/


        public static string GetEmailList()
        {
            Personnel[] personnelList = CMM.Personnel.ListByJobTitle("Brand Manager");
            string emailList = "";

            for (int counter = 0; counter < personnelList.Length; counter++)
            {
                CMM.Personnel personnel = personnelList[counter];

                if (!string.IsNullOrEmpty(personnel.Email))
                {
                    if (!string.IsNullOrEmpty(emailList))
                    {
                        emailList += ";";
                    }

                    emailList += personnel.Email;

                }
                
            }

            return emailList;

        }
       

        public static ArtistTestingReport GetMostRecent()
        {
            CMM.ArtistTestingReport[] artistTestingReportList = ArtistTestingReport.List();

            if (artistTestingReportList.Length > 0)
            {
                return artistTestingReportList[0];
            }
            else
            {
                CMM.ArtistTestingReport artistTestingReport = new ArtistTestingReport();
                return artistTestingReport;
            }
        }
        public static string SendEmail(int userID, string subject, string message, string emailList, bool includeLink)
        {

            if (string.IsNullOrEmpty(subject))
            {
                return CMM.JSON.jsonWrite(false, "No Subject");

            }

            if (string.IsNullOrEmpty(message))
            {
                return CMM.JSON.jsonWrite(false, "No Message");

            }

            if (string.IsNullOrEmpty(emailList))
            {
                return CMM.JSON.jsonWrite(false, "No Emails");

            }

            //decide if we want to link
            #region
            string reportLink = "";
            if (includeLink)
            {
                CMM.ArtistTestingReport artistTestingReport = GetMostRecent();

                if (artistTestingReport.ArtistTestingReportFileListID == 0 )
                {
                    return reportLink;
                }

                reportLink = artistTestingReport.GetDownloadLink(FileDownloadLog.DOWNLOAD_TYPE_EMAIL);

            }
            #endregion

            CMM.Personnel personnel = new Personnel(userID);

            CMM.Email cmmEmail = new Email(Email.CONNECT, 263);
            cmmEmail.To = emailList;
            cmmEmail.From = personnel.Email;
            cmmEmail.CC = personnel.Email;
            cmmEmail.CriticalMassMediaAppID = ArtistTestingReport.CriticalMassMediaAppID;
            cmmEmail.Subject = Functions.cmm_replace(cmmEmail.Subject, "[SUBJECT]", subject);
            cmmEmail.Message = Functions.cmm_replace(cmmEmail.Message, "[MESSAGE]", message);
            cmmEmail.Message = Functions.cmm_replace(cmmEmail.Message, "[REPORT_LINK]", reportLink);
            cmmEmail.Send();


            return CMM.JSON.jsonWrite(true, "Sucess");

        }

        /*******************************************************************************************************/

        public static DropDownData[] DropDownList()
        {
            CMM.Format[] formatList = CMM.Format.List();

            formatList = Array.FindAll(formatList, x => x.HasArtistTestingReports == true);

            return CMM.Format.DropDownList(formatList, "-- Select Format --");
        }
       

        public static string UploadFilePath()
        {
            string path = GlobalSettings.GetValue(453);
            Functions.DirectoryCreate(path);
            return path;
        }
        public static string DION_DELETE_UploadWebPath()
        {
            // DEFINE THE PATH WHERE WE WANT TO SAVE THE FILES.
            string sPath = Globals.ConnectUploadWebPath();
            sPath += "ArtistTestingReports/";
            return sPath;
        }
        public static string UploadFile()
        {
            int uploadFileCounter = 0;
            string uploadPath = UploadFilePath();
            System.Web.HttpFileCollection fileCollection = System.Web.HttpContext.Current.Request.Files;
            string fileDescription = Functions.FormData("FileDescription");

            // CHECK THE FILE COUNT.
            for (int fileCounter = 0; fileCounter <= fileCollection.Count - 1; fileCounter++)
            {
                System.Web.HttpPostedFile uploadedFile = fileCollection[fileCounter];

                if (uploadedFile.ContentLength > 0)
                {
                    string fileName = Path.GetFileName(uploadedFile.FileName);

                    fileName = Functions.CleanFileNameForDownload(fileName);
                    string fullPath = uploadPath + fileName;

                    Functions.FileRemove(fullPath);

                    // CHECK IF THE SELECTED FILE(S) ALREADY EXISTS IN FOLDER. (AVOID DUPLICATE)
                    if (!File.Exists(fullPath))
                    {
                        // SAVE THE FILES IN THE FOLDER.
                        uploadedFile.SaveAs(fullPath);

                        if (string.IsNullOrEmpty(fileDescription))
                        {
                            fileDescription = fileName;
                            fileDescription = Functions.cmm_replace(fileDescription, ".pptx", "");
                            fileDescription = Functions.cmm_replace(fileDescription, ".PPTX", "");
                            fileDescription = Functions.cmm_replace(fileDescription, "_", " ");
                        }
                        ArtistTestingReport addFile = new ArtistTestingReport();
                        addFile.FileDescription = fileDescription;
                        addFile.FileName = fileName;
                        addFile.Add();

                        //add download log
                        FileDownloadLog fileDownloadLog = FileDownloadLog.Add(0);
                        fileDownloadLog.Update("ReportID", addFile.ArtistTestingReportFileListID);

                        fileDownloadLog.FileName = fileName;
                        fileDownloadLog.Update("FileName", fileDownloadLog.FileName);

                        fileDownloadLog.CriticalMassMediaAppID = ArtistTestingReport.CriticalMassMediaAppID;
                        fileDownloadLog.Update("CriticalMassMediaAppID", fileDownloadLog.CriticalMassMediaAppID);
                        

                        addFile.Update("PersonnelFileDownloadID", fileDownloadLog.PersonnelFileDownloadID);

                        uploadFileCounter++;
                        break;
                    }
                }
            }

            // RETURN A MESSAGE.
            if (uploadFileCounter > 0)
            {
                return CMM.JSON.jsonWrite(true, "File Uploaded Success");
            }
            else
            {
                return CMM.JSON.jsonWrite(false, "Upload Failed");
            }
        }


        /*******************************************************************************************************/
        /*******************************************************************************************************/
        public static bool Access(Personnel personnel)
        {
            //let's check if the app is turned off
            #region
            CMM.CriticalMassMediaApp cmmApp = new CriticalMassMediaApp(ArtistTestingReport.CriticalMassMediaAppID);
            if (cmmApp.TurnOffApplication)
            {
                return false;
            }
            #endregion

            if ((personnel.GlobalAccess) || (personnel.ArtistResearchAllAccess))
            {
                return true;
            }

            return false;
        }
        /*******************************************************************************************************/

        public static ArtistTestingReport[] FullPermissionList(Personnel personnel)
        {

            ArtistTestingReport[] reportList = List();

            if ((personnel.AllAccess) || (personnel.ArtistResearchAllAccess))
            {
                return reportList;
            }
           
            return reportList;

        }


    }
}
