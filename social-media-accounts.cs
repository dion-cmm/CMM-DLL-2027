using System;
using System.Data;
using System.IO;

namespace CMM
{
    public class SocialMediaAccount
    {
        /*************************************************************************/
        public const int CriticalMassMediaAppID = 26;
        /*************************************************************************/

        //****************************************************************************************************************       
        public const int MasterTableID = 337;
        //****************************************************************************************************************

        //****************************************************************************************************************
        //*delete     public string SocialMediaHandle = "";  
        //*delete  public int NumFollowers = 0;
        //*delete    public int MappingID = 0;
        //*delete     public string MappingName = "";
        //* public string SocialNameTalentIsOn = "";
        //*delete  public string InstagramID = "";
        //*delete   public string FacebookSourceID = "";
        //*delete  public string TwitterID = "";
        //*delete - 3.2.22    public string GooglePlusLink = "";
        //*delete 34.32 public string GooglePlusName = "";
        //*delete public string TumblrURL = "";
        //*delete  public string PinterestUserName = "";
        //*delete  public string PinterestID = "";

        public int SocialMediaAccountID = 0;
        public string SocialMediaAccountName = "";
        public int SocialMediaPlatformID = 0;
        public int StationID = 0;
        public int DayPartGeneralID = 0;
        public int SocialMediaAccountCategoryID = 0;

        public string FacebookURL = "";
        public string FacebookName = "";
        public int FacebookFollowers = 0;

        public string TwitterURL = "";
        public string TwitterUsername = "";
        public int TwitterFollowers = 0;

        //*delete  public string InstagramUsername = "";
        public string InstagramURL = "";
        public string InstagramName = "";
        public int InstagramFollowers = 0;

        public string YouTubeLink = "";
        public string YouTubeChannelName = "";
        public int YouTubeFollowers = 0;

        public string TikTokURL = "";
        public int TikTokFollowers = 0;

        public string TwitchURL = ""; //added 3.2.22
        public int TwitchFollowers = 0;

        public string DiscordUserName = ""; //added 3.2.22

        public string LastUpdated = "";
        public string LastViewed = "";
        public string LastApprovedDate = "";  //this will get cleared out each time there is a new check
        public string DeleteNotes = "";

        public string DateAdded = "";
        public string AddedBy = "";
        public string DateRemoved = "";
        public string RemovedBy = "";

        //****************************************************************************************************************

        //****************************************************************************************************************
        public SocialMediaAccount() { }
        public SocialMediaAccount(int socialMediaAccountID = 0)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            string localFunction = "SocialMediaAccount()";
            try
            {
                data.StoredProcedure = "SocialMediaAccount_Process";
                data.AddParam("@Type", "social-media-account-information");
                data.AddParam("@SocialMediaAccountID", socialMediaAccountID);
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
            string localFunction = "SocialMediaAccount.LoadRecord(" + function + ")";

            try
            {
                this.SocialMediaAccountID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "SocialMediaAccountID", function));
                this.SocialMediaAccountName = DatabaseConnect.DataRowField(row, "SocialMediaAccountName", function);
              //*delete  this.SocialMediaHandle = DatabaseConnect.DataRowField(row, "SocialMediaHandle", function);
                this.SocialMediaPlatformID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "SocialMediaPlatformID", function));
                this.StationID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "StationID", function));
                this.DayPartGeneralID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "DayPartGeneralID", function));
               //* this.NumFollowers = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "NumFollowers", function));
                this.DateAdded = DatabaseConnect.DataRowField(row, "DateAdded", function);
                this.AddedBy = DatabaseConnect.DataRowField(row, "AddedBy", function);
                this.DateRemoved = DatabaseConnect.DataRowField(row, "DateRemoved", function);
                this.RemovedBy = DatabaseConnect.DataRowField(row, "RemovedBy", function);
             //*   this.SocialNameTalentIsOn = DatabaseConnect.DataRowField(row, "SocialNameTalentIsOn", function);
                this.SocialMediaAccountCategoryID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "SocialMediaAccountCategoryID", function));

