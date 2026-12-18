using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Remoting.Messaging;
using System.Text;
using System.Threading.Tasks;

namespace CMM
{
    public class DropFile
    {

        public static string Process()
        {
            string dropFileType = Functions.FormData("DropFileType");

            switch (dropFileType)
            {
                           
                case "DigitalListeningDailyRawData":
                    return CMM.TritonDigitalLog.UploadRawDataFile.Process();
                case "DigitalListeningCumeMonthly":
                    return CMM.TritonDigitalLog.UploadMonthlyCumeRawDataFile.Process();
                case "DigitalListeningYoYPowerpoint":
                    //verified works with json - 7.12.23
                    return CMM.TritonDigitalYOY.UploadFile.Process();              
                case "TritonCompleteTalentMonthly":
                    //changed up 4.20.25
                    return CMM.TritonDigitaTalentMonthlyComplete.ReadFile.Process();
                case "TritonDigitalWeeklySummary":
                    return CMM.TritonWeeklyDigitalReport.UploadFile();
                case "iHeartMediaCoreTalentReport":
                    return CMM.TritonCoreReport.UploadFile.Process();
                
                case "LocalDigitalGoalsReports":
                //dion_delete    return CMM.LocalDigitalGoalsReport.UploadFile.Process();
                case "PresetByStationReport":
                    //dion_delete return CMM.PresetByStationReport.UploadFile.Process();
                    break;
                case "NielsenWeeklyAQH":  //DION_DELETE 4.0.25
                    return CMM.NielsenWeeklyAQH.UploadRawDataFile.Process();
                case "digitalCUMEGoalTracker":  //9.14.26
                    return CMM.LocalDigitalGoalsReport.UploadFile.Process();
                case "TritonDigitalMonthlyCumeStationShow":
                    return CMM.TritonDigitalMonthlyCumeByShowByStation.Upload.UploadFile();
                case "TritonDigitalMonthlyCumeShowOnly":
                    return CMM.TritonDigitalMonthlyCumeByShow.Upload.UploadFile();
            }

            return "Select An Option";
        }
        
    }
}
