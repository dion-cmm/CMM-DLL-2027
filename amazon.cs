using System;
using System.Data;
using System.Runtime.Serialization;

namespace CMM
{
    public class AmazonReward
    {

        #region
        private int MasterTableID = 40;
       

        public int RewardID = 0;
         public string RewardCode = "";
        public int RewardValue = 0;
        public int UserID = 0;
         public string DateClaimed = null;
         public string DateAdded = null;
         public string NOTE = "";
        public string Browser = "";
         public string SerialNumber = "";
        public int UserSurveyID = 0;
         public string DateAssigned = null;
        public bool UserHideRewaward = false;

        #endregion
       
        #region

        public AmazonReward()
        {

        }
        public AmazonReward(int rewardID)
		{
            Load(rewardID);		
		}
        public AmazonReward(string rewardCode)
        {
            int rewardID = CMM.CMMAmazon.IdByCode(rewardCode);
            Load(rewardID);		

        }
        #endregion
       
        #region
        public void Load(int rewardID)
        {
            if (rewardID == 0 )
            {
                return;
            }

            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;

            try
            {
               
                data.StoredProcedure = "Amazon_Process";
                data.AddParam("@Type", "amazon-reward-information");
                data.AddParam("@RewardID", rewardID);
                dt = data.GetData(true, "Amazon.LoadData");

                foreach (DataRow row in dt.Rows)
                {
                    this.LoadRecord(row);

                break;

                }
            }
            catch (Exception ex)
            {
                
                Log log = new Log("AmazonReward.LoadData", Functions.WebsiteRootLocation());
                log.AddNote("RewardID", rewardID);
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
        public void LoadRecord(DataRow row)
        {
            try
            {
                this.RewardID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "RewardID", "AmazonReward.LoadData"));
                this.RewardCode = DatabaseConnect.DataRowField(row, "RewardCode", "AmazonReward.LoadData");
                this.RewardValue = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "RewardValue", "AmazonReward.LoadData"));
                this.UserID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "UserID", "AmazonReward.LoadData"));
                this.DateClaimed = Functions.cmm_cstr(DatabaseConnect.DataRowField(row, "DateClaimed", "AmazonReward.LoadData"));
                this.DateAdded = Functions.cmm_cstr(DatabaseConnect.DataRowField(row, "DateAdded", "AmazonReward.LoadData"));
                this.NOTE = DatabaseConnect.DataRowField(row, "NOTE", "AmazonReward.LoadData");
                this.Browser = DatabaseConnect.DataRowField(row, "Browser", "AmazonReward.LoadData");
                this.SerialNumber = DatabaseConnect.DataRowField(row, "SerialNumber", "AmazonReward.LoadData");
                this.UserSurveyID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "UserSurveyID", "AmazonReward.LoadData"));
                this.DateAssigned = Functions.cmm_cstr(DatabaseConnect.DataRowField(row, "DateAssigned", "AmazonReward.LoadData"));
                this.UserHideRewaward = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "UserHideRewaward", "AmazonReward.LoadData"));
                           
            }
            catch (Exception ex)
            {
                //*****************************************************
                
                //*****************************************************
                Log log = new Log("AmazonReward.LoadData", Functions.WebsiteRootLocation());
                log.AddNote("Error", ex.Message);
                log.sendEmail = true;
                log.ErrorLog();
                
            }
        }        
        public void Update(string fieldName, object fieldValue, bool trackChanges = false)
        {
            CMM.Data.UpdateField(this.MasterTableID, fieldName, this.RewardID, fieldValue, trackChanges);
        }
        public static void Update(int rewardID, string fieldName, object fieldValue, bool trackChanges = false)
        {
            AmazonReward reward = new AmazonReward(rewardID);
            reward.Update(fieldName, fieldValue, trackChanges);
        }
       
        public string Link(string caption = "")
        {
            if (!string.IsNullOrEmpty(caption))
            {
                return CMM.Links.Amazon(this.RewardID, caption);
            }
            else
            {
                return CMM.Links.Amazon(this.RewardID, this.RewardCode);
            }

        }
        #endregion

    }
    public class
        CMMAmazon
    {
        #region

  
        //****************************************************************************************************************
        public static string RequestRewards(string emailAddress)
        {
            if (string.IsNullOrEmpty(emailAddress))
            {
                return CMM.JSON.jsonWrite(false, "You need to enter an email address");
            }

            return CMM.JSON.jsonWrite(false, "Sorry, your email isn't in our system");
        }
    
    
        
        public static int RequestRewardsGetUserID(string hashCode)
        {
            int userID = Functions.cmm_cint(Hashcode.DecodeValue(hashCode));
            return userID;
        }
     
        public static int UserRewardPoints(int userID, string processType)
		{
			//This function will return the number of rewards earned for the 
			//USER ID value passed in
		
			DatabaseConnect data = new DatabaseConnect();
			int totalRewards = 0;

			try 
			{
				
                data.StoredProcedure = "Amazon_Process";
				data.AddParam("@type", processType);
				data.AddParam("@UserID", userID.ToString());
				totalRewards = Functions.cmm_cint(data.GetField("TotalRewards",true, "UserRewardPoints"));
			} 
			catch (Exception ex) 
			{
				
				Log log = new Log("Amazon.UserRewardPoints", Functions.WebsiteRootLocation());
				log.AddNote("Error", ex.Message);
				log.sendEmail = true;
				log.ErrorLog();
				
			}
			finally
			{
				data.Dispose();
			}

			return totalRewards;
		}
		
		public static int UserSurveyClaimReward(int userID, int rewardID, int userSurveyID, int surveyID)
		{
			//This will claim an award in the amount requsted by USER ID
		
			DatabaseConnect data = new DatabaseConnect();
			int fieldData = 0;
		
			//open up a LOG to track the processing
			Log processLog =  new Log("Amazon.UserSurveyClaimReward", Functions.WebsiteRootLocation());
			processLog.AddNote("Params", "userID:  " + userID + ", rewardID: " + rewardID + ", userSurveyID: " + userSurveyID + ", surveyID: " + surveyID);
					
			try 
			{
				
                data.StoredProcedure = "Amazon_Process";
                data.AddParam("@type", "amazon-usersurvey-claim-reward");
				data.AddParam("@UserID", userID);
				data.AddParam("@RewardID", rewardID);
				data.AddParam("@UserSurveyID", userSurveyID);
				data.AddParam("@ProjectID", surveyID);
				fieldData = Functions.cmm_cint(data.GetField("RewardID",true,"UserSurveyClaimReward"));
			} 
			catch (Exception ex) 
			{
				
				Log log = new Log("Amazon.UserSurveyClaimReward", Functions.WebsiteRootLocation());
				log.AddNote("Error", ex.Message);
				log.sendEmail = true;
				log.ErrorLog();
				
			}
			finally
			{				
				data.Dispose();
			}
		
			return fieldData;		
		}
		public static int AssignReward(int rewardAmount)
		{
			//This will attempt to find a reward with the amount available
		
			DatabaseConnect data = new DatabaseConnect();
			int rewardID = 0;
		
			try 
			{
				
                data.StoredProcedure = "Amazon_Process";
                data.AddParam("@type", "amazon-reward-find-new");
				data.AddParam("@Amount", rewardAmount);
                rewardID = Functions.cmm_cint(data.GetField("RewardID", true, "AssignReward"));
			} 
			catch (Exception ex) 
			{
				
				Log log = new Log("Amazon.AssignReward", Functions.WebsiteRootLocation());
				log.AddNote("Error", ex.Message);
				log.sendEmail = true;
				log.ErrorLog();
				
			}
			finally
			{
				data.Dispose();
			}

			return rewardID;
		}		
	
        public static int UserRewardsNotClaimedCounter(int userID)
        {
            DatabaseConnect data = new DatabaseConnect();
            int numRewards = 0;

            try
            {
               
                data.StoredProcedure = "Amazon_Process";
                data.AddParam("@type", "amazon-user-unclaimed-count");
                data.AddParam("@UserID", userID);
                numRewards = Functions.cmm_cint(data.GetField("NumRewards", true, "UserRewardsNotClaimedCounter"));
            }
            catch (Exception ex)
            {
                
                Log log = new Log("Amazon.UserRewardsNotClaimedCounter", Functions.WebsiteRootLocation());
                log.AddNote("Error", ex.Message);
                log.sendEmail = true;
                log.ErrorLog();
                
            }
            finally
            {
                data.Dispose();
            }

            return numRewards;
        }
        public static int UserRewardsNotClaimedAmount(int userID)
        {
            DatabaseConnect data = new DatabaseConnect();
            int totalRewards = 0;

            try
            {

                data.StoredProcedure = "Amazon_Process";
                data.AddParam("@type", "amazon-user-unclaimed-amount");
                data.AddParam("@UserID", userID);
                totalRewards = Functions.cmm_cint(data.GetField("TotalRewards", true, "UserRewardsNotClaimedAmount"));
            }
            catch (Exception ex)
            {

                Log log = new Log("Amazon.UserRewardsNotClaimedCounter", Functions.WebsiteRootLocation());
                log.AddNote("Error", ex.Message);
                log.sendEmail = true;
                log.ErrorLog();
                
            }
            finally
            {
                data.Dispose();
            }

            return totalRewards;
        }
        public static string RewardClaimLink(int userID, int rewardID, string rewardCode)
		{
		
			string claimLink = "";
		
			claimLink = "<a class=\"pointer btn btn-primary btn-sm\" onClick=\"amazonClaimReward(" + userID + ", " + rewardID + ", '" + rewardCode + "');\">Click to Claim</a>";
		
			return claimLink;
		}
        public static int IdByCode(string _rewardCode)
        {
            //This will get the RewardID based on the RewardCode

            DatabaseConnect data = new DatabaseConnect();
            int _rewardID = 0;


            try
            {
               
                data.StoredProcedure = "Amazon_Process";
                data.AddParam("@type", "amazon-reward-by-code");
                data.AddParam("@RewardCode", _rewardCode);
                _rewardID = Functions.cmm_cint(data.GetField("RewardID", true, "IdByCode"));
            }
            catch (Exception ex)
            {
                
                Log log = new Log("Amazon.IdByCode", Functions.WebsiteRootLocation());
                log.AddNote("Reward Code", _rewardCode);
                log.AddNote("Error", ex.Message);
                log.sendEmail = true;
                log.ErrorLog();
                
            }
            finally
            {                
                data.Dispose();
            }

            return _rewardID;
        }
        public static int RedeemReward(int rewardAmount = 0, string rewardNote = "", int userID = -1)
        {
            int rewardID = 0;

            //if we don't have a reward amount, then return NOTHING
            if (rewardAmount == 0)
            {
                return 0;
            }

            rewardID = CMMAmazon.FullClaimReward(rewardAmount, userID);

            if ((rewardNote != "") && (rewardID > 0))
            {

                CMM.AmazonReward.Update(rewardID, "Note", rewardNote, true);
            }


            return rewardID;
        }
        public static int FullClaimReward(int rewardAmount, int userID)
        {
            //This procedure will look into the reward table and retrieve a code
            //for the value that the user has requested randomly and return an ID
            //++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++

            DatabaseConnect data = new DatabaseConnect();
            int rewardID = 0;

            try
            {
               
                data.StoredProcedure = "Amazon_Process";
                data.AddParam("@type", "amazon-reward-claim");
                data.AddParam("@Amount", rewardAmount);
                data.AddParam("@UserID", userID);
                rewardID = Functions.cmm_cint(data.GetField("RewardID", true, "FullClaimReward"));
            }
            catch (Exception ex)
            {
                Log log = new Log("Amazon.FullClaimReward", Functions.WebsiteRootLocation());
                log.AddNote("Reward Amount", rewardAmount);
                log.AddNote("UserID", userID);
                log.AddNote("Error", ex.Message);
                log.sendEmail = true;
                log.ErrorLog();
                
            }
            finally
            {
                data.Dispose();
            }

            return rewardID;
        }
        public static string RewardList(int _initialValue)
        {
            //This procedure will run a stored procedure that will give a list of the
            //different denominations of dollars that are left, and only show those
            //amounts that are less than or equal to the points remaining
            //++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++
            
            
			DatabaseConnect data = new DatabaseConnect();
			System.Data.DataTable dt = null;
			string _list = "";

	        //Initialize the list	
	        _list += "<option value=\"0\">-- Select Amount --</option>";

            try
            {
               
                data.StoredProcedure = "Amazon_Process";
                data.AddParam("@Type", "amazon-reward-amount-available-list");
                dt = data.GetData(true, "Amazon.RewardList");

                foreach (DataRow row in dt.Rows)
                {
                    _list += "<option value=\"" + Functions.cmm_cint(row["RewardValue"]) + "\"" + Functions.cmm_dropdown(Functions.cmm_cint(row["RewardValue"]), _initialValue) + ">" + Functions.cmm_money(Functions.cmm_clng(row["RewardValue"]), 0) + "</option>";
                }
            }
            catch (Exception ex)
            {
                
                Log log = new Log("Amazon.RewardList", Functions.WebsiteRootLocation());
                log.AddNote("Error", ex.Message);
                log.sendEmail = true;
                log.ErrorLog();
                
            }
			finally
			{
				dt.Dispose();
			}							

            return _list;
        }
        public static string HideUnhideReward(int hideReward)
        {
            //hideReward = 1 means hide, 0 means unhide
            int rewardID = Functions.cmm_cint(Functions.FormData("rid"));
            long rewardIDCheck = CMM.Hashcode.DecodeValue(Functions.FormData("rc"));
            int userID = Functions.cmm_cint(Functions.FormData("uid"));

            if (rewardIDCheck != rewardID)
            {
                return JSON.jsonWrite(false, "Invalid Reward");
            }


            //get the reward
            AmazonReward reward = new AmazonReward(rewardID);
            if (userID != reward.UserID)
            {
                return JSON.jsonWrite(false, "Invalid User");
            }

            //update
            reward.Update("UserHideRewaward", hideReward, false);

            return JSON.jsonWrite(true, "success");

        }
       

        public static string UnClaimReward(int rewardID)
		{
			DatabaseConnect data = new DatabaseConnect();

            try 
			{
				
                data.StoredProcedure = "Amazon_Process";
                data.AddParam("@type", "amazon-unclaim");
                data.AddParam("@RewardID", rewardID);
				data.Execute();
			} 
			catch (Exception ex)
			{
				
                Log log = new Log("Amazon.UnClaimReward", Functions.WebsiteRootLocation());
				log.AddNote("Error", ex.Message);
				log.sendEmail = true;
				log.ErrorLog();
				
			}
			finally
			{
				data.Dispose();
			}

            return CMM.JSON.jsonWrite(true, "success");
        }

        public static string MarkAsBadCode(int rewardID)
        {
            DatabaseConnect data = new DatabaseConnect();

            try
            {
               
                data.StoredProcedure = "Amazon_Process";
                data.AddParam("@type", "amazon-mark-badcode");
                data.AddParam("@RewardID", rewardID);
                data.Execute();
            }
            catch (Exception ex)
            {
                
                Log log = new Log("Amazon.UnClaimReward", Functions.WebsiteRootLocation());
                log.AddNote("Error", ex.Message);
                log.sendEmail = true;
                log.ErrorLog();
                
            }
            finally
            {
                data.Dispose();
            }

            return CMM.JSON.jsonWrite(true, "success");
        }

        public static DropDownData[] RemainingList()
        {
            Remaining[] rewardList = GetRemaining();

            CMM.DropDownData[] dropDownList = new CMM.DropDownData[rewardList.Length+1];

            int recordCounter = 0;
            dropDownList[recordCounter] = new CMM.DropDownData();
            dropDownList[recordCounter].DropDownValue = "0";
            dropDownList[recordCounter].DropDownDescription = "-- Select Amount --";

            for (int counter = 0; counter < rewardList.Length; counter++)
            {
                recordCounter++;
                dropDownList[recordCounter] = new CMM.DropDownData();
                dropDownList[recordCounter].DropDownValue = rewardList[counter].RewardValue.ToString();
                dropDownList[recordCounter].DropDownDescription = Functions.cmm_money(rewardList[counter].RewardValue);
            }
            return dropDownList;
        }
        public static Remaining[] GetRemaining()
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            Remaining[] theList = null;
            int counter = 0;
            try
            {
               
                data.StoredProcedure = "Amazon_Process";
                data.AddParam("@Type", "amazon-reward-count-available");
                dt = data.GetData(true, "Amazon.Remaining.GetRemaining");
                data.Dispose();
                theList = new Remaining[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    theList[counter] = new Remaining();
                    theList[counter].Loadrecord(row, "Remaining.GetRemaining");
                    counter++;
                }
            }
            catch (Exception ex)
            {
                Log log = new Log("Amazon.GetRemaining", Functions.WebsiteRootLocation());
                log.AddNote("Error", ex.Message);
                log.sendEmail = true;
                log.ErrorLog();
                
            }
            finally
            {
                dt.Dispose();
            }

            return theList;
        }

        public static string FocusBlogSendRewards()
        {
            string emailList =Functions.FormData("EmailList");
            string emailSubject = Functions.FormData("EmailSubject");
            string rewardAmountList = Functions.FormData("RewardAmountList");
            string originalEmailMessage = Functions.FormData("EmailBody");
            string emailFrom = Functions.FormData("EmailFrom");
            string emailBCC = Functions.FormData("EmailBCC");


            return FocusBlogSendRewards(emailList, emailSubject, rewardAmountList, originalEmailMessage, emailFrom, emailBCC);
        }
        public static string FocusBlogSendRewards(string emailList, string emailSubject, string rewardAmountList, string originalEmailMessage, string emailFrom, string emailBCC)
        {
            string[] emailListArray = Functions.Split(emailList);
            string[] rewardList = Functions.Split(rewardAmountList);
            string sendTime = Functions.FormData("SendTime");

            int emailsSent = 0;

            if (string.IsNullOrEmpty(sendTime))
            {
                sendTime = DateTime.Now.ToString();

            }
            if (emailListArray.Length == 1)
            {
                emailListArray = Functions.Split(emailList, "line");
            }


            for (int counter = 0; counter < emailListArray.Length; counter++)
            {
                string email = emailListArray[counter];

                string rewardCodeWrite = "";
                bool checkRewardCode = false;

                if (!string.IsNullOrEmpty(email))
                {
                    string rewardNote = emailSubject + ": " + email;
                                                           
                    rewardList = Functions.Split(rewardAmountList);
                    int rewardAmount = 0;

                    for (int rewardCounter = 0; rewardCounter < rewardList.Length; rewardCounter++)
                    {
                        #region
                        int findRewardAmount = Functions.cmm_cint(rewardList[rewardCounter]);

                        if (findRewardAmount > 0)
                        {
                            rewardAmount += findRewardAmount;
                            checkRewardCode = true;
                            // FullClaimReward
                            int rewardID = CMM.CMMAmazon.RedeemReward(findRewardAmount, rewardNote);
                            CMM.AmazonReward reward = new CMM.AmazonReward(rewardID);

                            if (!string.IsNullOrEmpty(reward.RewardCode))
                            {
                                rewardCodeWrite += "<strong>$" + reward.RewardValue + ":</strong> " + reward.RewardCode + "<br>";
                            }
                        }

                        #endregion
                    }


                    if ((!string.IsNullOrEmpty(rewardCodeWrite)) | (!checkRewardCode))
                    {
                        #region
                        emailsSent++;

                        string emailMessage = originalEmailMessage;

				        emailMessage = Functions.cmm_replace(emailMessage, "[AMOUNT]", rewardAmount);
                        emailMessage = Functions.cmm_replace(emailMessage, "[CODE]", rewardCodeWrite);
                        emailMessage = Functions.cmm_replace(emailMessage, System.Environment.NewLine, "<br>");
				
                        EmailScheduleLog emailScheduleLog = new EmailScheduleLog();
                        emailScheduleLog.EmailTo = email;
                        emailScheduleLog.EmailSubject = emailSubject;
                        emailScheduleLog.EmailMessage = emailMessage;
                        emailScheduleLog.EmailFrom = emailFrom;
                        emailScheduleLog.EmailBCC = emailBCC;
                        emailScheduleLog.SendTime = sendTime;
                        emailScheduleLog.EmailType = Email.FOCUSGROUP;
                        emailScheduleLog.Add();
                        
                     //   emailSend.Send();
                        #endregion
                    }
                }

            }//counter

            return CMM.JSON.jsonWrite(true, emailsSent + " Emails were scheduled");

        }

     

        public static string UploadCodes()
        {
            int rewardValue = Functions.cmm_cint(Functions.FormData("RewardValue"));
            string[] rewardCodes = Functions.Split(Functions.FormData("RewardCodes"),"line");
            int numUploaded = 0;

            for (int counter = 0; counter < rewardCodes.Length; counter++)
            {
                string rewardCode = rewardCodes[counter];

                if (rewardCode.IndexOf(",", 0) <= 0)
                {
                    rewardCode = Functions.cmm_replace(rewardCode, " ", ",");
                }

                string[] arrSerialNumber = Functions.Split(rewardCode);
                string serialNumber = "";
                switch (arrSerialNumber.Length)
                {
                    case 1:
 			            rewardCode = arrSerialNumber[0];
			            serialNumber = "N/A";
                       break;
                    case 2:
  			            rewardCode = arrSerialNumber[0];
			            serialNumber = arrSerialNumber[1];
                       break;
                }//switch

                if (!string.IsNullOrEmpty(rewardCode))
                {
                    DatabaseConnect data = new DatabaseConnect();
                    numUploaded++;
                    try
                    {
                       
                        data.StoredProcedure = "Amazon_Process";
                        data.AddParam("@type", "amazon-reward-add-new");
                        data.AddParam("@RewardCode", rewardCode);
                        data.AddParam("@SerialNumber", serialNumber);
                        data.AddParam("@Amount", rewardValue);
                        data.Execute(true);
                    }
                    catch (Exception ex)
                    {
                        
                        Log log = new Log("Amazon.UploadCodes", Functions.WebsiteRootLocation());
                        log.AddNote("Error", ex.Message);
                        log.sendEmail = true;
                        log.ErrorLog();
                        
                    }
                    finally
                    {
                        data.Dispose();
                    }                
                }

            }

            return CMM.JSON.jsonWrite(true, "Uploaded " + numUploaded + " Codes");
           
        }
        public class Report
        {
            public class Expiring
            {
                public int UserID = 0;
                 public string Name = "";
                 public string Email = "";
                public int January = 0;
                public int February = 0;
                public int March = 0;
                public int April = 0;
                public int May = 0;
                public int June = 0;
                public int July = 0;
                public int August = 0;
                public int September = 0;
                public int October = 0;
                public int November = 0;
                public int December = 0;
                public int Total = 0;
                public string LastLogin = "";
                public string LastStart = "";
                public int NumRewards = 0;
                public Expiring() { }

                public static Expiring[] GetData(string startDate = "", string endDate = "")
                {
                    DatabaseConnect data = new DatabaseConnect();
                    DataTable dt = null;
                    Expiring[] list = null;
                    int counter = -1;
                    int currentUserID = 0;
                    int userID = 0;
                    int numRecords = 0;
                    int monthlyReward = 0;

                    try
                    {
                       
                        data.StoredProcedure = "Amazon_Process";
                        data.AddParam("@Type", "amazon-expiring-report");
                        data.AddParam("@StartDate", startDate);
                        data.AddParam("@EndDate", endDate);
                        dt = data.GetData(true, "Amazon.Report.Expiring.GetData");

                        foreach (DataRow row in dt.Rows)
                        {
                            userID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "UserID", "Amazon.Report.Expiring.GetData"));
                            if (userID != currentUserID)
                            {
                                numRecords++;
                            }
                            currentUserID = userID;
                        }


                        currentUserID = 0;
                        list = new CMM.CMMAmazon.Report.Expiring[numRecords];

                        foreach (DataRow row in dt.Rows)
                        {
                            #region
                            userID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "UserID", "Amazon.Report.NotClaimed.GetData"));
                            if (userID != currentUserID)
                            {
                                counter++;
                               list[counter] = new Expiring();
                               list[counter].UserID = userID;
                               list[counter].Email = DatabaseConnect.DataRowField(row, "Email", "Amazon.Report.NotClaimed.GetData");
                               list[counter].Name = DatabaseConnect.DataRowField(row, "FirstName", "Amazon.Report.NotClaimed.GetData");
                            }

                            monthlyReward = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "MonthlyRewardAmount", "Amazon.Report.NotClaimed.GetData"));
                            int monthlyRewardCount = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "NumRewards", "Amazon.Report.NotClaimed.GetData"));
                            list[counter].NumRewards += monthlyRewardCount;

                            switch (Functions.cmm_cint(DatabaseConnect.DataRowField(row, "Month", "Amazon.Report.NotClaimed.GetData")))
                            {
                                case 1:
                                    list[counter].January = monthlyReward;
                                    break;
                                case 2:
                                    list[counter].February = monthlyReward;
                                    break;
                                case 3:
                                    list[counter].March = monthlyReward;
                                    break;
                                case 4:
                                    list[counter].April = monthlyReward;
                                    break;
                                case 5:
                                    list[counter].May = monthlyReward;
                                    break;
                                case 6:
                                    list[counter].June = monthlyReward;
                                    break;
                                case 7:
                                    list[counter].July = monthlyReward;
                                    break;
                                case 8:
                                    list[counter].August = monthlyReward;
                                    break;
                                case 9:
                                    list[counter].September = monthlyReward;
                                    break;
                                case 10:
                                    list[counter].October = monthlyReward;
                                    break;
                                case 11:
                                    list[counter].November = monthlyReward;
                                    break;
                                case 12:
                                    list[counter].December = monthlyReward;
                                    break;
                            }
                            currentUserID = userID;
                            #endregion
                        }

                        for (int dataCounter = 0; dataCounter < list.Length; dataCounter++)
                        {
                            Expiring record = list[dataCounter];

                            record.Total = record.January + record.February + record.March + record.April + record.May + record.June + record.July + record.August + record.September + record.October + record.November + record.December;

                           // CMM.User user = new User(record.UserID);

                        }

                    }
                    catch (Exception ex)
                    {
                        
                        Log log = new Log("Amazon.Report.Expiring.GetData", Functions.WebsiteRootLocation());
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
            }
        }

        public class Remaining
        {
            public int RewardValue = 0;
            public int NumRemaining = 0;

            public Remaining() { }

            public void Loadrecord(DataRow row, string additionalFields = "")
            {
                try
                {
                    this.RewardValue = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "RewardValue", "CMMAmazonRamining"));
                    this.NumRemaining = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "NumRemaining", "CMMAmazonRamining"));


                }
                catch (Exception ex)
                {
                    Log log = new Log("Amazon.Remaining.LoadRecord", Functions.WebsiteRootLocation());
                    log.AddNote("Error", ex.Message);
                    log.sendEmail = true;
                    log.ErrorLog();
                    
                }
            }
        }

        public class OustandingBalance
        {
            public int UserID = 0;
            public int RewardsExpired = 0;
            public int RewardAdjustment = 0;
            public int ReferralBonus = 0;
            public int UserSurveyEarned = 0;
            public int UserSurveyArchiveEarned = 0;
            public int TotalAssignedClaimed = 0;
            public int OutstandingBalance = 0;
             public string MaxDateStarted = "";
             public string DispositionCode = "";
             public string Email = "";



            public OustandingBalance() { }
            public void LoadRecord(DataRow row, string additionalFields = "")
            {
                try
                {
                    this.UserID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "UserID"));
                    this.RewardsExpired = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "RewardsExpired"));
                    this.RewardAdjustment = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "RewardAdjustment"));
                    this.ReferralBonus = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "ReferralBonus"));
                    this.UserSurveyEarned = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "UserSurveyEarned"));
                    this.UserSurveyArchiveEarned = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "RewardArchivedEarned"));
                    this.TotalAssignedClaimed = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "TotalAssignedClaimed"));
                    this.OutstandingBalance = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "OutstandingBalance"));
                    this.MaxDateStarted = Functions.cmm_date(DatabaseConnect.DataRowField(row, "MaxDateStarted"));
                    this.DispositionCode = DatabaseConnect.DataRowField(row, "DispositionCode");
                    this.Email = DatabaseConnect.DataRowField(row, "Email");


                }
                catch (Exception ex)
                {
                    Log log = new Log("Amazon.OustandingBalance.LoadRecord", Functions.WebsiteRootLocation());
                    log.AddNote("Error", ex.Message);
                    log.sendEmail = true;
                    log.ErrorLog();
                    
                }
            }

            public static string OustandingDropDown(Remaining[] rewardList, int outStandingBalance)
            {
                bool boxChecked = false;

                string dropDownList = "";
                dropDownList += "<option value='0'>Do Nothing</option>";
                dropDownList += "<option value='-1'>Expire Remaining Rewards</option>";

                for (int counter = 0; counter < rewardList.Length; counter++)
                {
                    int rewardValue = rewardList[counter].RewardValue;

                    if (rewardValue <= outStandingBalance)
                    {
                        if (rewardValue == outStandingBalance)
                        {
                            boxChecked = true;
                            dropDownList += "<option value='" + rewardValue + "' " + Functions.cmm_dropdown(rewardValue, outStandingBalance) + ">" + Functions.cmm_money(rewardValue) + "</option>";
                        }

                    }
                }
	
                if (!boxChecked)
                {
                    dropDownList = "";
                    dropDownList += "<option value='0'>Do Nothing</option>";
                    dropDownList += "<option value='-1'>Expire Remaining Rewards</option>";
                    for (int counter = 0; counter < rewardList.Length; counter++)
                    {
                        int rewardValue = rewardList[counter].RewardValue;

				        if (rewardValue <= outStandingBalance)
                        {
                            if (!boxChecked)
                            {
                                boxChecked = true;
 						        dropDownList += "<option value='" + rewardValue + "' selected>" + Functions.cmm_money(rewardValue) + "</option>";
                            }
                            else
                            {
						        dropDownList += "<option value='" + rewardValue + "'>" + Functions.cmm_money(rewardValue) + "</option>";
                            }
                        }
                    }//counter
                }
                return dropDownList;
            }
        }
        #endregion
    } //class Amazon

    [DataContract]
    [Serializable]
    public class AmazonUserClaimed
    {
        
        #region
        [DataMember]    public int          RewardValue     { get; set; }
        [DataMember]    public string   DateClaimed     { get; set; }
        [DataMember]    public string      RewardCode      { get; set; }
        [DataMember]    public int          RewardID        { get; set; }
        [DataMember]    public string   DateAssigned    { get; set; }
        [DataMember]
        public bool UserHideRewaward = false;
        #endregion
    }



    
}	//namespcae CMM