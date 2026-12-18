using System;
using System.Data;
using System.IO;
using System.Net.Mail;
using System.ComponentModel;
using System.Threading.Tasks;
using System.Linq;

namespace CMM
{
    
	public class Email
	{
        public const int RESEARCHFM = 7;
        public const int FOCUSGROUP =4;
        public const int CONNECT = 3;
        public const int PORTAL = 5;
        public const int ERROR = 6;
        public const int INTRANET = 2;
        public const int RESEARCHFM_IHEART = 8;

    
    
        #region

        public string To = "";
        public string Subject = "";
        public string Message = "";
        public string CC = "";       
        public string Category = "";
        public string ReplyTo = "";
        public string BCC = "";

        
        //default settings from EmailProductType, they can be overwritten
        public string From = "";
        public string FromName = "";
        public int EmailTemplateID = 0; //the email template structure
     
        public int EmailType = 0;
        public string EmailHTMLBody = "";
        public string SendTime = "";

        public int EmailRequestID = 0; //subsription

        public int CriticalMassMediaAppID = CMM.EmailLog.CriticalMassMediaApplicationID;

        private SmtpClient  smtp                { get; set; }
     
        public string AttachmentLocation = "";
        public bool HighPriority = false;

        

        //success
        public bool SendSuccess = true;
         public string SendError = "";

        #endregion

      
        #region

       
        public Email(int emailType, int emailVerbiageID = 0)
        {

            string smtpServer = "mta01.iheartmedia.com"; //relay.iheartmedia.com
            switch (emailType)
            {
                case Email.RESEARCHFM:
                case Email.FOCUSGROUP:
                    //   GlobalSettings sendGridUserName = new GlobalSettings(20);
                    // GlobalSettings sendGridPassword = new GlobalSettings(21);

                    // System.Net.NetworkCredential credentialsResearchFM = new System.Net.NetworkCredential(sendGridUserName.GlobalSettingValue, sendGridPassword.GlobalSettingValue);
                    //this.smtp = new SmtpClient("smtp.sendgrid.net", 587);
                    // smtp.Credentials = credentialsResearchFM;
                    // 
            //        System.Net.NetworkCredential credentialsResearchFM = new System.Net.NetworkCredential("usa\\cmm_backup", "Password1");
                    this.smtp = new SmtpClient(smtpServer, 25);
                  //  smtp.Credentials = credentialsResearchFM;
                    this.FromName = "Research.FM Support";
                    this.From = "support@research.fm";

                    break;
                
                case Email.CONNECT:
                    //System.Net.NetworkCredential credentialsConnect = new System.Net.NetworkCredential("usa\\cmm_backup", "Password1");
                    this.smtp = new SmtpClient(smtpServer, 25);
                    //smtp.Credentials = credentialsConnect;                                        
                    break;
                case Email.PORTAL:
                 //   System.Net.NetworkCredential credentialsPortal = new System.Net.NetworkCredential("usa\\cmm_backup", "Password1");
                    this.smtp = new SmtpClient(smtpServer, 25);
                    //smtp.Credentials = credentialsPortal;                   
                    break;
                case Email.ERROR:
                    //System.Net.NetworkCredential credentialsError = new System.Net.NetworkCredential("usa\\cmm_backup", "Password1");
                    this.smtp = new SmtpClient(smtpServer, 25);
                    //smtp.Credentials = credentialsError;                   
                    break;
                case Email.INTRANET:                    
                   // System.Net.NetworkCredential credentialsCriticalMassMedia = new System.Net.NetworkCredential("usa\\cmm_backup", "Password1");
                    this.smtp = new SmtpClient(smtpServer, 25);
                  //  smtp.Credentials = credentialsCriticalMassMedia;                   
                    break;
                case Email.RESEARCHFM_IHEART:
                 //   System.Net.NetworkCredential credentialsResearchFM_iHeartMedia = new System.Net.NetworkCredential("usa\\cmm_backup", "Password1");
                    this.smtp = new SmtpClient(smtpServer, 25);
                  //  smtp.Credentials = credentialsResearchFM_iHeartMedia;
                    break;
            }

            //
            this.EmailType = emailType;
            //load the emailProductType for this email type and then setup some settings
            EmailProductType emailProductType = new EmailProductType(emailType);
            this.From = emailProductType.DefaultFrom;
            this.FromName = emailProductType.DefaultFromName;
            this.EmailTemplateID = emailProductType.DefaultEmailTemplateID;

            //if we past in a verbiage, then get the information
            if (emailVerbiageID > 0)
            {
                EmailTemplateVerbiage emailTemplateVerbiage = new EmailTemplateVerbiage(emailVerbiageID);

                this.Message = emailTemplateVerbiage.EmailBody;
                this.Subject = emailTemplateVerbiage.EmailSubject;

                if (emailTemplateVerbiage.EmailTemplateID > 0)
                {
                    this.EmailTemplateID = emailTemplateVerbiage.EmailTemplateID;
                }
                //update the last time it was used and increase 
                int timesUsed = emailTemplateVerbiage.TimesUsed;
                timesUsed++;
                emailTemplateVerbiage.Update("LastUsed", "getdate()");
                emailTemplateVerbiage.Update("TimesUsed", timesUsed);


                if (!string.IsNullOrEmpty(emailTemplateVerbiage.DefaultEmailFrom))
                {
                    this.From = emailTemplateVerbiage.DefaultEmailFrom;
                    this.FromName = "";
                }                
            }
        }

