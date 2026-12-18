
using System;
using MediaMonitors.Transcripts;

namespace CMM
{
    public class Dion
    {

        public static string CoreTest()
        {
            var webservice = new com.criticalmassmedia.core.CMM_WS();
            string artistName = webservice.HelloWorld(21449528);



           // CMM.Functions.file
            return artistName;


        }
        public class JSON
        {
            public bool success = true;
            public string message = "test";

            public JSON() { }

        }

        public Dion() { }


        public static string TranscriptTest()
        {
            string stationName = "wubl-fm";
            string startDate = "2026-01-01";
            string endDate = "2026-03-31";
            string startTime = "06:00";
            string endTime = "10:00";



            var result = MediaMonitors.Transcripts.TranscriptExtractor.Fetch(new ExtractRequest
            {
                Station = stationName,
                From = startDate,
                To = endDate,
                TimeOfDayStart = startTime,
                TimeOfDayEnd = endTime
                //,
//                Format = ExtractFormat.Csv,
  //              OutputPath = filePath
            });

            string jsonLine = result.Ndjson;

            string[] jsonArray = Functions.Split(jsonLine, "line");

            for (int counter = 0; counter < jsonArray.Length; counter++)
            {
                string singleJson = jsonArray[counter];

                CMM.Transcripts.JsonData validData = new CMM.Transcripts.JsonData();
                validData = Newtonsoft.Json.JsonConvert.DeserializeObject<CMM.Transcripts.JsonData>(singleJson);


                Functions.cmm_write(singleJson, false, true);

            }

            Console.WriteLine("dionx");
            return "";
        }



        public static void WebTest()
        {
            //This function is used to test processes when uploading new DLLs to the servers
            
            int totalTests = 7;
            int currentTest = 0;


            //send out an excel file
            #region
            currentTest++;
            Functions.cmm_write("Test #" + currentTest + " of #" + totalTests + " | Excel Test");
            try
            {
                CMM.CMMExcel.TestSendExcel();

            }    
            finally
            {
                Functions.cmm_write("----SUCCESS");
            }
            #endregion

            //test send word
            #region
            Functions.cmm_write("");
            currentTest++;
            Functions.cmm_write("Test #" + currentTest + " of #" + totalTests + " | Word Test");
            try
            {
                CMM.CMMWord.TestSendWord();
                Functions.cmm_write("----SUCCESS");

            }
            finally
            {

            }
            #endregion

            //first send an email to external
            #region
            Functions.cmm_write("");
            currentTest++;
            Functions.cmm_write("Test #" + currentTest + " of #" + totalTests + " | Email Send - External");
            try
            {
                CMM.Email emailExternal = new CMM.Email(CMM.Email.RESEARCHFM, 193);
                emailExternal.To = "xabula@icloud.com";
                emailExternal.Message = Functions.cmm_replace(emailExternal.Message, "[SERVER]", CMM.Functions.WebServer());
                emailExternal.Send(); Functions.cmm_write("----SUCCESS");

            }
            catch (Exception ex)
            {
                Functions.cmm_write("----FAILED | " + ex.Message);
            }
            #endregion

            //next send email internally
            #region
            Functions.cmm_write("");
            currentTest++;
            Functions.cmm_write("Test #" + currentTest + " of #" + totalTests + " | Email Send - Internally");
            try
            {
                CMM.Email emailInternal = new CMM.Email(CMM.Email.INTRANET, 193);
                emailInternal.To = CMM.Globals.MASTER_EMAIL;
                emailInternal.Message = Functions.cmm_replace(emailInternal.Message, "[SERVER]", CMM.Functions.WebServer());
                emailInternal.Send();
                Functions.cmm_write("----SUCCESS");
            }
            catch (Exception ex)
            {
                Functions.cmm_write("----FAILED | " + ex.Message);
            }
            #endregion

            //let's test the NewtonSoft JSON
            #region
            Functions.cmm_write("");
            currentTest++;
            Functions.cmm_write("Test #" + currentTest + " of #" + totalTests + " | NewtonSoft JSON Test");
            CMM.JSONMessage jsonObject = new CMM.JSONMessage();
            jsonObject.success = true;
            jsonObject.message = "JSON Test";

            try
            {
                string newtonSoftWrite = Newtonsoft.Json.JsonConvert.SerializeObject(jsonObject);
                JSON deserializeJsonObject = Newtonsoft.Json.JsonConvert.DeserializeObject<JSON>(newtonSoftWrite);
                Functions.cmm_write("----SUCCESS");
            }
            catch (Exception ex)
            {
                Functions.cmm_write("----FAILED | " + ex.Message);
            }
            #endregion

            //let's test the Text.Json
            #region
            Functions.cmm_write("");
            currentTest++;
            Functions.cmm_write("Test #" + currentTest + " of #" + totalTests + " | System.Text.Json - JSON TEST");
            try
            {
                string systemWrite = System.Text.Json.JsonSerializer.Serialize(jsonObject);
                JSON deserializeJson2 = System.Text.Json.JsonSerializer.Deserialize<JSON>(systemWrite);
                Functions.cmm_write("----SUCCESS");
            }
            catch (Exception ex)
            {
                Functions.cmm_write("----FAILED | " + ex.Message);
            }
            #endregion


            //let's test Ascribe Upload
            #region
            Functions.cmm_write("");
            currentTest++;
            Functions.cmm_write("Test #" + currentTest + " of #" + totalTests + " | Ascribe Upload Test");
            Functions.cmm_write("Microsoft.Bcl.AsyncInterfaces");
            try
            {
                CMM.CMMAscribe.UploadFile(309625);
                Functions.cmm_write("----SUCCESS");
            }
            catch (Exception ex)
            {
                Functions.cmm_write("----FAILED | " + ex.Message);
            }
            #endregion

            //done
            Functions.cmm_write("");
            Functions.cmm_write("TESTING COMPLETE");

        }


        public static void UploadTest()
        {
            string testFile = Globals.TemporaryProcessingPath() + "/upload_test.xlsx";



        }
    }
}