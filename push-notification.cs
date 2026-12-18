using System;
using System.IO;
using System.Data;

namespace CMM
{
    public class PushNotificationIHeart
    {
        /*************************************************************************/
        private const int CriticalMassMediaAppID = 157;
        /*************************************************************************/
        /*************************************************************************/
        public const int MasterTableID = 449;
        /*************************************************************************/

        //fields setup
        /*************************************************************************/
        public int PushNotificationFileListID = 0;
        public string FileDescription = "";
        public string FileName = "";
        public bool WeeklyReport = false;
         public string DateAdded = "";
        public string AddedBy = "";
         public string DateRemoved = "";
         public string RemovedBy = "";
        public int PersonnelFileDownloadID = 0;

        /*************************************************************************/

        /*************************************************************************/
        public PushNotificationIHeart() { }
        public PushNotificationIHeart(int pushNotificationFileListID)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            string localFunction = "PushNotificationIHeart(int)";
            try
            {

                data.StoredProcedure = "PushNotificationIHeart_Process";
                data.AddParam("@Type", "push-notification-iheart-information");
                data.AddParam("@pushNotificationFileListID", pushNotificationFileListID);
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
            string localFunction = "MediabaseFormat.LoadRecord(" + function + ")";
            try
            {
                this.PushNotificationFileListID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "PushNotificationFileListID", localFunction));
                this.FileDescription = DatabaseConnect.DataRowField(row, "FileDescription", localFunction);
                this.FileName = DatabaseConnect.DataRowField(row, "FileName", localFunction);
                this.WeeklyReport = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "WeeklyReport", localFunction));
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
            CMM.Data.UpdateField(PushNotificationIHeart.MasterTableID, fieldName, this.PushNotificationFileListID, fieldValue);
        }
        public static void Update(int pushNotificationFileListID, string fieldName, object fieldValue, bool trackChanges = false)
        {
            PushNotificationIHeart  pushNotificationIHeart = new PushNotificationIHeart(pushNotificationFileListID);
            pushNotificationIHeart.Update(fieldName, fieldValue, trackChanges);
        }
        public string Add()
        {
            DatabaseConnect data = new DatabaseConnect();
            try
            {
                data.StoredProcedure = "PushNotificationIHeart_Process";
                data.AddParam("@Type", "push-notification-iheart-add");
                data.AddParam("@FileDescription", this.FileDescription);
                data.AddParam("@FileName", this.FileName);
                data.AddParam("@WeeklyReport", Functions.CBoolToNumber(this.WeeklyReport));
                data.AddParam("@UserName", Functions.CurrentUser());
                this.PushNotificationFileListID = data.NewID(true);
            }
            catch (Exception ex)
            {
                return CMM.JSON.jsonWrite(false, "There was a problem: " + ex.Message);
            }
            finally
            {
                data.Dispose();
            }

            return CMM.JSON.jsonWrite(true, this.PushNotificationFileListID.ToString());
        }
        public void Remove()
        {
            this.Update("DateRemoved", "getdate()");
            this.Update("RemovedBy", Functions.CurrentUser());
        }
        /*************************************************************************/

        /*************************************************************************/
        public static PushNotificationIHeart[] List(bool weeklyReport)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            PushNotificationIHeart[] list = null;
            int counter = 0;
            string localFunction = "PushNotificationIHeart.List()";

            try
            {
                data.StoredProcedure = "PushNotificationIHeart_Process";
                data.AddParam("@Type", "push-notification-iheart-list");
                data.AddParam("@WeeklyReport", Functions.CBoolToNumber(weeklyReport));
                dt = data.GetData(true, localFunction);
                list = new PushNotificationIHeart[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    list[counter] = new PushNotificationIHeart();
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



        public string GetDownloadLink()
        {
            string link = "";

            if (this.PersonnelFileDownloadID > 0)
            {
                CMM.FileDownloadLog fileDownloadLog = new CMM.FileDownloadLog(this.PersonnelFileDownloadID);
                link = fileDownloadLog.CreateDownloadLink(FileDownloadLog.DOWNLOAD_TYPE_ICON);
            }

            return link;

        }
        /*******************************************************************************************************/

        /*******************************************************************************************************/
        public static bool Access(Personnel personnel)
        {
            //let's check if the app is turned off
            #region
            CMM.CriticalMassMediaApp cmmApp = new CriticalMassMediaApp(PushNotificationIHeart.CriticalMassMediaAppID);
            if (cmmApp.TurnOffApplication)
            {
                return false;
            }
            #endregion

            if ((personnel.GlobalAccess) || (personnel.PushNotificationsReportAllAccess))
            {
                return true;
            }

            return false;
        }
        /*******************************************************************************************************/

        /*******************************************************************************************************/
        public static string UploadFilePath()
        {
            string path = GlobalSettings.GetValue(452);
            Functions.DirectoryCreate(path);
            return path;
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
                    fileName = Functions.cmm_cstr(fileName);
                    fileName = Functions.cmm_replace(fileName, " ", "_");

                    string fullPath = uploadPath + fileName;

                    Functions.FileRemove(fullPath);

                    // CHECK IF THE SELECTED FILE(S) ALREADY EXISTS IN FOLDER. (AVOID DUPLICATE)
                    if (!File.Exists(fullPath))
                    {
                        // SAVE THE FILES IN THE FOLDER.
                        uploadedFile.SaveAs(fullPath);

                        PushNotificationIHeart addFile = new PushNotificationIHeart();
                        addFile.FileDescription = fileDescription;
                        addFile.FileName = fileName;
                        addFile.WeeklyReport = Functions.FormDataBool("WeeklyReport");
                        addFile.Add();

                        FileDownloadLog fileDownloadLog = FileDownloadLog.Add(0);
                        fileDownloadLog.Update("ReportID", addFile.PushNotificationFileListID);
                        fileDownloadLog.Update("FileName", fileName);
                        fileDownloadLog.Update("CriticalMassMediaAppID", CMM.PushNotificationIHeart.CriticalMassMediaAppID);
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
     

    }
}