        #endregion
        //****************************************************************************************************************
        //                                                    METHODS
        //****************************************************************************************************************
        #region
        
        public void GetTemplateHTML()
		{
			//******************************************************************************
			//This function is designed to retrieve a TEMPLATE that has all the 
			//images, etc, and a [MESSAGE] block that will be replaced with
			//Text from the email being sent
			//******************************************************************************			
			string fileLine = "";
			string emailHTML = "";

            EmailTemplate emailTemplate = new EmailTemplate(this.EmailTemplateID);
            EmailProductType emailProductType = new EmailProductType(emailTemplate.ProductTypeID);

            //******************************************************************************
			//build the FULL Path of the email to use
			//******************************************************************************
			string templateFullPath = Globals.EmailTemplatePath() + emailProductType.FolderName + "\\" + emailTemplate.FileName;
									
			try 
			{
				//******************************************************************************
				//no open up the file and read from it
				//******************************************************************************
				StreamReader objReader = new StreamReader(templateFullPath);
				do 
				{
					fileLine = objReader.ReadLine();
					if ((fileLine != null)) 
					{
						emailHTML += fileLine;
					}
				} 
				while (!(fileLine == null));
				objReader.Close();
			} 
			catch 
			{
			
			}
			
			//******************************************************************************
			//if for some reason we returned nothing, then just set the 
			//value to return to the [MESSAGE] tag
			//******************************************************************************
			if (string.IsNullOrEmpty(emailHTML))
			{
				emailHTML = "[MESSAGE]";
			}

            this.Message = Functions.cmm_replace(emailHTML, "[MESSAGE]", this.Message);

            //******************************************************************************
            //replace some other possible text 
            //******************************************************************************
            this.Message = Functions.cmm_replace(this.Message, "<br>", "<br />");
            this.Message = Functions.cmm_replace(this.Message, "[YEAR]", Functions.cmm_cstr(DateTime.Now.Year));

        }
        public static void SmtpClient_OnCompleted(object sender, AsyncCompletedEventArgs e)
        {
            //Get the Original MailMessage object
            MailMessage mail = (MailMessage)e.UserState;

            if (e.Cancelled)
            {
            }
            if (e.Error != null)
            {
            }
            else
            {
            }
            mail.Dispose();
            
        }


