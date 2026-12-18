using System;
using System.Data;

namespace CMM
{
    public class NetbaseSocialMedia
    {

        //for updating
        /*************************************************************************/
        private const int CriticalMassMediaAppID = 155;
        private const int MasterNetBaseSocialMediaID = 445;
        /*************************************************************************/

        /*************************************************************************/
        public int NetBaseSocialMediaID = 0;
        public int VersionNumber = 0;
         public string StationCalls = "";
        public string FacebookAccount = "";
        public string InstagramAccount = "";
         public string TwitterAccount = "";
         public string SnapChatAccount = "";
         public string TikTokAccount = "";
         public string DateRemoved = "";
         public string RemovedBy = "";
         public string DateAdded = "";
        public string AddedBy = "";
        /*************************************************************************/

        /*************************************************************************/
        public NetbaseSocialMedia() { }

        public NetbaseSocialMedia(int netBaseSocialMediaID)
        {
            string localFunction = "NetbaseSocialMedia(NetBaseSocialMediaID)";

            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;

            try
            {

                data.StoredProcedure = "NetbaseSocialMedia_Process";
                data.AddParam("@Type", "netbase-socialmedia-information");
                data.AddParam("@NetBaseSocialMediaID", netBaseSocialMediaID);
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
                log.AddNote("NetBaseSocialMediaID", NetBaseSocialMediaID);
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
            try
            {
                this.NetBaseSocialMediaID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "NetBaseSocialMediaID", function));
                this.VersionNumber = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "VersionNumber", function));
                this.StationCalls = DatabaseConnect.DataRowField(row, "StationCalls", function);
                this.FacebookAccount = DatabaseConnect.DataRowField(row, "FacebookAccount", function);
                this.InstagramAccount = DatabaseConnect.DataRowField(row, "InstagramAccount", function);
                this.TwitterAccount = DatabaseConnect.DataRowField(row, "TwitterAccount", function);
                this.SnapChatAccount = DatabaseConnect.DataRowField(row, "SnapChatAccount", function);
                this.TikTokAccount = DatabaseConnect.DataRowField(row, "TikTokAccount", function);
                this.DateRemoved = DatabaseConnect.DataRowField(row, "DateRemoved", function);
                this.RemovedBy = DatabaseConnect.DataRowField(row, "RemovedBy", function);
                this.DateAdded = DatabaseConnect.DataRowField(row, "DateAdded", function);
                this.AddedBy = DatabaseConnect.DataRowField(row, "AddedBy", function);

            }
            catch (Exception ex)
            {
                Log log = new Log("NetbaseSocialMedia.LoadRecord(" + function + ")", Functions.WebsiteRootLocation());
                log.AddNote("Error", ex.Message);
                log.sendEmail = true;
                log.ErrorLog();
                
            }
        }
        /*************************************************************************/

        /*************************************************************************/
        public void Update(string fieldName, object fieldValue, bool trackChanges = false)
        {
            CMM.Data.UpdateField(CMM.NetbaseSocialMedia.MasterNetBaseSocialMediaID, fieldName, this.NetBaseSocialMediaID, fieldValue, trackChanges);
        }
        public static string Update(int netBaseSocialMediaID, string fieldName, object fieldValue, bool trackChanges = false)
        {
            NetbaseSocialMedia netbaseSocialMedia = new NetbaseSocialMedia(netBaseSocialMediaID);
            netbaseSocialMedia.Update(fieldName, fieldValue, trackChanges);
            return CMM.JSON.jsonWrite(true, "success");
        }
        public string Add()
        {
            DatabaseConnect data = new DatabaseConnect();
            CMM.CriticalMassMediaApp cmmApp = new CMM.CriticalMassMediaApp(NetbaseSocialMedia.CriticalMassMediaAppID);
            cmmApp.LoadHelpList();

            if (string.IsNullOrEmpty(this.StationCalls))
            {
                string message = cmmApp.GetHelpText(1481, false);
                return CMM.JSON.jsonWrite(false, message);
            }

            try
            {               
                data.StoredProcedure = "NetbaseSocialMedia_Process";
                data.AddParam("@Type", "netbase-socialmedia-add");
                data.AddParam("@StationCalls", this.StationCalls);
                data.AddParam("@VersionNumber", GetVersionNumber());
                data.AddParam("@UserName", Functions.CurrentUser());
                this.NetBaseSocialMediaID = data.NewID(true);
            }
            catch (Exception ex)
            {
                return CMM.JSON.jsonWrite(false, "There was a problem: " + ex.Message);
            }
            finally
            {
                data.Dispose();
            }

            if (this.NetBaseSocialMediaID > 0)
            {
                if (!string.IsNullOrEmpty(this.FacebookAccount))
                {
                    this.Update("FacebookAccount", this.FacebookAccount);
                }
                if (!string.IsNullOrEmpty(this.InstagramAccount))
                {
                    this.Update("InstagramAccount", this.InstagramAccount);
                }
                if (!string.IsNullOrEmpty(this.TwitterAccount))
                {
                    this.Update("TwitterAccount", this.TwitterAccount);
                }
                if (!string.IsNullOrEmpty(this.SnapChatAccount))
                {
                    this.Update("SnapChatAccount", this.SnapChatAccount);
                }
                if (!string.IsNullOrEmpty(this.TikTokAccount))
                {
                    this.Update("TikTokAccount", this.TikTokAccount);
                }

                string successMessage = cmmApp.GetHelpText(1482,false);
                return CMM.JSON.jsonWrite(true, Functions.cmm_javascript(successMessage));
            }
            else
            {
                string errorMessage = cmmApp.GetHelpText(1483,false);
                return CMM.JSON.jsonWrite(false, Functions.cmm_javascript(errorMessage));
            }

        }
        public static string Remove(int netBaseSocialMediaID)
        {
            CMM.NetbaseSocialMedia netbaseSocialMedia = new CMM.NetbaseSocialMedia(netBaseSocialMediaID);
            return netbaseSocialMedia.Remove();
        }
         public string Remove()
        {
            DatabaseConnect data = new DatabaseConnect();

            if (this.NetBaseSocialMediaID == 0)
            {
                return CMM.JSON.jsonWrite(false, "Can't remove this record");
            }

            if (string.IsNullOrEmpty(this.DateRemoved))
            {
                this.Update("DateRemoved", "getdate()");
                this.Update("RemovedBy", Functions.CurrentUser());
            }
            return CMM.JSON.jsonWrite(true, "success");
        }        
     


        /*************************************************************************/

        /*************************************************************************/
        public static int GetVersionNumber()
        {
            int versionNumber = Functions.cmm_cint(GlobalSettings.GetValue(228));
            return versionNumber;
        }
        public static NetbaseSocialMedia[] List()
        {
            string localFunction = "NetbaseSocialMedia.List()";

            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            NetbaseSocialMedia[] theList = new NetbaseSocialMedia[0];
            int counter = 0;
            try
            {

                data.StoredProcedure = "NetbaseSocialMedia_Process";
                data.AddParam("@Type", "netbase-socialmedia-list");
                data.AddParam("@VersionNumber", GetVersionNumber());
                dt = data.GetData(true, localFunction);
                theList = new NetbaseSocialMedia[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    theList[counter] = new NetbaseSocialMedia();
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
    
        /*************************************************************************/

        public class Excel
        {

            public static string ProcessingFolder()
            {
                int personnelID = Functions.ConnectUserID();

                string folderPath = "";
                folderPath = Globals.ClientSaveAsPath() + personnelID + "\\";
                Functions.DirectoryCreate(folderPath);

                //get the folder name
                CMM.CriticalMassMediaApp cmmApp = new CriticalMassMediaApp(NetbaseSocialMedia.CriticalMassMediaAppID);
                folderPath += cmmApp.DownloadFileTypeFolder + "\\";
                Functions.DirectoryCreate(folderPath);

                return folderPath;
            }
           
            public static CMM.FileDownloadLog CreateExcel()
            {
                NetbaseSocialMedia[] theList = NetbaseSocialMedia.List();

                //initialize the excel file
                //create folder and file name
                string dateTimeStamp = Functions.DateTimeStamp(true);

                //get main processing folder
                string folderName = ProcessingFolder();

                string fileName = "NetBaseSocialMedia_" + dateTimeStamp + ".xlsx";

                //create full folder
                string fullFileName = folderName + fileName;

                CMM.CMMExcel cmmExcelFile = new CMMExcel(fullFileName, false);

                cmmExcelFile.FreezeHeader();

                int personnelID = Functions.ConnectUserID();

                CMM.FileDownloadLog downloadLog = new CMM.FileDownloadLog();
                downloadLog = CMM.FileDownloadLog.Add(personnelID);

                downloadLog.CriticalMassMediaAppID = NetbaseSocialMedia.CriticalMassMediaAppID;
                downloadLog.Update("CriticalMassMediaAppID", downloadLog.CriticalMassMediaAppID);

                downloadLog.FileName = fileName;
                downloadLog.Update("FileName", downloadLog.FileName);


                int columnIndex = -1;


                //add headers
                #region
                columnIndex++;
                cmmExcelFile.WriteCellDataHeader(columnIndex, "Station", "Station");

                columnIndex++;
                cmmExcelFile.WriteCellDataHeader(columnIndex, "Facebook", "socialmedia", 250);

                columnIndex++;
                cmmExcelFile.WriteCellDataHeader(columnIndex, "Instagram", "socialmedia",250);

                columnIndex++;
                cmmExcelFile.WriteCellDataHeader(columnIndex, "Twitter", "socialmedia",250);

                columnIndex++;
                cmmExcelFile.WriteCellDataHeader(columnIndex, "Snapchat", "socialmedia", 250);

                columnIndex++;
                cmmExcelFile.WriteCellDataHeader(columnIndex, "TikTok", "socialmedia", 250);

                #endregion

                int rowIndex = 0;
                for (int counter = 0; counter < theList.Length; counter++)
                {
                    CMM.NetbaseSocialMedia netbaseSocialMedia = theList[counter];

                    //new row
                    rowIndex++;
                    columnIndex = -1;

                    columnIndex++;
                    cmmExcelFile.WriteCellData(rowIndex, columnIndex, netbaseSocialMedia.StationCalls);

                    columnIndex++;
                    cmmExcelFile.WriteCellData(rowIndex, columnIndex, netbaseSocialMedia.FacebookAccount);

                    columnIndex++;
                    cmmExcelFile.WriteCellData(rowIndex, columnIndex, netbaseSocialMedia.InstagramAccount);

                    columnIndex++;
                    cmmExcelFile.WriteCellData(rowIndex, columnIndex, netbaseSocialMedia.TwitterAccount);

                    columnIndex++;
                    cmmExcelFile.WriteCellData(rowIndex, columnIndex, netbaseSocialMedia.SnapChatAccount);

                    columnIndex++;
                    cmmExcelFile.WriteCellData(rowIndex, columnIndex, netbaseSocialMedia.TikTokAccount);

                }
                cmmExcelFile.Save();

                return downloadLog;
            }
        }
    }
}
