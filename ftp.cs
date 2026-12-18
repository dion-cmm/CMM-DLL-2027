using FluentFTP;
using FluentFTP.Client;
using Renci.SshNet;
using System;
using System.IO;
using System.Net;
using static System.Net.WebRequestMethods;

namespace CMM
{
    public class FTP
    {

        public static JSONMessage Upload(string ftpServer, string ftpFileName, string localFileName, string login, string password)
        {
            string fullFTPPath = ftpServer + "//" + ftpFileName;
            JSONMessage message = new JSONMessage();

            try
            {
                using (WebClient client = new WebClient())
                {
                   
                    client.Credentials = new NetworkCredential(login, password);
                    
                    client.UploadFile(fullFTPPath, localFileName);
                }

                message.success = true;
            }
            catch (Exception ex)
            {
                message.success = false;
                message.message = "FTP Error: " + ex.Message;
            }

            return message;

        }

        public static JSONMessage UploadSFT(string ftpServer, int ftpPort, string ftpFileName, string localFileName, string login, string password)
        {
            string fullFTPPath = ftpServer + "//" + ftpFileName;
            JSONMessage message = new JSONMessage();

            try
            {
                using (SftpClient client = new SftpClient(ftpServer, ftpPort, login, password))
                {
                    client.Connect();
                    using (FileStream fs = new FileStream(localFileName, FileMode.Open))
                    {
                        client.BufferSize = 4 * 1024;
                        client.UploadFile(fs, Path.GetFileName(localFileName));
                    }
                }

                message.success = true;
            }
            catch (Exception ex)
            {
                message.success = false;
                message.message = "FTP Error: " + ex.Message;
            }

            return message;

        }


        public static JSONMessage Downnload(string ftpServer, string ftpFileName, string localFileName, string login, string password)
        {
            string fullFTPPath = ftpServer + "//" + ftpFileName;
            JSONMessage message = new JSONMessage();

            try
            {
                using (WebClient client = new WebClient())
                {
                    client.Credentials = new NetworkCredential(login, password);
                    client.DownloadFile(fullFTPPath, localFileName);
                }

                message.success = true;
            }
            catch (Exception ex)
            {
                message.success = false;
                message.message = "FTP Error: " + ex.Message;
            }

            return message;

        }


        public static JSONMessage DownnloadNewVersion(string ftpServer, string ftpFileName, string localFileName, string login, string password)
        {
            string fullFTPPath = ftpServer + "//" + ftpFileName;
            JSONMessage message = new JSONMessage();

            try
            {
                var con = new FtpClient(ftpServer, login, password);
                con.Connect();

                var status = con.DownloadFile(localFileName, ftpFileName,FtpLocalExists.Overwrite, FtpVerify.Retry);


                message.success = true;
            }
            catch (Exception ex)
            {
                message.success = false;
                message.message = "FTP Error: " + ex.Message;
            }

            return message;

        }

        public static JSONMessage DownnloadSFTP(string ftpServer, int ftpPort, string ftpFileName, string localFileName, string login, string password)
        {
            string fullFTPPath = ftpServer + "//" + ftpFileName;
            JSONMessage message = new JSONMessage();

            try
            {
                using (SftpClient client = new SftpClient(ftpServer, ftpPort, login, password))
                {
                    using (Stream fileStream = System.IO.File.Create(localFileName))
                    {
                        client.DownloadFile(fullFTPPath, fileStream);
                    }
                }

                message.success = true;
            }
            catch (Exception ex)
            {
                message.success = false;
                message.message = "FTP Error: " + ex.Message;
            }

            return message;

        }

    }
}
