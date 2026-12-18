using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Web.WebPages.OAuth;
using System.Net;
using System.IO;
namespace CMM
{
    public class MusicConnect
    {
        const string userName = "apiusermc.iheart@iheartmedia.com";
        const string password = "Ihearmcapi01";

        public static string GetAccessToken()
        {
            string uriString = "https://api.developer.nielsen.com/watch/oauth/token";
                 string postData = "username=" + userName + "&password=" + password;
            //string postDataJson = "{username: " + userName + ", password: " + password + "}";

       
            // -- Refresh the access token
            System.Net.WebRequest request = System.Net.HttpWebRequest.Create(uriString);
            request.Method = "POST";
            request.ContentType = "application/x-www-form-urlencoded";
            request.Headers.Add("Authorization", "API Token");

            byte[] byteArray = Encoding.UTF8.GetBytes(postData);
            request.ContentLength = byteArray.Length;

            // Get the request stream.  
            Stream dataStream = request.GetRequestStream();
            // Write the data to the request stream.  
            dataStream.Write(byteArray, 0, byteArray.Length);
            // Close the Stream object.  
            dataStream.Close();


            // Get the response.  
            WebResponse response = request.GetResponse();
            // Display the status.  
            Console.WriteLine(((HttpWebResponse)response).StatusDescription);

            // Get the stream containing content returned by the server.  
            // The using block ensures the stream is automatically closed.
            using (dataStream = response.GetResponseStream())
            {
                // Open the stream using a StreamReader for easy access.  
                StreamReader reader = new StreamReader(dataStream);
                // Read the content.  
                string responseFromServer = reader.ReadToEnd();
                // Display the content.  
                Console.WriteLine(responseFromServer);
            }

            // Close the response.  
            response.Close();

            

            return "";
        }
    }
}
