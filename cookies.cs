using System;
using System.Web;

namespace CMM
{
	public class Cookies
	{
        //****************************************************************************************************************
        //                                                    STATIC METHODS
        //****************************************************************************************************************
        #region

        public static void SetCookie(string cookieName, object cookieValue)
		{
			//******************************************************************************
			//This function will bring in a cooke name and value and will
			//set the cookie to the value
			//******************************************************************************

            //first remove the cookie
         //   RemoveCookie(cookieName);

			//create a reference to a cookie
			HttpCookie newCookie = new HttpCookie(cookieName);
			
			//get the current time
			DateTime now = DateTime.Now;

			// Set the cookie value.
			newCookie.Value = cookieValue.ToString();

			try
			{
				//if the cookie is blank then we want to expire the cookie
				//yesterday, otherwise, keep it for 60 days
				if (string.IsNullOrEmpty(cookieValue.ToString())) 
				{
					newCookie.Expires = now.AddDays(-1);
				} 
				else 
				{
					newCookie.Expires =  now.AddDays(60);
				}
				//now write the cookie to the user
                HttpContext.Current.Response.Cookies.Add(newCookie);
                HttpContext.Current.Response.Cookies.Set(newCookie);
                HttpContext.Current.Request.Cookies.Add(newCookie);
                HttpContext.Current.Request.Cookies.Set(newCookie);
            }
			catch (Exception) 
			{
				
				
			}

           
		}


        public static void RemoveCookie(string cookieName)
        {
            //create a reference to a cookie
            HttpCookie newCookie = new HttpCookie(cookieName);
            //get the current time
            DateTime now = DateTime.Now;
            newCookie.Expires = now.AddDays(-1);
            HttpContext.Current.Response.Cookies.Add(newCookie);
            HttpContext.Current.Response.Cookies.Remove(cookieName);
        }

		public static string GetCookie(string cookieName)
		{
			//******************************************************************************
			//this will bring in a cookie name and return the value
			//******************************************************************************
			string cookieValue = "";
			
			try
			{
                HttpCookie newCookie = HttpContext.Current.Request.Cookies[cookieName]; 

				if (cookieValue != null)
                {
					cookieValue = newCookie.Value;
				}
				else
                {
					cookieValue = "";
                }
			}
			catch (Exception ex) 
			{
				
				Log log = new Log("Cookies.GetCookie", Functions.WebsiteRootLocation());
				log.AddNote("Cookie Name", cookieName);
				log.AddNote("Error", ex.Message);
                log.sendEmail = false;
				log.ErrorLog();
				
			}
			return cookieValue;
        }

        #endregion
    }//Cookies
	
	
}	//namespcae CMM