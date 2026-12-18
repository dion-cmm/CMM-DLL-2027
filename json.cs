using System;
using System.Runtime.Serialization.Json;
using System.IO;
using System.Text;
using System.Runtime.Serialization;

namespace CMM
{

    [DataContract]
    public class JSONMessage
    {
        //****************************************************************************************************************
        //                                                   VARIABLES
        //****************************************************************************************************************
        #region

        [DataMember]
        public bool success = true;   
        [DataMember]
         public string message = "";

        public JSONMessage()
        {

        }
        #endregion
    }

	public class JSON
	{
        //****************************************************************************************************************
        //                                                    STATIC METHODS
        //****************************************************************************************************************
        #region

        public static string jsonWrite(bool success, string msg, string otherData = "")
		{
			string jSON = "";
			
			switch (success)
			{
				case true:
					if (otherData != "")
					{
						jSON = "{\"success\": \"true\", \"message\": \"" + msg + "\", " + otherData + "}";						
					}
					else
					{
						jSON = "{\"success\": \"true\", \"message\": \"" + msg + "\"}";						
					}
					break;
				default:
					if (otherData != "")
					{
						jSON = "{\"success\": \"false\", \"message\": \"" + msg + "\", " + otherData + "}";						
					}
					else
					{
						jSON = "{\"success\": \"false\", \"message\": \"" + msg + "\"}";
					}
				
					break;
			}
			return jSON;
		}
				
        public static string jsonWriteClass(object classObject, bool formatHTML = false)
        {
            string result = "";

            DataContractJsonSerializer serializer = new DataContractJsonSerializer(classObject.GetType());
            using (MemoryStream stream = new MemoryStream())
            {
                serializer.WriteObject(stream, classObject);
                result =  Encoding.Default.GetString(stream.ToArray());
            }

            if (formatHTML)
            {
                result = Functions.cmm_replace(result, "<", "&lt;");
                         result = Functions.cmm_replace(result, ">", "&gt;");


            }

            return result;

        }
           

        public static JSONMessage Deserialize(string jsonMessage)
        {
            JSONMessage validData = new JSONMessage() ;

            jsonMessage = jsonMessage.Replace(@"\", @"\\");
            try
            {
                if (string.IsNullOrEmpty(jsonMessage))
                {
                    validData.success = false;
                    validData.message = "Sorry No Data Available";
                }
                else
                {
                    validData = Newtonsoft.Json.JsonConvert.DeserializeObject<JSONMessage>(jsonMessage);

                }
            }
            catch (Exception ex)
            {
               
                validData.success = false;
                validData.message = "Error: " + ex.Message;
               
            }

            return validData;
        }
        #endregion
    } //class Json
}	//namespcae CMM