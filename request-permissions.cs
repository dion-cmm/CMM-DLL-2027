

namespace CMM
{
    public class RequestPermissions
    {
        /*************************************************************************/
        private const int CriticalMassMediaAppID = 80;
        /*************************************************************************/


        public RequestPermissions()
        { }

        public static string ConnectRequestPermissions(string requestText, bool demoTest = false)
        {//djr - 5.18.17
            int personnelID = 0;

            if (demoTest)
            {
                personnelID = 36353;
            }
            else
            {
                personnelID = CMM.Functions.ConnectUserID(true);
            }
            Personnel personnel = new CMM.Personnel(personnelID);


            if (personnel.PersonnelID == 0)
            {
                return JSON.jsonWrite(false, "There was a problem, logout and log back in and try again");
            }

            if (string.IsNullOrEmpty(personnel.Email))
            {
                return JSON.jsonWrite(false, "Couldn't get your email");

            }

            if (string.IsNullOrEmpty(requestText))
            {
                return JSON.jsonWrite(false, "Need to enter your request");
            }

            Email email = new CMM.Email(CMM.Email.CONNECT, 0);
            email.EmailRequestID = 138;
            email.CC = personnel.Email;
            email.From = personnel.Email;
            email.Subject = "Client Side Permission Request";
            email.Message = "<strong>Request From:</strong> " + personnel.Name + "<br><br>";
            email.Message += "<strong>Email:</strong> " + personnel.Email + "<br><br>";
            email.Message += "<strong>Information:</strong><br>";
            email.Message += CMM.Functions.cmm_text(requestText);
            email.Send();

            return JSON.jsonWrite(true, "Your request has been submitted");
        }

        /*************************************************************************/
        //permissions
        /*************************************************************************/
        #region
        public static bool Access(Personnel personnel)
        {
            //let's check if the app is turned off
            #region
            CMM.CriticalMassMediaApp cmmApp = new CriticalMassMediaApp(RequestPermissions.CriticalMassMediaAppID);
            if (cmmApp.TurnOffApplication)
            {
                return false;
            }
            #endregion

            return true;


        }
        #endregion
    }
}
