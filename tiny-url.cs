using System;
using System.Data;

namespace CMM
{
    public class TinyURL
    {
        //****************************************************************************************************************
        public const int MasterTableID = 311;

        public int TinyUrlID = 0;
         public string ShortCode = "";
        public int UserSurveyID = 0;
        public string Link = "";
        public bool FocusBlogPlatform = false;
         public string DateAdded = "";
        //****************************************************************************************************************


        //****************************************************************************************************************
        public TinyURL()
        {

        }
        public TinyURL(int tinyUrlID)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            string localFunction = "TinyUrl()";
            try
            {
                data.StoredProcedure = "TinyURL_Process";
                data.AddParam("@Type", "tiny-url-information-by-id");
                data.AddParam("@TinyUrlID", tinyUrlID);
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
                log.AddNote("TinyUrlID", tinyUrlID);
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
        public TinyURL(string shortCode)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            string localFunction = "TinyUrl()";
            try
            {
                data.StoredProcedure = "TinyURL_Process";
                data.AddParam("@Type", "tiny-url-information-by-code");
                data.AddParam("@ShortCode", shortCode);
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
                log.AddNote("shortCode", shortCode);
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

        public static TinyURL TinyURLByUserSurveyID(long userSurveyID)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            string localFunction = "TinyUrl()";

            TinyURL tinyUrl = new TinyURL();
            try
            {
                data.StoredProcedure = "TinyURL_Process";
                data.AddParam("@Type", "tiny-url-information-by-usersurveyid");
                data.AddParam("@UserSurveyID", userSurveyID);
                dt = data.GetData(true, localFunction);
                foreach (DataRow row in dt.Rows)
                {
                    tinyUrl.LoadRecord(row, localFunction);
                    break;
                }
            }
            catch (Exception ex)
            {

                Log log = new Log(localFunction, Functions.WebsiteRootLocation());
                log.AddNote("UserSurveyID", userSurveyID);
                log.AddNote("Error", ex.Message);
                log.sendEmail = true;
                log.ErrorLog();

            }
            finally
            {
                dt.Dispose();
                data.Dispose();
            }

            return tinyUrl;
        }
        private void LoadRecord(DataRow row, string function)
        {
            try
            {
                this.TinyUrlID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "TinyUrlID", function));
                this.UserSurveyID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "UserSurveyID", function));
                this.ShortCode = DatabaseConnect.DataRowField(row, "ShortCode", function);
                this.Link = DatabaseConnect.DataRowField(row, "Link", function);
                this.DateAdded = DatabaseConnect.DataRowField(row, "DateAdded", function);
                this.FocusBlogPlatform = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "FocusBlogPlatform", function));

                
            }
            catch (Exception ex)
            {
                Log log = new Log("TinyURL.LoadRecord", Functions.WebsiteRootLocation());
                log.AddNote("Error", ex.Message);
                log.sendEmail = true;
                log.ErrorLog();
                
            }
        }
        //****************************************************************************************************************

        //****************************************************************************************************************
        public void Update(string fieldName, object fieldValue, bool trackChanges = false)
        {
            CMM.Data.UpdateField(TinyURL.MasterTableID, fieldName, this.TinyUrlID, fieldValue);
        }
        public static void Update(int tinyUrlID, string fieldName, object fieldValue, bool trackChanges = false)
        {
            TinyURL tinyUrl = new TinyURL(tinyUrlID);
            tinyUrl.Update(fieldName, fieldValue, trackChanges);
        }
        public void Add()
        {
            DatabaseConnect data = new DatabaseConnect();

            try
            {
                data.StoredProcedure = "TinyURL_Process";
                data.AddParam("@Type", "tiny-url-add");
                data.AddParam("@ShortCode", this.ShortCode);
                data.AddParam("@Link", this.Link);
                data.AddParam("@UserSurveyID", this.UserSurveyID);
                data.AddParam("@FocusBlogPlatform", Functions.CBoolToNumber(this.FocusBlogPlatform));
                this.TinyUrlID = data.NewID(true);
            }
            catch (Exception ex)
            {

                Log log = new Log("TinyURL.Add()", Functions.WebsiteRootLocation());
                log.AddNote("Error", ex.Message);
                log.sendEmail = true;
                log.ErrorLog();
                
            }
            finally
            {
                data.Dispose();
            }            

        }
        //****************************************************************************************************************

        //****************************************************************************************************************
        public static void CleanUp(int numMonths = 24)
        {
            DatabaseConnect data = new DatabaseConnect();

            try
            {
                data.StoredProcedure = "TinyURL_Process";
                data.AddParam("@Type", "tiny-url-clean-up");
                data.AddParam("@NumMonths", numMonths);
                data.Execute();
            }
            catch (Exception ex)
            {

                Log log = new Log("TinyURL.CleanUp()", Functions.WebsiteRootLocation());
                log.AddNote("Error", ex.Message);
                log.sendEmail = true;
                log.ErrorLog();

            }
            finally
            {
                data.Dispose();
            }
        }

        //****************************************************************************************************************
        public string BuildLink()
        {
            string finalLink = "";

            if (this.FocusBlogPlatform)
            {
                finalLink = this.BuildLink_FocusGroupPlatform();
            }
            else
            {
                finalLink = this.BuildLink_Survey();
            }

            return finalLink;
        }
        public string BuildLink_Survey()
        {
            string finalLink = "";

            if (string.IsNullOrEmpty(this.ShortCode))
            {
                finalLink = "Link Not Created";
            }
            else
            {
                finalLink = "https://survey.research.fm/" + "?p=" + this.ShortCode;
            }
            return finalLink;
        }
        public string BuildLink_FocusGroupPlatform()
        {
            int userSurveyID = this.UserSurveyID;

            string finalLink = FocusGroupPlatform.RedirectLoginPage_TinyUrl(this.ShortCode);
            
            return finalLink;
        }
        //****************************************************************************************************************

        public static TinyURL CreateTinyURL(int userSurveyID, bool focusGroupPlatform)
        {
            TinyURL addTinyUrl = new TinyURL();

            //let's see if we have one already
            addTinyUrl = TinyURLByUserSurveyID(userSurveyID);
            if (addTinyUrl.TinyUrlID > 0)
            {
                return addTinyUrl;
            }

            int numTries = 0;
            bool linkCreated = false;
            while ((numTries <= 100) && (!linkCreated))
            {
                numTries++;
                string shortCode = Functions.RandomCode(7, numTries);
                addTinyUrl = new TinyURL();
                addTinyUrl.ShortCode = shortCode;
                addTinyUrl.UserSurveyID = userSurveyID;
                addTinyUrl.FocusBlogPlatform = focusGroupPlatform;
                addTinyUrl.Add();       
                if (addTinyUrl.TinyUrlID > 0)
                {
                    linkCreated = true;
                }
            }

            return addTinyUrl;
        }
        public static TinyURL CreateTinyURL(string link)
        {
            TinyURL addTinyUrl = new TinyURL();

            int numTries = 0;
            bool linkCreated = false;
            while ((numTries <= 100) && (!linkCreated))
            {
                numTries++;
                string shortCode = Functions.RandomCode(7, numTries);
                addTinyUrl = new TinyURL();
                addTinyUrl.ShortCode = shortCode;
                addTinyUrl.UserSurveyID = 0;
                addTinyUrl.FocusBlogPlatform = false;
                addTinyUrl.Link = link;
                addTinyUrl.Add();
                if (addTinyUrl.TinyUrlID > 0)
                {
                    linkCreated = true;
                }
            }

            return addTinyUrl;
        }
        public static string BuildLinks2023(string links = "")
        {
            //this is called from the intranet
            string returnLinks = "";
            bool includeOriginalLinks = CMM.Functions.FormDataBool("OriginalLink");

            //if we don't get the links from input, pull from webform
            if (string.IsNullOrEmpty(links))
            {
                links = CMM.Functions.FormData("Links");
            }

            //split the links into linkes
            string[] linkArray = Functions.Split(links, "line");

            //now loop through each one and create a link
            for (int counter = 0; counter < linkArray.Length; counter++)
            {
                string currentLink = Functions.cmm_cstr(linkArray[counter]);
                if (!string.IsNullOrEmpty(currentLink))
                {
                    int numTries = 0;
                    TinyURL addTinyUrl = new TinyURL();
                    bool linkCreated = false;
                    while ((numTries <= 20) && (!linkCreated))
                    {
                        numTries++;
                        string shortCode = Functions.RandomCode(7, numTries);
                        addTinyUrl = new TinyURL();
                        addTinyUrl.Link = currentLink;
                        addTinyUrl.ShortCode = shortCode;
                        addTinyUrl.Add();
                        if (addTinyUrl.TinyUrlID > 0)
                        {
                            string tempLink = addTinyUrl.BuildLink();

                            if (includeOriginalLinks)
                            {
                                returnLinks += currentLink + "; " + tempLink + "\n";
                            }
                            else
                            {                              
                                returnLinks +=  tempLink + "\n";
                            }
                            linkCreated = true;
                        }
                    }
                }
            }


            //return the results
            return returnLinks;
        }
        public static string RedirectLink(string shortCode)
        {
            //1.1.25
            TinyURL tinyURL = new TinyURL(shortCode);
            string errorMessage = "";

            //if we dont' have it redirect
            if (tinyURL.TinyUrlID == 0)
            {
                errorMessage = "E1: Sorry there was an issue with your link";
                return errorMessage;
            }

            //if the short codes don't match (case sensitive)
            if (tinyURL.ShortCode != shortCode)
            {
                errorMessage = "#2: Sorry there was an issue with your link";
                return errorMessage;
            }

            if (tinyURL.TinyUrlID > 0)
            {
                //if there is a built in link, then go there
                if (!string.IsNullOrEmpty(tinyURL.Link))
                {
                    return tinyURL.Link;
                }

                //for focus blogs, we will redirect through hear
                if (tinyURL.FocusBlogPlatform)
                {
                    string redirectLink = FocusGroupPlatform.RedirectLoginPage_2024(FocusGroupPlatform.USER_TYPE_BLOGGER, tinyURL.UserSurveyID);
                    Functions.Redirect(redirectLink, false);
                    return "";
                }              
            }

            return "Sorry...this is not a valid link";

        }
        //****************************************************************************************************************
    }
}