        public void Send()
        {
            try
            {
                //******************************************************************************
                //This function will read from the global EMAIL Variables and send an email
                //based on those values
                //******************************************************************************	

                //build the Email Body
                this.GetTemplateHTML();

                //******************************************************************************
                // 11.18.2013 - Added ReplyTo field so helpdesk can simply hit 'reply'
                //******************************************************************************
                if (string.IsNullOrEmpty(this.ReplyTo))
                {
                    this.ReplyTo = this.From;
                }            
     
                //******************************************************************************
                //if we don't have anything to send, then exit the function
                //******************************************************************************
                if (string.IsNullOrEmpty(this.Message))
                {
                    return;
                }

                //******************************************************************************
                //if we are trying to send an email to a GROUP, get the list
                //******************************************************************************
                if (this.EmailRequestID > 0)
                {
                    if (!string.IsNullOrEmpty(this.To))
                    {
                        this.To += ";";
                    }
                    this.To += EmailList(EmailRequestID);
                    //let's update times use
                    EmailRequests emailRequest = new EmailRequests(this.EmailRequestID);
                    emailRequest.TimesUsed++;
                    emailRequest.Update("TimesUsed", emailRequest.TimesUsed);
                    emailRequest.Update("LastUsed", "getdate()");
                }


                //******************************************************************************
                //if research email, then we want to update a view things, if they haven't already
                //******************************************************************************
                switch (this.EmailType)
                {
                    case Email.RESEARCHFM:
                    case Email.RESEARCHFM_IHEART:
                    //    this.Message = this.Message.Replace("[OPTOUT]", EmailJob.OptOutLink(this.To, "html"));
                        this.Message = this.Message.Replace("[SUPPORT]", ResearchFM.ContactSupportLink(0, "", "html"));
                        break;
                }

                //******************************************************************************
                //If nobody wants it then don't send itf
                //******************************************************************************
                if (string.IsNullOrEmpty(Functions.cmm_cstr(this.To)))
                {
                        /* added this 5.10.18 - djr */
                        this.To = Globals.MASTER_EMAIL;
                    this.Message = "<strong>THERE WAS NO EMAIL IN THE TO VALUE</strong<br><br>" + this.Message;

                    return; 
                }

                //******************************************************************************
                //so let's create our mail object so we can send
                //******************************************************************************
                MailMessage mail = new MailMessage();

                //set the addresses
                if (string.IsNullOrEmpty(this.From))
                {
                    this.From = this.To;
                }
                mail.From = new MailAddress(this.From, this.FromName);

                //******************************************************************************
                //split out the TO emails into an array, and loop through and add themn
                //to the mail object
                //******************************************************************************
                string[] emailList = Functions.Split(this.To, ";");

                for (int counter = 0; counter <= (emailList.Length - 1); counter++)
                {

                    if (!string.IsNullOrEmpty(emailList[counter]))
                    {
                        mail.To.Add(emailList[counter]);
                    }
                }

                //******************************************************************************
                //set the replyTo
                //******************************************************************************
                mail.ReplyToList.Add(this.ReplyTo);

                //******************************************************************************
                //if we have a BCC then add that
                //******************************************************************************
                if (!string.IsNullOrEmpty(this.BCC))
                {
                    string[] emailBCCList = Functions.Split(this.BCC, ";");
                    for (int counter = 0; counter < emailBCCList.Length; counter++)
                    {
                        if (!string.IsNullOrEmpty(emailBCCList[counter]))
                        {
                            mail.Bcc.Add(emailBCCList[counter]);
                        }
                    }
                }

                if (!string.IsNullOrEmpty(this.CC))
                {
                    string[] emailCCList = Functions.Split(this.CC, ";");
                    for (int counter = 0; counter < emailCCList.Length; counter++)
                    {
                        if (!string.IsNullOrEmpty(emailCCList[counter]))
                        {
                            mail.CC.Add(emailCCList[counter]);

                        }
                    }
                }
           
           
                //set the content
                mail.Subject = this.Subject;
                mail.Body = Functions.HTMLDecode(this.Message);
                mail.IsBodyHtml = true;

                if (!string.IsNullOrEmpty(this.AttachmentLocation))
                {
                    string[] attachmentList = Functions.Split(this.AttachmentLocation, ";");

                    if (attachmentList.Length > 1)
                    {
                        //sort the list
                        CMM.Email.Attachments[] attachmentSort = CMM.Email.Attachments.SortAttachment(attachmentList);

                        for (int attachmentCounter = 0; attachmentCounter < attachmentSort.Length; attachmentCounter++)
                        {
                            CMM.Email.Attachments attachFile = attachmentSort[attachmentCounter];

                            if (Functions.FileExists(attachFile.AttachmentFile))
                            {
                                System.Net.Mail.Attachment attachment;
                                attachment = new System.Net.Mail.Attachment(attachFile.AttachmentFile );
                                mail.Attachments.Add(attachment);
                            }
                        }
                    }
                    else
                    {
                        string attachFile = Functions.cmm_cstr(this.AttachmentLocation);

                        if (Functions.FileExists(attachFile))
                        {

                            System.Net.Mail.Attachment attachment;
                            attachment = new System.Net.Mail.Attachment(attachFile);
                            mail.Attachments.Add(attachment);
                        }

                    }
                }
           
                //******************************************************************************
                //if we have a category then add it to the header
                //******************************************************************************
                if (!string.IsNullOrEmpty(this.Category))
                {
                    mail.Headers.Add("X-SMTPAPI", "{\"category\": \"" + this.Category + "\"}");
                }

                if (this.HighPriority)
                {
                    mail.Priority = MailPriority.High;
                }

                //******************************************************************************
                //let's send it
                //******************************************************************************

                if (Functions.DebugStatus())
                {
                    this.smtp.Send(mail);
                }
                else
                {

                    this.smtp.DeliveryMethod = SmtpDeliveryMethod.Network;
                    this.smtp.Send(mail);
                    this.smtp.Dispose();

                    
                }

                //log 2.20.24
                CMM.EmailLog emailLog = new EmailLog();
                emailLog.EmailSubject = mail.Subject;
                emailLog.EmailTo = mail.To.ToString();
                emailLog.EmailBody = mail.Body;
                emailLog.CriticalMassMediaAppID = this.CriticalMassMediaAppID;
                emailLog.Add();

            } 
            catch (Exception ex)
            {
                this.SendSuccess = false;
                //this.SendError = ex.InnerException.ToString();
            }

        } //SendEmail

        
        static async Task ExecuteSendGrid(Email email)
        {
            /*
            string apiKey = CMM.GlobalSettings.GetValue(223);

            var client = new SendGridClient(apiKey);
            var from = new EmailAddress(email.From, email.FromName);
            var subject = email.Subject;
            var to = new EmailAddress(email.To); //, "Example User");
            var plainTextContent = "test";
            var htmlContent = email.Message;
            //   var msg = MailHelper.CreateSingleEmail(from, to, subject, plainTextContent,htmlContent);


            var msg = new SendGridMessage
            {
                From = from,
                Subject = subject,
                PlainTextContent = plainTextContent,
                HtmlContent = Functions.HTMLDecode(htmlContent)
            };
            msg.AddTo(to);
           
            if (!string.IsNullOrEmpty(email.BCC))
            {
                msg.AddBcc(email.BCC);
            }
            var response = await client.SendEmailAsync(msg).ConfigureAwait(false);

            CMM.Functions.cmm_write(response.StatusCode);
            */
        }