//*delete                this.MappingID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "MappingID", function));
          //*delete      this.MappingName = DatabaseConnect.DataRowField(row, "MappingName", function);

              //*delete  this.FacebookSourceID = DatabaseConnect.DataRowField(row, "FacebookSourceID", function);
                this.FacebookURL = DatabaseConnect.DataRowField(row, "FacebookURL", function);
                this.FacebookName = DatabaseConnect.DataRowField(row, "FacebookName", function);
                this.FacebookFollowers = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "FacebookFollowers", function));

                this.TwitterURL = DatabaseConnect.DataRowField(row, "TwitterURL", function);
                this.TwitterFollowers = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "TwitterFollowers", function));

                //*delete  this.TwitterID = DatabaseConnect.DataRowField(row, "TwitterID", function);
                this.TwitterUsername = DatabaseConnect.DataRowField(row, "TwitterUsername", function);
                
                this.InstagramURL = DatabaseConnect.DataRowField(row, "InstagramURL", function);
                this.InstagramFollowers = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "InstagramFollowers", function));
                //*delete   this.InstagramID = DatabaseConnect.DataRowField(row, "InstagramID", function);
                this.InstagramName = DatabaseConnect.DataRowField(row, "InstagramName", function);
                this.YouTubeLink = DatabaseConnect.DataRowField(row, "YouTubeLink", function);
                this.YouTubeChannelName = DatabaseConnect.DataRowField(row, "YouTubeChannelName", function);
                this.YouTubeFollowers = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "YouTubeFollowers", function));
                
                
                this.DiscordUserName = DatabaseConnect.DataRowField(row, "DiscordUserName", function);
                this.TwitchURL = DatabaseConnect.DataRowField(row, "TwitchURL", function);
                this.TwitchFollowers = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "TwitchFollowers", function));

                this.LastUpdated = DatabaseConnect.DataRowField(row, "LastUpdated", function);
                this.LastViewed = DatabaseConnect.DataRowField(row, "LastViewed", function);
                this.LastApprovedDate = DatabaseConnect.DataRowField(row, "LastApprovedDate", function);

                this.TikTokURL = DatabaseConnect.DataRowField(row, "TikTokURL", function);
                this.TikTokFollowers = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "TikTokFollowers", function));

                this.DeleteNotes = DatabaseConnect.DataRowField(row, "DeleteNotes", function);
            }
            catch (Exception ex)
            {
                Log log = new Log(localFunction, Functions.WebsiteRootLocation());
                log.AddNote("Error", ex.Message);
                log.sendEmail = true;
                log.ErrorLog();
                
            }
        }
        //****************************************************************************************************************

        //++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++             
        public void Update(string fieldName, object fieldValue, bool trackChanges = false)
        {
            CMM.Data.UpdateField(SocialMediaAccount.MasterTableID, fieldName, this.SocialMediaAccountID, fieldValue, trackChanges);
        }
        public static string Update(int socialMediaAccountID, string fieldName, object fieldValue, bool trackChanges = false)
        {
            SocialMediaAccount socialMediaAccount = new SocialMediaAccount(socialMediaAccountID);
            socialMediaAccount.Update(fieldName, fieldValue, trackChanges);
            return CMM.JSON.jsonWrite(true, "success");
        }
        //++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++             

        //++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++             
        public string Add()
        {
            DatabaseConnect data = new DatabaseConnect();
            string localFunction = "SocialMediaAccount.Add()";

            if (this.StationID == 0)
            {
                return CMM.JSON.jsonWrite(false, "Please select a station");
            }

            if (this.SocialMediaAccountCategoryID == 0)
            {
                return CMM.JSON.jsonWrite(false, "Please select a Category");
            }

            if (this.DayPartGeneralID == 0)
            {
                return CMM.JSON.jsonWrite(false, "Please select a Day Part");
            }

            if (string.IsNullOrEmpty(this.SocialMediaAccountName))
            {
                return CMM.JSON.jsonWrite(false, "Need to enter an Account Name");

            }
            try
            {

                data.StoredProcedure = "SocialMediaAccount_Process";
                data.AddParam("@Type", "social-media-account-add");
                data.AddParam("@StationID", this.StationID);
                data.AddParam("@UserName", Functions.CurrentUser());
                this.SocialMediaAccountID = data.NewID(true);
            }
            catch (Exception ex)
            {
                Log log = new Log(localFunction, Functions.WebsiteRootLocation());
                log.AddNote("Error", ex.Message);
                log.sendEmail = true;
                log.ErrorLog();
                
                return CMM.JSON.jsonWrite(false, "There was a problem: " + ex.Message);
            }
            finally
            {
                data.Dispose();
            }

            if (this.SocialMediaAccountID == 0)
            {
                return CMM.JSON.jsonWrite(false, "There was a problem adding record");
            }

            //update the rest
            this.Update("DayPartGeneralID", this.DayPartGeneralID);
            this.Update("SocialMediaAccountName", this.SocialMediaAccountName);
            this.Update("SocialMediaAccountCategoryID", this.SocialMediaAccountCategoryID);
            this.Update("FacebookURL", this.FacebookURL);
            this.Update("FacebookName", this.FacebookName);
            this.Update("FacebookFollowers", this.FacebookFollowers);

            this.Update("TwitterURL", this.TwitterURL);
            this.Update("TwitterUsername", this.TwitterUsername);
            this.Update("TwitterFollowers", this.TwitterFollowers);

            this.Update("InstagramURL", this.InstagramURL);
            this.Update("InstagramName", this.InstagramName);
            this.Update("InstagramFollowers", this.InstagramFollowers);

            this.Update("YouTubeLink", this.YouTubeLink);
            this.Update("YouTubeChannelName", this.YouTubeChannelName);
            this.Update("YouTubeFollowers", this.YouTubeFollowers);

            this.Update("TwitchURL", this.TwitchURL);
            this.Update("TwitchFollowers", this.TwitchFollowers);

            this.Update("TikTokURL", this.TikTokURL);
            this.Update("TikTokFollowers", this.TikTokFollowers);

            this.Update("DiscordUserName", this.DiscordUserName);

            return CMM.JSON.jsonWrite(true, this.SocialMediaAccountID.ToString());

        }
         public string Remove(string deleteNotes)
        {
            this.DeleteNotes = deleteNotes;

            if (string.IsNullOrEmpty(this.DeleteNotes))
            {
                CMM.CriticalMassMediaApp cmmApp = new CMM.CriticalMassMediaApp(SocialMediaAccount.CriticalMassMediaAppID);
                cmmApp.LoadHelpList();

                return CMM.JSON.jsonWrite(false, cmmApp.GetHelpText(1527));
            }

            this.Update("DateRemoved", "getdate()");
            this.Update("RemovedBy", Functions.CurrentUser());
            this.Update("DeleteNotes", this.DeleteNotes);
            return CMM.JSON.jsonWrite(true, "success");
        }
        public string Update()
        {



            this.Update("StationID", this.StationID);
            this.Update("DayPartGeneralID", this.DayPartGeneralID);
            this.Update("SocialMediaAccountName", this.SocialMediaAccountName);
            this.Update("SocialMediaAccountCategoryID", this.SocialMediaAccountCategoryID);
            
            this.Update("FacebookURL", this.FacebookURL);
            this.Update("FacebookName", this.FacebookName);
            this.Update("FacebookFollowers", this.FacebookFollowers);

            this.Update("TwitterURL", this.TwitterURL);
            this.Update("TwitterUsername", this.TwitterUsername);
            this.Update("TwitterFollowers", this.TwitterFollowers);

            this.Update("InstagramURL", this.InstagramURL);
            this.Update("InstagramName", this.InstagramName);
            this.Update("InstagramFollowers", this.InstagramFollowers);

            this.Update("YouTubeLink", this.YouTubeLink);
            this.Update("YouTubeChannelName", this.YouTubeChannelName);
            this.Update("YouTubeFollowers", this.YouTubeFollowers);

            this.Update("TwitchURL", this.TwitchURL);
            this.Update("TwitchFollowers", this.TwitchFollowers);

            this.Update("TikTokURL", this.TikTokURL);
            this.Update("TikTokFollowers", this.TikTokFollowers);

            this.Update("DiscordUserName", this.DiscordUserName);

            this.Update("LastUpdated", "getdate()");
            return CMM.JSON.jsonWrite(true, this.SocialMediaAccountID.ToString());

        }

        public static string MarkApproved(int socialMediaAccountID)
        {
            bool isChecked = Functions.FormDataBool("SocialMediaAccount" + socialMediaAccountID + "Approved");
            string returnMessage = "";
            
            if (isChecked)
            {
                SocialMediaAccount.Update(socialMediaAccountID,"LastApprovedDate", "getdate()");
                returnMessage = "<em>" + Functions.cmm_date(Functions.Today()) + "</em>";
                return CMM.JSON.jsonWrite(true, returnMessage);
            }
            else
            {
                returnMessage = "You need to check the box to confirm";
                return CMM.JSON.jsonWrite(false, returnMessage);
            }
        }
        //++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++          

        //++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++          
        public static SocialMediaAccount[] List(int stationID)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            int rowCounter = 0;
            SocialMediaAccount[] theList = null;
            string localFunction = "SocialMediaAccount.List";

            try
            {

                data.StoredProcedure = "SocialMediaAccount_Process";
                data.AddParam("@Type", "social-media-account-list");
                data.AddParam("@StationID", stationID);
                dt = data.GetData(true, localFunction);
                theList = new SocialMediaAccount[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    theList[rowCounter] = new SocialMediaAccount();
                    theList[rowCounter].LoadRecord(row, localFunction);
                    rowCounter++;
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

            return theList;
        }

        //++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++   

        //++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++   
        //permissions
        //++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++   
        #region
        public static bool Access(Personnel personnel, ConnectPermissions[] permissionStationList = null)
        {
            //let's check if the app is turned off
            #region
            CMM.CriticalMassMediaApp cmmApp = new CriticalMassMediaApp(SocialMediaAccount.CriticalMassMediaAppID);
            if (cmmApp.TurnOffApplication)
            {
                return false;
            }
            #endregion

            
            //if they have global access the have access to everything
            if ((personnel.GlobalAccess) || (personnel.SocialMediaHandleAllAccess))
            {
                return true;
            }

            
            return false;
        }
        public static Station[] FullStationList()
        {
            //this gets all the available stations that have a report
            string localFunction = "SocialMediaAccount.FullStationList";

            Station[] stationList = null;
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            int counter = 0;

            try
            {

                data.StoredProcedure = "SocialMediaAccount_Process";
                data.AddParam("@Type", "social-media-account-full-station-list");
                dt = data.GetData(true, localFunction);
                stationList = new Station[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    stationList[counter] = new Station();
                    stationList[counter].LoadRecord(row);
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
            return stationList;
        }
        public static Station[] StationPermissionList(Personnel personnel)
        {
            //first get a list of available stations for that product line
            Station[] productStationList = FullStationList();

            //now filter out the stations that the user has access to from the list of available stations
            Station[] filteredStationList = ConnectPermissions.FilterListBasedOnPermission(productStationList, personnel, false);

            //return the list
            return filteredStationList;
        }
        #endregion
        //++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++   

        //++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++   
        //Temp Updgrade
        //++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++   
        public static void UpgradeSystem()
        {

            //get list
            string[] accountList = UpgradeSystemList();

            //llop through the list
            for (int counter = 0; counter < accountList.Length; counter++)
            {
                string accountName = Functions.cmm_cstr(accountList[counter]);
                UpgradeAccount(accountName);

                
            };
        }
        public static string[] UpgradeSystemList()
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            int rowCounter = 0;
            string[] theList = null;
            string localFunction = "SocialMediaAccount.List";

            try
            {

                data.StoredProcedure = "SocialMediaAccount_Process";
                data.AddParam("@Type", "social-media-account-upgrade-list");
                dt = data.GetData(true, localFunction);
                theList = new string[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    theList[rowCounter] = DatabaseConnect.DataRowField(row, "SocialMediaAccountName", localFunction);
                    rowCounter++;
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

            return theList;
        }
        public static SocialMediaAccount[] UpgradeSystemByAccount(string accountName)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            int rowCounter = 0;
            SocialMediaAccount[] theList = null;
            string localFunction = "SocialMediaAccount.UpgradeSystemByAccount";

            try
            {

                data.StoredProcedure = "SocialMediaAccount_Process";
                data.AddParam("@Type", "social-media-account-upgrade-list-by-name");
                data.AddParam("@SocialMediaAccountName", accountName);
                dt = data.GetData(true, localFunction);
                theList = new SocialMediaAccount[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    theList[rowCounter] = new SocialMediaAccount();
                    theList[rowCounter].LoadRecord(row, localFunction);
                    rowCounter++;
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

            return theList;
        }
        public static void UpgradeAccount(string accountName)
        {
            //get list of accounts
            SocialMediaAccount[] accountList = UpgradeSystemByAccount(accountName);

            SocialMediaAccount firstAccount = null;
            for (int counter = 0; counter < accountList.Length; counter++)
            {
                SocialMediaAccount socialMediaAccount = accountList[counter];

                if (counter == 0)
                {
                    firstAccount = socialMediaAccount;
                }

                switch (socialMediaAccount.SocialMediaPlatformID)
                {
                    case 1: //twitter
                            //           firstAccount.Update("TwitterID", "");
                            //    firstAccount.Update("TwitterURL", "");
                        //           firstAccount.Update("TwitterUsername", socialMediaAccount.SocialMediaHandle);
                        break;
                    case 2: //facebook
                            //           firstAccount.Update("FacebookSourceID", "");
                          //           firstAccount.Update("FacebookURL", socialMediaAccount.SocialMediaHandle);
                            //       firstAccount.Update("FacebookName", "");
                        break;
                   case 4: //instagram
                            //          firstAccount.Update("InstagramUsername", socialMediaAccount.SocialMediaHandle);
                           //         firstAccount.Update("InstagramID", "");
                           //       firstAccount.Update("InstagramName", "");
                        break;
                    case 5: //you tube
                              //     firstAccount.Update("YouTubeLink", socialMediaAccount.SocialMediaHandle);
                        break;
                }

                //if we are above the first one...remove
                if (counter > 0)
                {
                    socialMediaAccount.Update("RemovedBy", "Upgrade");
                    socialMediaAccount.Remove("Upgrading");
                }

            }
        }

        public class Excel
        {
             public string MarketName = "";
             public string StationName = "";
            public int NumEntries = 0;
            public string LastUpdated = "";
            public string LastApproved = "";

            //++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++          
            public Excel() { }
            public void LoadRecordStationList(DataRow row, string function)
            {
                string localFunction = "SocialMediaAccount.LoadRecordStationList(" + function + ")";

                try
                {
                    this.MarketName = DatabaseConnect.DataRowField(row, "MarketName", function);
                    this.StationName = DatabaseConnect.DataRowField(row, "StationName", function);
                    this.NumEntries = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "NumEntries", function));
                    this.LastUpdated = CMM.Functions.cmm_date(DatabaseConnect.DataRowField(row, "MaxLastUpdated", function));
                    this.LastApproved = CMM.Functions.cmm_date(DatabaseConnect.DataRowField(row, "MaxLastApproved", function));
                }
                catch (Exception ex)
                {
                    Log log = new Log(localFunction, Functions.WebsiteRootLocation());
                    log.AddNote("Error", ex.Message);
                    log.sendEmail = true;
                    log.ErrorLog();
                    
                }
            }
            public void LoadRecordMarketList(DataRow row, string function)
            {
                string localFunction = "SocialMediaAccount.LoadRecordMarketList(" + function + ")";

                try
                {
                    this.MarketName = DatabaseConnect.DataRowField(row, "MarketName", function);
                    this.NumEntries = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "NumEntries", function));
                    this.LastUpdated = Functions.cmm_date(DatabaseConnect.DataRowField(row, "MaxLastUpdated", function));
                    this.LastApproved = Functions.cmm_date(DatabaseConnect.DataRowField(row, "MaxLastApproved", function));
                }
                catch (Exception ex)
                {
                    Log log = new Log(localFunction, Functions.WebsiteRootLocation());
                    log.AddNote("Error", ex.Message);
                    log.sendEmail = true;
                    log.ErrorLog();
                    
                }
            }

            //++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++          
            public static Excel[] GetStationCounts()
            {
                DatabaseConnect data = new DatabaseConnect();
                DataTable dt = null;
                int rowCounter = 0;
                Excel[] theList = null;
                string localFunction = "SocialMediaAccount.GetStationCounts";

                try
                {

                    data.StoredProcedure = "SocialMediaAccount_Process";
                    data.AddParam("@Type", "social-media-account-station-entry-summary");
                    dt = data.GetData(true, localFunction);
                    theList = new Excel[dt.Rows.Count];

                    foreach (DataRow row in dt.Rows)
                    {
                        theList[rowCounter] = new Excel();
                        theList[rowCounter].LoadRecordStationList(row, localFunction);
                        rowCounter++;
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

                return theList;
            }
            public static Excel[] GetMarketCounts()
            {
                DatabaseConnect data = new DatabaseConnect();
                DataTable dt = null;
                int rowCounter = 0;
                Excel[] theList = null;
                string localFunction = "SocialMediaAccount.GetMarketCounts";

                try
                {

                    data.StoredProcedure = "SocialMediaAccount_Process";
                    data.AddParam("@Type", "social-media-account-market-entry-summary");
                    dt = data.GetData(true, localFunction);
                    theList = new Excel[dt.Rows.Count];

                    foreach (DataRow row in dt.Rows)
                    {
                        theList[rowCounter] = new Excel();
                        theList[rowCounter].LoadRecordMarketList(row, localFunction);
                        rowCounter++;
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

                return theList;
            }
            public static Excel[] GetNoMarketList()
            {
                DatabaseConnect data = new DatabaseConnect();
                DataTable dt = null;
                int rowCounter = 0;
                Excel[] theList = null;
                string localFunction = "SocialMediaAccount.GetNoMarketList";

                try
                {

                    data.StoredProcedure = "SocialMediaAccount_Process";
                    data.AddParam("@Type", "social-media-account-no-market-entry-summary");
                    dt = data.GetData(true, localFunction);
                    theList = new Excel[dt.Rows.Count];

                    foreach (DataRow row in dt.Rows)
                    {
                        theList[rowCounter] = new Excel();
                        theList[rowCounter].LoadRecordMarketList(row, localFunction);
                        rowCounter++;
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

                return theList;
            }
            //++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++   

            //++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++   
            public static CMM.FileDownloadLog SummarySheet()
            {
                CMM.CriticalMassMediaApp cmmApp = new CriticalMassMediaApp(SocialMediaAccount.CriticalMassMediaAppID);

                int userID = Functions.ConnectUserID();

                string fileName = Globals.ClientSaveAsPath() + userID + "\\";
                Functions.DirectoryCreate(fileName);
                fileName += cmmApp.DownloadFileTypeFolder + "\\";
                Functions.DirectoryCreate(fileName);

                fileName += "Social_Media_Account_Summary.xlsx";
                Excel[] stationList = GetStationCounts();
                Excel[] marketList = GetMarketCounts();
                Excel[] noMarketList = GetNoMarketList();
                SocialMediaAccount[] socialMediaAccountList = SocialMediaAccount.List(0);

                CMM.CMMExcel cmmExcel = new CMMExcel(fileName, false);
               
                int worksheetCounter = 0;

                //creat new sheet - Stations
                //worksheetCounter++;
                #region
                cmmExcel.NewWorkSheet(worksheetCounter, "Stations");
                cmmExcel.WriteCellDataHeader(0, "Market", "Market");
                cmmExcel.WriteCellDataHeader(1, "Station", "Station", 125);
                cmmExcel.WriteCellDataHeader(2, "# Entries", "Number");
                cmmExcel.WriteCellDataHeader(3, "Last Updated", "Date");
                cmmExcel.WriteCellDataHeader(4, "Last Approved", "Date");
                cmmExcel.WriteCellDataHeader(5, "Last Attention", "Date");

                int rowIndex = 0; ;
                int columnIndex = 0;

                for (int recordCounter = 0; recordCounter < stationList.Length; recordCounter++)
                {
                    Excel record = stationList[recordCounter];
                    rowIndex++;
                    columnIndex = 0;

                    cmmExcel.WriteCellData(rowIndex, columnIndex, record.MarketName);

                    columnIndex++;
                    cmmExcel.WriteCellData(rowIndex, columnIndex, record.StationName);

                    columnIndex++;
                    cmmExcel.WriteCellData(rowIndex, columnIndex, record.NumEntries);

                    columnIndex++;
                    cmmExcel.WriteCellData(rowIndex, columnIndex, record.LastUpdated,"date");

                    columnIndex++;
                    cmmExcel.WriteCellData(rowIndex, columnIndex, record.LastApproved, "date");

                    string mostRecentDate = "";
                    if ((string.IsNullOrEmpty(record.LastApproved)) && (!string.IsNullOrEmpty(record.LastUpdated)))
                    {
                        mostRecentDate = record.LastUpdated;
                    }
                    if ((!string.IsNullOrEmpty(record.LastApproved)) && (string.IsNullOrEmpty(record.LastUpdated)))
                    {
                        mostRecentDate = record.LastApproved;
                    }
                    if ((!string.IsNullOrEmpty(record.LastApproved)) && (!string.IsNullOrEmpty(record.LastUpdated)))
                    {
                        int dateDiff = Functions.cmm_dateDiff(record.LastApproved, record.LastUpdated);
                        if (dateDiff > 0)
                        {
                            mostRecentDate = record.LastApproved;
                        }
                        else
                        {
                            mostRecentDate = record.LastUpdated;
                        }
                    }
                    columnIndex++;
                    cmmExcel.WriteCellData(rowIndex, columnIndex, mostRecentDate, "date");
                }
                #endregion

                //creat new sheet - markets
                #region
                worksheetCounter++;
                cmmExcel.NewWorkSheet(worksheetCounter, "Market");
                cmmExcel.WriteCellDataHeader(0, "Market", "Market");
                cmmExcel.WriteCellDataHeader(1, "# Entries", "Number");
                cmmExcel.WriteCellDataHeader(2, "Last Updated", "Date");
                cmmExcel.WriteCellDataHeader(3, "Last Approved", "Date");
                cmmExcel.WriteCellDataHeader(4, "Last Attention", "Date");

                rowIndex = 0;
                for (int recordCounter = 0; recordCounter < marketList.Length; recordCounter++)
                {
                    Excel record = marketList[recordCounter];
                    rowIndex++;

                    columnIndex = 0;
                    cmmExcel.WriteCellData(rowIndex, columnIndex, record.MarketName);

                    columnIndex++;
                    cmmExcel.WriteCellData(rowIndex, columnIndex, record.NumEntries);

                    columnIndex++;
                    cmmExcel.WriteCellData(rowIndex, columnIndex, record.LastUpdated);

                    columnIndex++;
                    cmmExcel.WriteCellData(rowIndex, columnIndex, record.LastApproved, "date");

                    string mostRecentDate = "";
                    if ((string.IsNullOrEmpty(record.LastApproved)) && (!string.IsNullOrEmpty(record.LastUpdated)))
                    {
                        mostRecentDate = record.LastUpdated;
                    }
                    if ((!string.IsNullOrEmpty(record.LastApproved)) && (string.IsNullOrEmpty(record.LastUpdated)))
                    {
                        mostRecentDate = record.LastApproved;
                    }
                    if ((!string.IsNullOrEmpty(record.LastApproved)) && (!string.IsNullOrEmpty(record.LastUpdated)))
                    {
                        int dateDiff = Functions.cmm_dateDiff(record.LastApproved, record.LastUpdated);
                        if (dateDiff > 0)
                        {
                            mostRecentDate = record.LastApproved;
                        }
                        else
                        {
                            mostRecentDate = record.LastUpdated;
                        }
                    }
                    columnIndex++;
                    cmmExcel.WriteCellData(rowIndex, columnIndex, mostRecentDate, "date");

                }
                #endregion

                //creat new sheet - no entries
                #region
                worksheetCounter++;
                cmmExcel.NewWorkSheet(worksheetCounter, "No Entries");
                cmmExcel.WriteCellDataHeader(0, "Market", "Market");

                rowIndex = 0;
                for (int recordCounter = 0; recordCounter < noMarketList.Length; recordCounter++)
                {
                    Excel record = noMarketList[recordCounter];
                    rowIndex++;

                    columnIndex = 0;
                    cmmExcel.WriteCellData(rowIndex, columnIndex, record.MarketName);

                }
                #endregion

                //-------------------------------------------------------------------------------//
                //creat new sheet - All
                //-------------------------------------------------------------------------------//
                #region

                worksheetCounter++;
                int columnCounter = -1;

                cmmExcel.NewWorkSheet(worksheetCounter, "All Entries");

                columnCounter++;
                cmmExcel.WriteCellDataHeader(columnCounter, "Needs\nAttention","",75);

                columnCounter++;
                cmmExcel.WriteCellDataHeader(columnCounter, "Market", "Market");

                columnCounter++;
                cmmExcel.WriteCellDataHeader(columnCounter, "Format", "Format");

                columnCounter++;
                cmmExcel.WriteCellDataHeader(columnCounter, "StationID", "Station");

                columnCounter++;
                cmmExcel.WriteCellDataHeader(columnCounter, "Station", "Station");

                columnCounter++;
                cmmExcel.WriteCellDataHeader(columnCounter, "EVPP", "Name");

                columnCounter++;
                cmmExcel.WriteCellDataHeader(columnCounter, "Digital Lead", "Name");

                columnCounter++;
                cmmExcel.WriteCellDataHeader(columnCounter, "DayPart", "Name");

                columnCounter++;
                cmmExcel.WriteCellDataHeader(columnCounter, "Category Name", "", 300);

                columnCounter++;
                cmmExcel.WriteCellDataHeader(columnCounter, "Account ID", "", 150);

                columnCounter++;
                cmmExcel.WriteCellDataHeader(columnCounter, "Account Name", "", 400);

                columnCounter++;
                cmmExcel.WriteCellDataHeader(columnCounter, "Facebook Name", "", 225);

                columnCounter++;
                cmmExcel.WriteCellDataHeader(columnCounter, "Facebook URL", "", 650);

                columnCounter++;
                cmmExcel.WriteCellDataHeader(columnCounter, "Facebook Followers", "", 150);

                columnCounter++;
                cmmExcel.WriteCellDataHeader(columnCounter, "Twitter Name", "", 225);

                columnCounter++;
                cmmExcel.WriteCellDataHeader(columnCounter, "Twitter URL", "", 650);

                columnCounter++;
                cmmExcel.WriteCellDataHeader(columnCounter, "Twitter Followers", "", 150);

                columnCounter++;
                cmmExcel.WriteCellDataHeader(columnCounter, "Instagram Name", "", 225);

                columnCounter++;
                cmmExcel.WriteCellDataHeader(columnCounter, "Instagram URL", "", 650);

                columnCounter++;
                cmmExcel.WriteCellDataHeader(columnCounter, "Instagram Followers", "", 150);

                columnCounter++;
                cmmExcel.WriteCellDataHeader(columnCounter, "YouTube Channel Name", "", 225);

                columnCounter++;
                cmmExcel.WriteCellDataHeader(columnCounter, "YouTube URL", "", 225);

                columnCounter++;
                cmmExcel.WriteCellDataHeader(columnCounter, "YouTube Followers", "", 150);

                columnCounter++;
                cmmExcel.WriteCellDataHeader(columnCounter, "TikTok URL", "", 225);

                columnCounter++;
                cmmExcel.WriteCellDataHeader(columnCounter, "TikTok Followers", "", 150);

                columnCounter++;
                cmmExcel.WriteCellDataHeader(columnCounter, "Twitch URL", "", 225);

                columnCounter++;
                cmmExcel.WriteCellDataHeader(columnCounter, "Twitch Followers", "", 150);

                columnCounter++;
                cmmExcel.WriteCellDataHeader(columnCounter, "Discord Username", "", 225);

                columnCounter++;
                cmmExcel.WriteCellDataHeader(columnCounter, "Date Added", "Date", 225);

                columnCounter++;
                cmmExcel.WriteCellDataHeader(columnCounter, "Last Updated", "Date", 225);

                columnCounter++;
                cmmExcel.WriteCellDataHeader(columnCounter, "Last Viewed", "Date", 225);

                columnCounter++;
                cmmExcel.WriteCellDataHeader(columnCounter, "Last Approved", "Date", 225);

                rowIndex = 0;

                for (int recordCounter = 0; recordCounter < socialMediaAccountList.Length; recordCounter++)
                {
                    SocialMediaAccount socialMediaAccount = socialMediaAccountList[recordCounter];
                    Station station = new CMM.Station(socialMediaAccount.StationID);
                    Market market = new CMM.Market(station.MarketID);
                    Format format = new CMM.Format(station.FormatID);

                    string mostRecentDate = "";
                    bool needsAttention = false;

                    if ((string.IsNullOrEmpty(socialMediaAccount.LastApprovedDate)) && (!string.IsNullOrEmpty(socialMediaAccount.LastUpdated)))
                    {
                        mostRecentDate = socialMediaAccount.LastUpdated;
                    }
                    if ((!string.IsNullOrEmpty(socialMediaAccount.LastApprovedDate)) && (string.IsNullOrEmpty(socialMediaAccount.LastUpdated)))
                    {
                        mostRecentDate = socialMediaAccount.LastApprovedDate;
                    }
                    if ((!string.IsNullOrEmpty(socialMediaAccount.LastApprovedDate)) && (!string.IsNullOrEmpty(socialMediaAccount.LastUpdated)))
                    {
                        int dateDiff = Functions.cmm_dateDiff(socialMediaAccount.LastApprovedDate, socialMediaAccount.LastUpdated);
                        if (dateDiff > 0)
                        {
                            mostRecentDate = socialMediaAccount.LastApprovedDate;
                        }
                        else
                        {
                            mostRecentDate = socialMediaAccount.LastUpdated;
                        }
                    }

                    //now check how far back the last approved date is
                    if (string.IsNullOrEmpty(mostRecentDate))
                    {
                        needsAttention = true;
                    }
                    else
                    {
                        //go back 60 days
                        string validLastUpdateDate = Functions.DateAdd(Functions.Today(), "d", -60);

                        int dateDiff = Functions.cmm_dateDiff(mostRecentDate, validLastUpdateDate, "d");
                        if (dateDiff <= 0)
                        {
                            needsAttention = true;

                        }
                    }
                    rowIndex++;
                    string stationEVPP = CMM.Personnel.PersonnelJobs.StationPersonnelListByJobTitle(station.StationID, station.FormatID, station.MarketID, "EVPP");
                    string stationDigitalLead = CMM.Personnel.PersonnelJobs.StationPersonnelListByJobTitle(station.StationID, station.FormatID, station.MarketID, "Digital Lead");
                    CMM.DayPartGeneral dayPart = new CMM.DayPartGeneral(socialMediaAccount.DayPartGeneralID);
                    CMM.SocialMediaAccountCategory category = new SocialMediaAccountCategory(socialMediaAccount.SocialMediaAccountCategoryID);

                    columnCounter = -1;

                    columnCounter++;
                    cmmExcel.WriteCellData(rowIndex, columnCounter, Functions.CBoolToText(needsAttention), "bool");

                    columnCounter++;
                    cmmExcel.WriteCellData(rowIndex, columnCounter, market.MarketName, "Market");

                    columnCounter++;
                    cmmExcel.WriteCellData(rowIndex, columnCounter, format.FormatName, "Format");

                    columnCounter++;
                    cmmExcel.WriteCellData(rowIndex, columnCounter, station.StationID, "Station");

                    columnCounter++;
                    cmmExcel.WriteCellData(rowIndex, columnCounter, station.StationName, "Station");

                    columnCounter++;
                    cmmExcel.WriteCellData(rowIndex, columnCounter, stationEVPP, "Name");

                    columnCounter++;
                    cmmExcel.WriteCellData(rowIndex, columnCounter, stationDigitalLead, "Name");

                    columnCounter++;
                    cmmExcel.WriteCellData(rowIndex, columnCounter, dayPart.DayPartGeneralName, "Name");

                    columnCounter++;
                    cmmExcel.WriteCellData(rowIndex, columnCounter, category.CategoryName);

                    columnCounter++;
                    cmmExcel.WriteCellData(rowIndex, columnCounter, socialMediaAccount.SocialMediaAccountID);

                    columnCounter++;
                    cmmExcel.WriteCellData(rowIndex, columnCounter, socialMediaAccount.SocialMediaAccountName);

                    columnCounter++;
                    cmmExcel.WriteCellData(rowIndex, columnCounter, socialMediaAccount.FacebookName);

                    columnCounter++;
                    cmmExcel.WriteCellData(rowIndex, columnCounter, socialMediaAccount.FacebookURL);

                    columnCounter++;
                    cmmExcel.WriteCellData(rowIndex, columnCounter, socialMediaAccount.FacebookFollowers);

                    columnCounter++;
                    cmmExcel.WriteCellData(rowIndex, columnCounter, socialMediaAccount.TwitterUsername);

                    columnCounter++;
                    cmmExcel.WriteCellData(rowIndex, columnCounter, socialMediaAccount.TwitterURL);

                    columnCounter++;
                    cmmExcel.WriteCellData(rowIndex, columnCounter, socialMediaAccount.TwitterFollowers);

                    columnCounter++;
                    cmmExcel.WriteCellData(rowIndex, columnCounter, socialMediaAccount.InstagramName);

                    columnCounter++;
                    cmmExcel.WriteCellData(rowIndex, columnCounter, socialMediaAccount.InstagramURL);

                    columnCounter++;
                    cmmExcel.WriteCellData(rowIndex, columnCounter, socialMediaAccount.InstagramFollowers);

                    columnCounter++;
                    cmmExcel.WriteCellData(rowIndex, columnCounter, socialMediaAccount.YouTubeChannelName);

                    columnCounter++;
                    cmmExcel.WriteCellData(rowIndex, columnCounter, socialMediaAccount.YouTubeLink);

                    columnCounter++;
                    cmmExcel.WriteCellData(rowIndex, columnCounter, socialMediaAccount.YouTubeFollowers);

                    columnCounter++;
                    cmmExcel.WriteCellData(rowIndex, columnCounter, socialMediaAccount.TikTokURL);

                    columnCounter++;
                    cmmExcel.WriteCellData(rowIndex, columnCounter, socialMediaAccount.TikTokFollowers);

                    columnCounter++;
                    cmmExcel.WriteCellData(rowIndex, columnCounter, socialMediaAccount.TwitchURL);

                    columnCounter++;
                    cmmExcel.WriteCellData(rowIndex, columnCounter, socialMediaAccount.TwitchFollowers);

                    columnCounter++;
                    cmmExcel.WriteCellData(rowIndex, columnCounter, socialMediaAccount.DiscordUserName);

                    columnCounter++;
                    cmmExcel.WriteCellData(rowIndex, columnCounter, Functions.cmm_date(socialMediaAccount.DateAdded), "date");

                    columnCounter++;
                    cmmExcel.WriteCellData(rowIndex, columnCounter, Functions.cmm_date(socialMediaAccount.LastUpdated), "date");

                    columnCounter++;
                    cmmExcel.WriteCellData(rowIndex, columnCounter, Functions.cmm_date(socialMediaAccount.LastViewed), "date");

                    columnCounter++;
                    cmmExcel.WriteCellData(rowIndex, columnCounter, Functions.cmm_date(socialMediaAccount.LastApprovedDate), "date");                    
                }
                #endregion                


                cmmExcel.Save();

                CMM.FileDownloadLog downloadLog = new CMM.FileDownloadLog();
                downloadLog = CMM.FileDownloadLog.Add(userID);

                downloadLog.CriticalMassMediaAppID = CMM.SocialMediaAccount.CriticalMassMediaAppID;
                downloadLog.Update("CriticalMassMediaAppID", downloadLog.CriticalMassMediaAppID);

                FileInfo fileInfo = new FileInfo(cmmExcel.SaveFileName);

                downloadLog.FileName = fileInfo.Name;
                downloadLog.Update("FileName", downloadLog.FileName);

                return downloadLog;

            }     
            //++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++   

        }
    }

    public class SocialMediaAccountCategory
    {
        //****************************************************************************************************************       
        public const int MasterTableID = 388;
        //****************************************************************************************************************

        //****************************************************************************************************************
        public int SocialMediaAccountCategoryID = 0;
         public string CategoryID = "";
         public string CategoryName = "";
         public string ExcelTabName = "";
        //****************************************************************************************************************

        //****************************************************************************************************************
        public SocialMediaAccountCategory() { }
        public SocialMediaAccountCategory(int socialMediaAccountCategoryID)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            string localFunction = "SocialMediaAccountCategory()";
            try
            {
                data.StoredProcedure = "SocialMediaAccount_Process";
                data.AddParam("@Type", "social-media-account-category-information");
                data.AddParam("@SocialMediaAccountCategoryID", socialMediaAccountCategoryID);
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
            string localFunction = "SocialMediaAccountCategory.LoadRecord(" + function + ")";

            try
            {
                this.SocialMediaAccountCategoryID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "SocialMediaAccountCategoryID", function));
                this.CategoryID = DatabaseConnect.DataRowField(row, "CategoryID", function);
                this.CategoryName = DatabaseConnect.DataRowField(row, "CategoryName", function);
                this.ExcelTabName = DatabaseConnect.DataRowField(row, "ExcelTabName", function);
            }
            catch (Exception ex)
            {
                Log log = new Log(localFunction, Functions.WebsiteRootLocation());
                log.AddNote("Error", ex.Message);
                log.sendEmail = true;
                log.ErrorLog();
                
            }
        }
        //****************************************************************************************************************

        //++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++             
        public void Update(string fieldName, object fieldValue, bool trackChanges = false)
        {
            CMM.Data.UpdateField(SocialMediaAccountCategory.MasterTableID, fieldName, this.SocialMediaAccountCategoryID, fieldValue, trackChanges);
        }
        public static string Update(int socialMediaAccountCategoryID, string fieldName, object fieldValue, bool trackChanges = false)
        {
            SocialMediaAccountCategory socialMediaAccountCategory = new SocialMediaAccountCategory(socialMediaAccountCategoryID);
            socialMediaAccountCategory.Update(fieldName, fieldValue, trackChanges);
            return CMM.JSON.jsonWrite(true, "success");
        }
        //++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++             

        //++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++             
        public string Add()
        {
            DatabaseConnect data = new DatabaseConnect();
            string localFunction = "SocialMediaAccountCategory.Add()";
            
            try
            {

                data.StoredProcedure = "SocialMediaAccount_Process";
                data.AddParam("@Type", "social-media-account-category-add");
                data.AddParam("@CategoryID", this.CategoryID);
                this.SocialMediaAccountCategoryID = data.NewID(true);
            }
            catch (Exception ex)
            {
                Log log = new Log(localFunction, Functions.WebsiteRootLocation());
                log.AddNote("Error", ex.Message);
                log.sendEmail = true;
                log.ErrorLog();
                
                return CMM.JSON.jsonWrite(false, "There was a problem: " + ex.Message);
            }
            finally
            {
                data.Dispose();
            }

            

            return CMM.JSON.jsonWrite(true, this.SocialMediaAccountCategoryID.ToString());

        }
         public string Remove()
        {
            this.Update("DateRemoved", "getdate()");
            this.Update("RemovedBy", Functions.CurrentUser());
            return CMM.JSON.jsonWrite(true, "success");
        }
        public string Update()
        {
           

            //update the rest
           // this.Update("SocialMediaAccountName", this.SocialMediaAccountName);
          
            return CMM.JSON.jsonWrite(true, this.SocialMediaAccountCategoryID.ToString());

        }
        //++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++          

        //++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++          
        public static SocialMediaAccountCategory[] List()
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            int rowCounter = 0;
            SocialMediaAccountCategory[] theList = null;
            string localFunction = "SocialMediaAccountCategory.List";

            try
            {

                data.StoredProcedure = "SocialMediaAccount_Process";
                data.AddParam("@Type", "social-media-account-category-list");
                dt = data.GetData(true, localFunction);
                theList = new SocialMediaAccountCategory[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    theList[rowCounter] = new SocialMediaAccountCategory();
                    theList[rowCounter].LoadRecord(row, localFunction);
                    rowCounter++;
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

            return theList;
        }
        public static DropDownData[] DropDownList(SocialMediaAccountCategory[] categoryList = null)
        {
            if (categoryList == null)
            {
                categoryList = List();
            }
            
            CMM.DropDownData[] dropDownList = new CMM.DropDownData[categoryList.Length];

            for (int counter = 0; counter < categoryList.Length; counter++)
            {
                SocialMediaAccountCategory category = categoryList[counter];
                string categoryName = "";

                if (category.CategoryID == "0")
                {
                    categoryName = category.CategoryName;
                }
                else
                {
                    categoryName = category.CategoryID + "-" + category.CategoryName;
                }
                dropDownList[counter] = new DropDownData();
                dropDownList[counter].DropDownValue = category.SocialMediaAccountCategoryID.ToString();
                dropDownList[counter].DropDownDescription = categoryName;
            }

            return dropDownList;

        }
        //++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++   

    }


}
