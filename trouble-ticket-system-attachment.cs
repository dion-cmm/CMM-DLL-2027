using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data
    ;

namespace CMM
{
    public class TroubleTicketSystemAttachment
    {
        /*************************************************************************/
        public const int MasterTableID = 580;
        /*************************************************************************/

        /*************************************************************************/
        public int TroubleTicketSystemAttachmentID = 0;
        public int TroubleTicketSystemID = 0;
        public int PersonnelFileDownloadID = 0;
        public string FileName = "";
        public string DateAdded = "";
        public string AddedBy = "";
        public string DateRemoved = "";
        public string RemovedBy = "";

        /*************************************************************************/
        public TroubleTicketSystemAttachment()
        {
        }
        public TroubleTicketSystemAttachment(int troubleTicketSystemAttachmentID)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            string localFunction = "TroubleTicketSystemAttachment(int)";
            try
            {

                data.StoredProcedure = "TroubleTicketSystemAttachment_Process";
                data.AddParam("@Type", "trouble-ticket-system-attachment-information");
                data.AddParam("@TroubleTicketSystemAttachmentID", troubleTicketSystemAttachmentID);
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
            string localFunction = "TroubleTicketSystemAttachment.LoadRecord(" + function + ")";
            try
            {
                this.TroubleTicketSystemAttachmentID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "TroubleTicketSystemAttachmentID", localFunction));
                this.TroubleTicketSystemID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "TroubleTicketSystemID", localFunction));
                this.PersonnelFileDownloadID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "PersonnelFileDownloadID", localFunction));
                this.FileName = DatabaseConnect.DataRowField(row, "FileName", localFunction);
                this.DateAdded = DatabaseConnect.DataRowField(row, "DateAdded", localFunction);
                this.AddedBy = DatabaseConnect.DataRowField(row, "AddedBy", localFunction);
                this.DateRemoved = DatabaseConnect.DataRowField(row, "DateRemoved", localFunction);
                this.RemovedBy = DatabaseConnect.DataRowField(row, "RemovedBy", localFunction);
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
            CMM.Data.UpdateField(TroubleTicketSystemAttachment.MasterTableID, fieldName, this.TroubleTicketSystemAttachmentID, fieldValue);
        }
        public static void Update(int troubleTicketSystemAttachmentID, string fieldName, object fieldValue, bool trackChanges = false)
        {
            TroubleTicketSystemAttachment record = new TroubleTicketSystemAttachment(troubleTicketSystemAttachmentID);
            record.Update(fieldName, fieldValue, trackChanges);
        }
        public string Add()
        {
            DatabaseConnect data = new DatabaseConnect();

            try
            {
                data.StoredProcedure = "TroubleTicketSystemAttachment_Process";
                data.AddParam("@Type", "trouble-ticket-system-attachment-add");
                data.AddParam("@TroubleTicketSystemID", this.TroubleTicketSystemID);
                data.AddParam("@FileName", this.FileName);
                data.AddParam("@UserName", Functions.CurrentUser());
                this.TroubleTicketSystemAttachmentID = data.NewID(true);
            }
            catch (Exception ex)
            {
                return CMM.JSON.jsonWrite(false, "There was a problem: " + ex.Message);
            }
            finally
            {
                data.Dispose();
            }

            return CMM.JSON.jsonWrite(true, this.TroubleTicketSystemAttachmentID.ToString());
        }
        public string Remove()
        {
            this.Update("DateRemoved", "getdate()");
            this.Update("RemovedBy", Functions.CurrentUser());
            return CMM.JSON.jsonWrite(true, this.TroubleTicketSystemAttachmentID.ToString());
        }
        public static string Remove(int troubleTicketSystemAttachmentID)
        {
            TroubleTicketSystemAttachment TroubleTicketSystemAttachment = new TroubleTicketSystemAttachment(troubleTicketSystemAttachmentID);
            return TroubleTicketSystemAttachment.Remove();
        }

        public string DownloadLink()
        {
            CMM.CriticalMassMediaApp cmmApp = new CriticalMassMediaApp();
            CMM.FileDownloadLog fileDownloadLog = new FileDownloadLog(this.PersonnelFileDownloadID);

            string linkName = this.FileName + " ("+ Functions.cmm_date(this.DateAdded)  + ")";

            string fileLink = fileDownloadLog.CreateDownloadLink(FileDownloadLog.DOWNLOAD_TYPE_EMAIL, linkName);

            return fileLink;



        }
        public string FullFilePath()
        {
            string fullFilePath = GlobalSettings.GetValue(424);
            fullFilePath += this.TroubleTicketSystemID + "\\";
            fullFilePath += this.FileName;

            return fullFilePath;
        }
        /*************************************************************************/

        /*************************************************************************/
        public static TroubleTicketSystemAttachment[] List(int troubleTicketSystemID)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            TroubleTicketSystemAttachment[] list = null;
            int counter = 0;
            string localFunction = "TroubleTicketSystemAttachment.List()";

            try
            {

                data.StoredProcedure = "TroubleTicketSystemAttachment_Process";
                data.AddParam("@Type", "trouble-ticket-system-attachment-list");
                data.AddParam("@TroubleTicketSystemID", troubleTicketSystemID);
                dt = data.GetData(true, localFunction);
                list = new TroubleTicketSystemAttachment[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    list[counter] = new TroubleTicketSystemAttachment();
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
                //*****************************************************

                //*****************************************************
                dt.Dispose();
                data.Dispose();
            }

            return list;
        }
  
        /*************************************************************************/
    }
}