        #endregion


      
        //****************************************************************************************************************
        //                                                    STATIC METHODS
        //****************************************************************************************************************
        #region

        public static string GetTemplateHTML(string _templateFolder, string _templateName)
        {
            //******************************************************************************
            //This function is designed to retrieve a TEMPLATE that has all the 
            //images, etc, and a [MESSAGE] block that will be replaced with
            //Text from the email being sent
            //******************************************************************************			
            string fileLine = "";
            string emailHTML = "";

            //******************************************************************************
            //build the FULL Path of the email to use
            //******************************************************************************
            string templateFullPath = Globals.EmailTemplatePath() + _templateFolder + "\\" + _templateName;

            try
            {
                //******************************************************************************
                //no open up the file and read from it
                //******************************************************************************
                StreamReader objReader = new StreamReader(templateFullPath);
                do
                {
                    fileLine = objReader.ReadLine();
                    if ((fileLine != null))
                    {
                        emailHTML += fileLine;
                    }
                }
                while (!(fileLine == null));
                objReader.Close();
            }
            catch
            {

            }

            //******************************************************************************
            //if for some reason we returned nothing, then just set the 
            //value to return to the [MESSAGE] tag
            //******************************************************************************
            if (string.IsNullOrEmpty(emailHTML))
            {
                emailHTML = "[MESSAGE]";
            }

            return emailHTML;

        }				
        
       
		public static string EmailList(int emailRequestID)
		{
			//******************************************************************************
			//based on the email setting type (via intranet) it will pull a list of users
			//for that email
			//******************************************************************************
			string emailList = "";
			string email = "";
			DataTable dt = null;
				
			DatabaseConnect data = new DatabaseConnect();

            data.StoredProcedure = "AdminEmailRequests_Processes";
			data.AddParam("@type", "emailrequest-personnel-list");
			data.AddParam("@EmailRequestID", emailRequestID);
            dt = data.GetData(true, "Email.EmaiList");
				
			foreach(DataRow row in dt.Rows)
			{
                email = Functions.cmm_cstr(row["Email"]);
				if (!string.IsNullOrEmpty(email)) 
				{
					//check if the list is empty
					//if it's not then add a semicolon
					if (!string.IsNullOrEmpty(emailList)) 
					{
						emailList += ";";
					}
					//add the email to the list
					emailList += email;
				}
			}

            if (Functions.DebugStatus())
            {
                emailList = CMM.Globals.MASTER_EMAIL;
            }
			
			return emailList;
        }
        public static string EmailList(string fileType, int stationID)
        {
            //******************************************************************************
            //based on the email setting type (via intranet) it will pull a list of users
            //for that email
            //******************************************************************************
            string emailList = "";
            string email = "";
            DataTable dt = null;

            DatabaseConnect data = new DatabaseConnect();

            data.StoredProcedure = "sp_cw_List_Of_Email_Users";
            data.AddParam("@File_Type", fileType);
            data.AddParam("@Client_ID", stationID);
            data.AddParam("@is_CC", "1");
            dt = data.GetData(true, "Email.EmaiList(type,stationid)");

            foreach (DataRow row in dt.Rows)
            {
                email = Functions.cmm_cstr(row["Email"]);
                if (!string.IsNullOrEmpty(email))
                {
                    //check if the list is empty
                    //if it's not then add a semicolon
                    if (!string.IsNullOrEmpty(emailList))
                    {
                        emailList += ";";
                    }
                    //add the email to the list
                    emailList += email;
                }
            }
            dt.Dispose();
            data.Dispose();

            return emailList;
        }
        public static string CalloutEmailList(int stationID)
        {
            //******************************************************************************
            //based on the email setting type (via intranet) it will pull a list of users
            //for that email
            //******************************************************************************
            string emailList = "";
            string email = "";
            DataTable dt = null;

            
            DatabaseConnect data = new DatabaseConnect();

            data.StoredProcedure = "Project_Process";
            data.AddParam("@Type", "project-callout-email-list");
            data.AddParam("@StationID", stationID);
            dt = data.GetData(true, "Email.CalloutEmailList");

            foreach (DataRow row in dt.Rows)
            {
                email = Functions.cmm_cstr(row["Email"]);
                if (!string.IsNullOrEmpty(email))
                {
                    //check if the list is empty
                    //if it's not then add a semicolon
                    if (!string.IsNullOrEmpty(emailList))
                    {
                        emailList += ";";
                    }
                    //add the email to the list
                    emailList += email;
                }
            }
            dt.Dispose();
            data.Dispose();

            return emailList;
        }
        public static string ShortCodes(string writeText, int projectID = 0)
        {
            
            writeText = Functions.cmm_replace(writeText, "{hr}", "<hr>");
            writeText = Functions.cmm_replace(writeText, "{strong}", "<strong>");
            writeText = Functions.cmm_replace(writeText, "{/strong}", "</strong>");
            writeText = Functions.cmm_replace(writeText, "{u}", "<u>");
            writeText = Functions.cmm_replace(writeText, "{/u}", "</u>");
            writeText = Functions.cmm_replace(writeText, "{i}", "<i>");
            writeText = Functions.cmm_replace(writeText, "{/i}", "</i>");
            writeText = Functions.cmm_replace(writeText, "{line}", "<br/>");
            writeText = Functions.cmm_replace(writeText, "{b}", "<strong>");
            writeText = Functions.cmm_replace(writeText, "{/b}", "</strong>");
            writeText = Functions.cmm_replace(writeText, "{B}", "<strong>");
            writeText = Functions.cmm_replace(writeText, "{/B}", "</strong>");

            writeText = Functions.cmm_replace(writeText, "{font-yellow}", "<span class=\"yellow-font\">");
            writeText = Functions.cmm_replace(writeText, "{/font-yellow}", "</span>");
            writeText = Functions.cmm_replace(writeText, "{font-red}", "<span class=\"red-font\">");
            writeText = Functions.cmm_replace(writeText, "{/font-red}", "</span>");
            writeText = Functions.cmm_replace(writeText, "{font-blue}", "<span class=\"blue-font\">");
            writeText = Functions.cmm_replace(writeText, "{/font-blue}", "</span>");

            writeText = Functions.cmm_replace(writeText, "{block-yellow}", "<span class=\"yellow-block\">");
            writeText = Functions.cmm_replace(writeText, "{/block-yellow}", "</span>");
            writeText = Functions.cmm_replace(writeText, "{block-red}", "<span class=\"red-block\">");
            writeText = Functions.cmm_replace(writeText, "{/block-red}", "</span>");
            writeText = Functions.cmm_replace(writeText, "{block-blue}", "<span class=\"blue-block\">");
            writeText = Functions.cmm_replace(writeText, "{/block-blue}", "</span>");

            writeText = Functions.cmm_replace(writeText, "{img}", "<img src=\"" + Functions.WebsiteRootLocation() + "/hooks/media/survey" + projectID + "/");
            writeText = Functions.cmm_replace(writeText, "{/img}", "\"/>");
            writeText = Functions.cmm_replace(writeText, "\r\n", "<br />");
            writeText = Functions.cmm_replace(writeText, "{line}", "<br />");
            writeText = Functions.cmm_replace(writeText, "<br>", "<br />");
            writeText = Functions.cmm_replace(writeText, "{center}", "<center>");
            writeText = Functions.cmm_replace(writeText, "{/center}", "<center>");
            writeText = Functions.cmm_replace(writeText, "{/}", "");
            writeText = Functions.cmm_replace(writeText, "[YEAR]", DateTime.Now.Year.ToString());
            writeText = Functions.cmm_replace(writeText, "{YEAR}", DateTime.Now.Year.ToString());

            writeText = Functions.cmm_text(writeText);
            return writeText;
        }
        #endregion



