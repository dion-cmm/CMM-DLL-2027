using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.IO;

namespace CMM
{
    public class AdminDocuments
    {
        //for updating
        private int MasterTableID = 129;

        //database fields
        public int DocumentID = 0;
        public string FileName = "";
        public string FileDescription = "";
        public string DateAdded = "";
        public string AddedBy = "";
        public string DateRemoved = "";
        public string RemovedBy = "";

        public AdminDocuments() { }
        public AdminDocuments(int documentID)
        {
            string localFunction = "AdminDocuments(int)";
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;

            try
            {

                data.StoredProcedure = "AdminDocument_Process";
                data.AddParam("@Type", "admin-document-information");
                data.AddParam("@DocumentID", documentID);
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
                log.AddNote("DocumentID", documentID);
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
            string localFunction = "AdminDocuments(" + function + ")";
            try
            {
                this.DocumentID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "DocumentID", function));
                this.FileName = DatabaseConnect.DataRowField(row, "FileName", function);
                this.FileDescription = DatabaseConnect.DataRowField(row, "FileDescription", function);
                this.DateAdded = DatabaseConnect.DataRowField(row, "DateAdded", function);
                this.AddedBy = DatabaseConnect.DataRowField(row, "AddedBy", function);
                this.DateRemoved = DatabaseConnect.DataRowField(row, "DateRemoved", function);
                this.RemovedBy = DatabaseConnect.DataRowField(row, "RemovedBy", function);
            }

            catch (Exception ex)
            {
                Log log = new Log(localFunction, Functions.WebsiteRootLocation());
                log.AddNote("Error", ex.Message);
                log.sendEmail = true;
                log.ErrorLog();

            }
        }
        public void Add()
        {
            string localFunction = "AdminDocuments.Add()";
            DatabaseConnect data = new DatabaseConnect();

            try
            {

                data.StoredProcedure = "AdminDocument_Process";
                data.AddParam("@Type", "admin-document-add");
                data.AddParam("@UserName", Functions.CurrentUser());
                this.DocumentID = data.NewID(true);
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
                data.Dispose();
            }


        }
        public void Update(string fieldName, object fieldValue, bool trackChanges = false)
        {
            string previousValue = "";
            string fieldLabel = fieldName;

            if (trackChanges)
            {
                previousValue = this.Get(fieldName);
            }

            CMM.Data.UpdateField(this.MasterTableID, fieldName, this.DocumentID, fieldValue);
        }
        public static void Update(int documentID, string fieldName, object fieldValue, bool trackChanges = false)
        {
            AdminDocuments document = new AdminDocuments(documentID);
            document.Update(fieldName, fieldValue, trackChanges);
        }
        public string Get(string fieldName)
        {
            return AdminDocuments.Get(this.DocumentID, fieldName);
        }
        public static string Get(int fieldID, string fieldName)
        {
            AdminDocuments temp = new AdminDocuments();

            return CMM.Data.GetData(temp.MasterTableID, fieldName, fieldID);
        }
        public string Remove()
        {
            this.Update("DateRemoved", "getdate()");
            this.Update("RemovedBy", Functions.CurrentUser());

            return JSON.jsonWrite(true, "success");
        }
        public string UpdateProcess()
        {
            this.Update("FileDescription", this.FileDescription);
            return JSON.jsonWrite(true, "success");
        }

        public static string Upload()
        {
            int iUploadedCnt = 0;
            string fileDescription = CMM.Functions.FormData("FileDescription");

            // DEFINE THE PATH WHERE WE WANT TO SAVE THE FILES.
            string sPath = Globals.IntranetDocumentsPath();
            System.Web.HttpFileCollection hfc = System.Web.HttpContext.Current.Request.Files;

            // CHECK THE FILE COUNT.
            for (int iCnt = 0; iCnt <= hfc.Count - 1; iCnt++)
            {
                System.Web.HttpPostedFile hpf = hfc[iCnt];

                if (hpf.ContentLength > 0)
                {
                    string fileName = Path.GetFileName(hpf.FileName);
                    string fullPath = sPath + fileName;

                    /* delete if it exists */
                    Functions.FileRemove(fullPath);

                    // CHECK IF THE SELECTED FILE(S) ALREADY EXISTS IN FOLDER. (AVOID DUPLICATE)
                    if (!File.Exists(fullPath))
                    {
                        // SAVE THE FILES IN THE FOLDER.
                        hpf.SaveAs(fullPath);
                        iUploadedCnt++;

                        AdminDocuments document = new AdminDocuments();
                        document.Add();
                        document.Update("FileName", fileName);
                        document.Update("FileDescription", fileDescription);

                        break;
                    }
                }
            }

            // RETURN A MESSAGE.
            if (iUploadedCnt > 0)
            {
                return iUploadedCnt + " File(s) Uploaded Successfully";
            }
            else
            {
                return "Upload Failed";
            }
        }
        public static AdminDocuments[] List()
        {
            string localFunction = "AdminDocuments.List()";
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            AdminDocuments[] theList = new AdminDocuments[0];
            int counter = 0;
            try
            {

                data.StoredProcedure = "AdminDocument_Process";
                data.AddParam("@Type", "admin-document-list");
                dt = data.GetData(true, localFunction);
                theList = new AdminDocuments[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    theList[counter] = new AdminDocuments();
                    theList[counter].LoadRecord(row, localFunction);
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
                data.Dispose();
            }

            return theList;
        }
    }

}
