using System;

namespace CMM
{
	public class Log
	{
       
        #region

        public string      function;
        public DateTime    startTime;
		public DateTime    endTime;
		public string      notes;
		public string      who;
		public bool         sendEmail;
		public string      website;
         public string email = CMM.Globals.MASTER_EMAIL;

        #endregion

        
        #region
        public Log(string functionName = "", string localWebsite = "")
		{
            this.AddNote("Function", functionName);
            notes += "<br>*******************************************************************************************<br>";
            startTime = DateTime.Now;
            function = functionName;
			sendEmail = false;
			website = localWebsite;
		}
        #endregion

       
       

       
        #region

        public void ErrorLog()
		{
            //only if we want to send this error log
            if (this.sendEmail)
            {
                this.AddNote("UserName", Functions.CurrentUser());

                Email email = new Email(CMM.Email.ERROR, 0);
               
                email.To = this.email;
                email.CC = CMM.Globals.MASTER_EMAIL;                   
                email.From = CMM.Globals.MASTER_EMAIL;
                email.Subject = "Error Log: " + this.website;
                email.Message += Functions.cmm_text(this.notes);              
                email.Send();
            }

			return;
		}
		
		public void DELETE_WriteLog1(string message = "")
		{
            DateTime startTime = this.startTime;
            DateTime endTime = DateTime.Now;

            TimeSpan span = endTime.Subtract ( startTime );
            double milliseconds = span.TotalMilliseconds;

            AddNote("END TIME", DateTime.Now.ToLongTimeString());
            notes += "TOTAL Milliseconds: " + milliseconds + ": Message: " + message + ";  Function: " + this.function + "<br/>";
            notes += "*******************************************************************************************<br><br>";
		}
		
		public void AddNote(string _title, object _message)
		{
            if (string.IsNullOrEmpty(_message.ToString()))
            {
                notes += _title + "<br>";
            }
            else
            {
                notes += "<strong>" + _title + ":</strong> " + _message.ToString() + "<br/>";
            }
            notes += "<strong>TimeStamp:</strong> " + DateTime.Now + "<br/>";
            return;
        }

        

        #endregion     
    } //class Log
}	//namespcae CMM