        public static void SendErrorEmail(string processName, string errorMessage)
        {
            CMM.Email cmmEmail = new CMM.Email(Email.INTRANET, 250);

            cmmEmail.Message = Functions.cmm_replace(cmmEmail.Message, "[PROCESS]", processName);
            cmmEmail.Subject = Functions.cmm_replace(cmmEmail.Subject, "[PROCESS]", processName);
            cmmEmail.Message = Functions.cmm_replace(cmmEmail.Message, "[ERROR_MESSAGE]", errorMessage);
            cmmEmail.To = Globals.MASTER_EMAIL;
            cmmEmail.Send();

        }


        public class Attachments
        {
            public string AttachmentFile = "";
            public string FileName = "";
            public int MainOrder = 999999;
            public int ShowOrder = 0;
            public bool ValidRecord = false;

            public Attachments()
            {

            }

            public static Attachments[] SortAttachment(string[] attacmentList)
            {
                string demoOrder = "18-49, 25-54, 18-34";
                string[] demoArray = Functions.Split(demoOrder);

                Attachments[] attachmentList = new Attachments[attacmentList.Length];

                for (int counter = 0; counter < attachmentList.Length; counter++)
                {
                    string attachmentFile = attacmentList[counter];

                    attachmentList[counter] = new Attachments();
                    attachmentList[counter].ShowOrder = counter;
                    attachmentList[counter].AttachmentFile = attachmentFile;

                    if (Functions.FileExists(attachmentFile))
                    {
                        FileInfo file = new FileInfo(attachmentFile);
                        string fileName = file.Name;
                        attachmentList[counter].FileName = fileName;
                        attachmentList[counter].ValidRecord = true;
                    }
                }

                //filter out any bad records
                attachmentList = Array.FindAll(attachmentList, x => x.ValidRecord);

                int findLocation = 0;
                for (int counter = 0; counter < attachmentList.Length; counter++)
                {
                   CMM.Email.Attachments attachment = attachmentList[counter];

                    for (int demoCounter = 0; demoCounter < demoArray.Length; demoCounter++)
                    {
                        string demoName = Functions.cmm_cstr(demoArray[demoCounter]);
                        findLocation = Functions.FindStringLocation(attachment.FileName, demoName);
                        if (findLocation == 0)
                        {
                            attachment.MainOrder = demoCounter;
                        }
                    }                  
                }
                attachmentList = attachmentList.OrderBy(t => t.MainOrder).ThenBy(t => t.ShowOrder).ToArray();

                return attachmentList;
            }
        }
    } //class Email
}	//namespcae CMM