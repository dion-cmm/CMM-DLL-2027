using System;
using System.IO;

namespace CMM
{
    public class Processes
    {

        public class USALogin
        {
            public static string IntranetLogin(string username = "", string password = "")
            {
                CMM.Cookies.SetCookie("UserID", 0);
                string returnValue = "";

                if (string.IsNullOrEmpty(username))
                {
                    username = Functions.FormData("user_name");
                }

                if (string.IsNullOrEmpty(password))
                {
                    password = Functions.FormData("user_pass");
                }

                //	'make sure the email and password values are cleaned up
                username = Functions.cmm_cstr(username);
                username = Functions.LowerCase(username);
                username = Functions.cmm_replace(username, "usa\\", "");
                username = Functions.cmm_replace(username, "usa/", "");
                password = Functions.cmm_cstr(password);

                if (string.IsNullOrEmpty(username))
                {
                    return "Please enter a USA username";
                }

                if (string.IsNullOrEmpty(password))
                {
                    return "Please enter a password";
                }

                returnValue = CMM.Personnel.LoadByLoginGetID(username, password, true);
                if (Functions.cmm_isNumeric(returnValue))
                {
                    CMM.Cookies.SetCookie("UserID", Functions.cmm_cint(returnValue));
                    return returnValue;
                }
                else
                {
                    //let's check the contractor account
                    #region
                    returnValue = Functions.cmm_cstr(Personnel.LoadByContractorLogin(username, password));
                    if (returnValue != "0")
                    {
                        CMM.Personnel contractorPersonnel = new Personnel(CMM.Functions.cmm_cint(returnValue));
                        if (contractorPersonnel.ContractorAllowIntranet)
                        {
                            //if it doesn't equal 0 then we have a contractor
                            CMM.Cookies.SetCookie("UserID", returnValue);
                            return returnValue;
                        }
                    }
                    #endregion

                    return "Your login credentials can't be validated using Active Directory<br>If you have changed your password recently, make sure your browser isn't using AutoFill in your password box ";
                }
            }
            public static string ConnectLogin(string username = "", string password = "", int userID = 0)
            {
                CMM.Cookies.SetCookie("uid", 0);
                string returnValue = "";

                if (userID == 0)
                {

                    //get the values
                    if (string.IsNullOrEmpty(username))
                    {
                        username = Functions.FormData("user_name");
                    }
                    if (string.IsNullOrEmpty(password))
                    {
                        password = Functions.FormData("user_pass", false);
                    }

                    //make username lowercase and trim
                    username = Functions.cmm_cstr(username);
                    username = Functions.LowerCase(username);

                    //see if we can find the user, by email (if someone used email as username)
                    Personnel personnel = new Personnel(username);
                    if (personnel.PersonnelID > 0)
                    {
                        username = personnel.NetworkLogin;
                    }


                    //make sure the email and password values are cleaned up
                    username = Functions.cmm_cstr(username);
                    username = Functions.LowerCase(username);
                    username = Functions.cmm_replace(username, "usa\\", "");
                    username = Functions.cmm_replace(username, "usa/", "");

                    //make sure that have valid username/password entries
                    #region
                    if (string.IsNullOrEmpty(username))
                    {
                        return "Please enter a USA login or UserName";
                    }
                    if (string.IsNullOrEmpty(password))
                    {
                        return "Please enter a password";
                    }
                    #endregion

                    /*****************************************/
                    //check if this is the global users
                    /*****************************************/
                    #region
                    if (username == "connect-global")
                    {
                        string checkPassword = GlobalSettings.GetValue(109);
                        if (checkPassword == password)
                        {
                            int checkGlobalUserID = CMM.Functions.cmm_cint(GlobalSettings.GetValue(110));
                            if (checkGlobalUserID > 0)
                            {
                                CMM.Cookies.SetCookie("uid", checkGlobalUserID);
                                return checkGlobalUserID.ToString();
                            }
                            else
                            {
                                return "Can't Find Global User Settings";
                            }
                        }
                        else
                        {
                            return "Invalid Global User Password";
                        }
                    }
                    #endregion

                    /*****************************************/
                    //let's check the contractor account
                    /*****************************************/
                    #region
                    returnValue = Functions.cmm_cstr(Personnel.LoadByContractorLogin(username, password));
                    if (returnValue != "0")
                    {
                        //if it doesn't equal 0 then we have a contractor
                        CMM.Cookies.SetCookie("uid", returnValue);
                        return returnValue;
                    }
                    #endregion

                    /*****************************************/
                    //let's check the active directory
                    /*****************************************/
                    #region
                    returnValue = CMM.Personnel.LoadByLoginGetID(username, password, false);
                    if (!Functions.cmm_isNumeric(returnValue))
                    {
                        return "Your login credentials can't be validated using Active Directory<br>If you have changed your password recently, make sure your browser isn't using AutoFill in your password box ";
                    }
                    #endregion

                    userID = Functions.cmm_cint(returnValue);
                }

                CMM.Cookies.SetCookie("uid", userID);
                returnValue = userID.ToString();

                return returnValue;
            }
            public static int PortalUSALogin(string username, string password)
            {
                string returnValue = "";
                int userID = 0;

                //	'make sure the email and password values are cleaned up
                username = Functions.cmm_cstr(username);
                username = Functions.LowerCase(username);
                username = Functions.cmm_replace(username, "usa\\", "");
                username = Functions.cmm_replace(username, "usa/", "");
                password = Functions.cmm_cstr(password);

                //we can't login, bedause we don't have username or password
                if (string.IsNullOrEmpty(username) | string.IsNullOrEmpty(password))
                {
                    return userID;
                }

                returnValue = CMM.Personnel.LoadByLoginGetID(username, password, false);
                userID = Functions.cmm_cint(returnValue);

                return userID;
            }
            public static string ConnectLoginAsSomeone(int newUserID = 0)
            {
                int userID = Functions.ConnectUserID(true);
                CMM.Personnel personnel = new CMM.Personnel(userID);

                if (!personnel.CMMEmployee)
                {
                    CMM.Error.ErrorPage("C-1000.01");
                    return "";
                }

                if (newUserID == 0)
                {
                    CMM.Error.ErrorPage("C-1000.02");
                    return "";
                }


                personnel = new CMM.Personnel(newUserID);
                if ((string.IsNullOrEmpty(personnel.Name)) | (string.IsNullOrEmpty(personnel.NetworkLogin)))
                {
                    CMM.Error.ErrorPage("C-1000.03");
                    return "";
                }

                return CMM.Processes.USALogin.ConnectLogin("", "", newUserID);
            }
            public static string ConnectLogout()
            {
                CMM.Cookies.SetCookie("uid", "");
                return "";
            }
        }

        public static void ClearOutFolders(string path)
        {
            //clear out path
            string[] directoryList = Directory.GetDirectories(path); ;

            for (int counter = 0; counter < directoryList.Length; counter++)
            {
                DirectoryInfo di = new DirectoryInfo(directoryList[counter]);
                string folderName = di.Name;
                string newPath = path + folderName;
                ClearOutFolders(newPath);
            }

            string[] fileList = Directory.GetFiles(path);

            if (fileList.Length == 0)
            {
                return;
            }

            for (int counter = 0; counter < fileList.Length; counter++)
            {
                FileInfo file = new FileInfo(fileList[counter]);
                DateTime creationTime = file.CreationTime;

                int dateDiff = Functions.cmm_dateDiff(Functions.Today(), creationTime.ToString(), "d");

            }
        }

    }
}
