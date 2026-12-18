using System;
using System.Data;
using System.IO;

namespace CMM
{

    public class KnowledgeBaseImage
    {

        #region
        private int MasterTableID = 525;


        public int KnowledgeBaseImageID = 0;
        public string FileName = "";
        public string DateAdded = "";
        public string AddedBy = "";
        public string DateRemoved = "";
        public string RemovedBy = "";
        #endregion


        #region
        public KnowledgeBaseImage()
        {

        }
        public KnowledgeBaseImage(int knowledgeBaseImageID)
        {
            string localFunction = "KnowledgeBaseImage()";
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;

            try
            {

                data.StoredProcedure = "KnowledgebaseImage_Processes";
                data.AddParam("@Type", "knowledge-base-image-information");
                data.AddParam("@KnowledgeBaseImageID", knowledgeBaseImageID);
                dt = data.GetData(true, localFunction);

                foreach (DataRow row in dt.Rows)
                {
                    this.LoadRecord(row);
                    break;
                }
            }
            catch (Exception ex)
            {
                Log log = new Log(localFunction, Functions.WebsiteRootLocation());
                log.AddNote("knowledgeBaseImageID", knowledgeBaseImageID);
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
        #endregion


        #region

        private void LoadRecord(DataRow row)
        {
            string localFunction = "KnowledgeBaseImage.LoadRecord";
            try
            {

                this.KnowledgeBaseImageID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "KnowledgeBaseImageID"));
                this.FileName = DatabaseConnect.DataRowField(row, "FileName");
                this.DateAdded = DatabaseConnect.DataRowField(row, "DateAdded");
                this.AddedBy = DatabaseConnect.DataRowField(row, "AddedBy");
                this.DateRemoved = DatabaseConnect.DataRowField(row, "DateRemoved");
                this.RemovedBy = DatabaseConnect.DataRowField(row, "RemovedBy");

            }
            catch (Exception ex)
            {
                Log log = new Log(localFunction, Functions.WebsiteRootLocation());
                log.AddNote("Error", ex.Message);
                log.sendEmail = true;
                log.ErrorLog();

            }
        }
        public void Update(string fieldName, object fieldValue, bool trackChanges = false)
        {
            CMM.Data.UpdateField(this.MasterTableID, fieldName, this.KnowledgeBaseImageID, fieldValue, trackChanges);
        }
        public static string Update(int knowledgeBaseImageID, string fieldName, object fieldValue, bool trackChanges = false)
        {
            KnowledgeBaseImage kbImage = new KnowledgeBaseImage(knowledgeBaseImageID);
            kbImage.Update(fieldName, fieldValue, trackChanges);
            return CMM.JSON.jsonWrite(true, "success");
        }

        public string Add()
        {
            DatabaseConnect data = new DatabaseConnect();

            if (string.IsNullOrEmpty(this.FileName))
            {
                return CMM.JSON.jsonWrite(false, "You need to enter a file name");
            }

            try
            {

                data.StoredProcedure = "KnowledgebaseImage_Processes";
                data.AddParam("@Type", "knowledge-base-image-add");
                data.AddParam("@FileName", this.FileName);
                data.AddParam("@UserName", Functions.CurrentUser());
                this.KnowledgeBaseImageID = data.NewID(true);
            }
            catch (Exception ex)
            {
                return CMM.JSON.jsonWrite(false, "There was a problem: " + ex.Message);
            }
            finally
            {
                data.Dispose();
            }

            if (this.KnowledgeBaseImageID > 0)
            {
                return CMM.JSON.jsonWrite(true, this.KnowledgeBaseImageID.ToString());
            }
            else
            {
                return CMM.JSON.jsonWrite(false, "There was a problem Adding Image");
            }

        }
        public static string Remove(int knowledgeBaseImageID)
        {
            CMM.KnowledgeBaseImage kbImage = new CMM.KnowledgeBaseImage(knowledgeBaseImageID);
            return kbImage.Remove();
        }
        public string Remove()
        {
            this.Update("DateRemoved", "getdate()");
            this.Update("RemovedBy", Functions.CurrentUser());

            return CMM.JSON.jsonWrite(true, "success");
        }
      
        public static string ImageLink(int knowledgeBaseImageID)
        {
            KnowledgeBaseImage image = new KnowledgeBaseImage(knowledgeBaseImageID);

            string imageLink = "<img class='img-fluid' src=\"" + Functions.WebsiteRootLocation() + "vd-Documents/KB_Images/" + image.FileName + "\"></img>";
            return imageLink;

        }
        public static string EmbedImage(string fieldData)
        {

            bool imageFound = true;

            while (imageFound)
            {
                int findPosition = Functions.FindStringLocation(fieldData, "{IMG_");
                int endPosition = -1;
                if (findPosition > 0)
                {
                    //now we need to find the end }
                    for (int charCounter = findPosition + 1; charCounter < fieldData.Length; charCounter++)
                    {
                        char checkString = fieldData[charCounter];

                        if (checkString.ToString() == "}")
                        {
                            endPosition = charCounter;
                            break;
                        }
                    }
                    findPosition++;
                    int totalLegth = endPosition - findPosition +2;

                    string imageTag = CMM.Functions.cmm_mid(fieldData, findPosition, totalLegth);

                    string findImageNumber = Functions.cmm_replace(imageTag, "{IMG_","");
                    findImageNumber = Functions.cmm_replace(findImageNumber, "}","");
                    int imageNumber = Functions.cmm_cint(findImageNumber);

                    string imageLink = ImageLink(imageNumber);

                   
                    fieldData = Functions.cmm_replace(fieldData, imageTag, imageLink);

                }
                else
                {
                    imageFound = false;
                }
            }

            return fieldData;
        }
        public static KnowledgeBaseImage[] List()
        {
            string localFunction = "KnowledgeBaseImage.List()";

            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            KnowledgeBaseImage[] imageList = new KnowledgeBaseImage[0];
            int counter = 0;
            try
            {

                data.StoredProcedure = "KnowledgebaseImage_Processes";
                data.AddParam("@Type", "knowledge-base-image-list");
                dt = data.GetData(true, localFunction);
                imageList = new KnowledgeBaseImage[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    imageList[counter] = new KnowledgeBaseImage();
                    imageList[counter].LoadRecord(row);
                    counter++;
                }
            }
            catch
            {

            }
            finally
            {
                data.Dispose();
            }

            return imageList;

        }



        public static string Upload()
        {
            int iUploadedCnt = 0;

            // DEFINE THE PATH WHERE WE WANT TO SAVE THE FILES.
            string sPath = Globals.IntranetDocumentsPath();
            sPath += "KB_Images\\";
            Functions.DirectoryCreate(sPath);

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
                        iUploadedCnt = iUploadedCnt + 1;

                        KnowledgeBaseImage image = new KnowledgeBaseImage();
                        image.FileName = hpf.FileName;
                        image.Add();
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
        #endregion

    }
}
