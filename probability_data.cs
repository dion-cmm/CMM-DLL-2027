using System;
using Amazon.S3;
using Amazon.S3.Transfer;

using Amazon.S3.Model;
namespace CMM
{
    public class ProbabilityData
    {
        public class Import
        {
            /*************************************************************************/
            /* New Import process*/
            /* 8.19.21 - DJR */
            /*************************************************************************/
            public static void ImportProbabilityData(string mondaysDate = "")
            {

                //if we don't have a date sent in, then let's get monday's date
                if (string.IsNullOrEmpty(mondaysDate))
                {
                    mondaysDate = Functions.cmm_mondaysDate(Functions.Today());
                }

               
                //first we need to get the file from MusicLab
                bool downloadSuccess = DownloadFile(mondaysDate);
                bool storedProcedureSuccess = false;

                if (downloadSuccess)
                {
                    storedProcedureSuccess = RunStoredProcedure();
                }

            }

            public static bool DownloadFile(string mondaysDate = "")
            {
                //the location on the local network to save the file as
                string downloadFilePath = CMM.Globals.SQLServerTempUploadLocation() + "probability_data.csv";
                bool downloadSuccess = true;
                string localFunction = "ProbabilityData.Import.DownloadFile";

                //the filename on the AWS server
                string fileName = "";

                //per Anto - the file name change every week. The dates are Sunday to Saturday current week.
                //ex. ei/SCORE_DATE_2021-08-08_2021-08-14.csv,
                string sundayDate = Functions.cmm_date(Functions.DateAdd(mondaysDate, "d", -1), false, true); //               
                string saturdayDate = Functions.cmm_date(Functions.DateAdd(mondaysDate, "d", 5), false, true);

                //build the file name
                string sundayDateFormatted = Functions.GetYear(sundayDate) + "-" + Functions.cmm_leadingZeros(Functions.GetMonthNumber(sundayDate), 2) + "-" + Functions.cmm_leadingZeros(Functions.GetDayOfMonth(sundayDate), 2);
                string saturdayDateFormatted = Functions.GetYear(saturdayDate) + "-" + Functions.cmm_leadingZeros(Functions.GetMonthNumber(saturdayDate), 2) + "-" + Functions.cmm_leadingZeros(Functions.GetDayOfMonth(saturdayDate), 2);

                fileName = "SCORE_DATE_" + sundayDateFormatted + "_" + saturdayDateFormatted + ".csv";

                //added the musiclab folder
                fileName = "ei/" + fileName;

                //let's remove the local file if it exists
                Functions.FileRemove(downloadFilePath);

                try
                {
                     string awsSecretAccessKey = MusicLab.GetAWSSecretAccessKey();
                    string awsKeyID = MusicLab.GetAWSKeyID();

                    //make an amzazon connection
                    AmazonS3Client client = new AmazonS3Client(awsKeyID, awsSecretAccessKey, Amazon.RegionEndpoint.USEast1);
                    TransferUtility fileTransferUtility = new TransferUtility(client);

                    //download the file
                    fileTransferUtility.Download(downloadFilePath, "musiclab-sources", fileName);
                    downloadSuccess = true;
                }
                catch (AmazonS3Exception s3Exception)
                {

                    Log log = new Log(localFunction, Functions.WebsiteRootLocation());
                    log.AddNote("Error", s3Exception.Message);
                    log.sendEmail = true;
                    log.ErrorLog();
                    
                    downloadSuccess = false;
                }

                return downloadSuccess;
            }
            public static bool RunStoredProcedure()
            {
                DatabaseConnect data = new DatabaseConnect();
                string localFunction = "ProbablityiDAta.Import.RunStoredProcedure";
                bool storedProcedureSuccess = true;

                try
                {
                    data.StoredProcedure = "ProbabilityData_ImportFile";
                    data.Execute();
                    storedProcedureSuccess = true;
                }
                catch (Exception ex)
                {

                    Log log = new Log(localFunction, Functions.WebsiteRootLocation());
                    log.AddNote("Error", ex.Message);
                    log.sendEmail = true;
                    log.ErrorLog();
                    
                    storedProcedureSuccess = false;
                }
                finally
                {
                    data.Dispose();
                }

                return storedProcedureSuccess;
            }

            public static void FileListOnServer()
            {

                //since 11/02/2020
                string downloadPath = Globals.TemporaryProcessingPath();

                string awsSecretAccessKey = MusicLab.GetAWSSecretAccessKey();
                string awsKeyID = MusicLab.GetAWSKeyID();

                try
                {
                    AmazonS3Client client = new AmazonS3Client(awsKeyID, awsSecretAccessKey, Amazon.RegionEndpoint.USEast1);

                    ListObjectsRequest request = new ListObjectsRequest
                    {
                        BucketName = "musiclab-sources",
                        Prefix = "ei/"
                    };

                    ListObjectsResponse response = client.ListObjects(request);
                   

                }
                catch (Exception ex)
                {
                    Console.WriteLine(ex.Message);
                }


            }
        }
    }
}
