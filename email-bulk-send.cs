using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;
using System.Data;

namespace CMM
{
    public class EmailBulkSend
    {
        public string Option1 = "";
        public string Option2 = "";
        public string Option3 = "";
        public string Option4 = "";
        public string Option5 = "";
        public string SendTime = "";

        public bool ValidRecord = false;

        public EmailBulkSend() { }

        public static string GetFolderName(string dateStamp)
        {
            string folderName = "";

            // DEFINE THE PATH WHERE WE WANT TO SAVE THE FILES.
            folderName = Globals.SurveyDataDownloadPath();
            folderName += "single-email-upload//";
            Functions.DirectoryCreate(folderName);

            folderName += dateStamp + "//";

            Functions.RemoveDirectory(folderName);
            Functions.DirectoryCreate(folderName);

            return folderName;
        }
        public static string SendOutSingleEmail()
        {
            int emailType = CMM.Functions.FormDataNumber("EmailType");
            int inputType = CMM.Functions.FormDataNumber("InputType");
            int numEmailsPerGroup = CMM.Functions.FormDataNumber("NumEmailsPerGroup");
            bool boolEmailLog = CMM.Functions.FormDataBool("GetEmailLog");
            string dateStamp = CMM.Functions.FormData("DateStamp");
            string emailFrom = CMM.Functions.FormData("EmailFrom");
            string emailFromName = CMM.Functions.FormData("EmailFromName");
            string emailTo = CMM.Functions.FormData("EmailTo");
            string emailBCC = CMM.Functions.FormData("EmailBCC");
            string emailReplyTo = CMM.Functions.FormData("EmailReplyTo");
            string emailSubject = CMM.Functions.FormData("EmailSubject");
            string emailBody = CMM.Functions.FormData("EmailBody");
            int emailTemplateVerbiageID = CMM.Functions.FormDataNumber("EmailTemplateVerbiageID");
            string recordValues = CMM.Functions.FormData("RecordValues");
            CMM.EmailTemplateVerbiage emailTemplateVerbiage = new EmailTemplateVerbiage(emailTemplateVerbiageID);
            CMM.Email emailTest = null;
            //get the number of lines
            string[] recordValueArray = Functions.Split(recordValues, "line");

            CMM.EmailBulkSend[] emailList = new EmailBulkSend[0];

            emailSubject = Functions.cmm_replace(emailSubject, "%3D%5B", "=[");
            emailBody = Functions.cmm_replace(emailBody, "%5B", "[");

            emailSubject = Functions.cmm_replace(emailSubject, "%3D%5D", "=]");
            emailBody = Functions.cmm_replace(emailBody, "%5D", "]");

            //8.29.26 - Unsubscribe List
            CMM.SurveyBengalUnSubscribe[] unsubscribeList = CMM.SurveyBengalUnSubscribe.List();
            CMM.SurveyBengalUnSubscribe findUnsubscribe = new SurveyBengalUnSubscribe();

            if (inputType==2) //upload
            {
                emailList = GetUploadList(dateStamp);
            }
            else
            {
                //if we only want to do one with no options
                if (string.IsNullOrEmpty(recordValues))
                {
                    findUnsubscribe = CMM.SurveyBengalUnSubscribe.Find(unsubscribeList, emailTo);

                    if (findUnsubscribe.SurveyBengalUnsubscribeID == 0)
                    {
                        emailList = new EmailBulkSend[1];
                        emailList[0] = new EmailBulkSend();
                        //now send the email
                        emailTest = new Email(emailType, emailTemplateVerbiageID);
                        emailTest.EmailTemplateID = emailTemplateVerbiage.EmailTemplateID;
                        emailTest.From = emailFrom;
                        emailTest.FromName = emailFromName;
                        emailTest.ReplyTo = emailReplyTo;
                        emailTest.BCC = emailBCC;
                        emailTest.To = emailTo;
                        emailTest.Subject = emailSubject;
                        emailTest.Message = emailBody;
                        emailTest.Send();
                    }
                }
                else
                {
                    emailList = new EmailBulkSend[recordValueArray.Length];

                    for (int recordCounter = 0; recordCounter < recordValueArray.Length; recordCounter++)
                    {
                        emailList[recordCounter] = new EmailBulkSend();

                        string recordValue = Functions.cmm_cstr(recordValueArray[recordCounter]);

                        //if we have somethign
                        if (!string.IsNullOrEmpty(recordValue))
                        {
                            string[] optionValueArray = Functions.Split(recordValue, ";");


                            for (int optionCounter = 0; optionCounter < optionValueArray.Length; optionCounter++)
                            {
                                string optionValue = CMM.Functions.cmm_cstr(optionValueArray[optionCounter]);

                                switch (optionCounter)
                                {
                                    case 0:
                                        emailList[recordCounter].Option1 = optionValue;
                                        break;
                                    case 1:
                                        emailList[recordCounter].Option2 = optionValue;
                                        break;
                                    case 2:
                                        emailList[recordCounter].Option3 = optionValue;
                                        break;
                                    case 3:
                                        emailList[recordCounter].Option4 = optionValue;
                                        break;
                                    case 4:
                                        emailList[recordCounter].Option5 = optionValue;
                                        break;
                                }
                            }
                        }
                    }
                }
            }

            //now send out emails

            emailTest = new Email(emailType, emailTemplateVerbiageID);
            emailTest.EmailTemplateID = emailTemplateVerbiage.EmailTemplateID;
            emailTest.From = emailFrom;
            emailTest.FromName = emailFromName;
            emailTest.ReplyTo = emailReplyTo;
            emailTest.BCC = emailBCC;
            int groupCounter = 0;
            string sendTime = DateTime.Now.ToString();

            for (int emailCounter = 0; emailCounter < emailList.Length; emailCounter++)
            {

                CMM.EmailBulkSend emailRecord = emailList[emailCounter];

                string recordEmailTo = emailTo;
                string recordSubject = emailSubject;
                string recordMessage = emailBody;

                for (int optionCounter = 1; optionCounter <= 5; optionCounter++)
                {
                    string searchOptionName = "[OPTION]";
                    string optionValue = "";

                    switch (optionCounter)
                    {
                        case 1:
                            searchOptionName = "[OPTION1]";
                            optionValue = emailRecord.Option1;
                            break;
                        case 2:
                            searchOptionName = "[OPTION2]";
                            optionValue = emailRecord.Option2;
                            break;
                        case 3:
                            searchOptionName = "[OPTION3]";
                            optionValue = emailRecord.Option3;
                            break;
                        case 4:
                            searchOptionName = "[OPTION4]";
                            optionValue = emailRecord.Option4;
                            break;
                        case 5:
                            searchOptionName = "[OPTION5]";
                            optionValue = emailRecord.Option5;
                            break;


                    }

                    recordEmailTo = Functions.cmm_replace(recordEmailTo, searchOptionName, optionValue);
                    recordSubject = Functions.cmm_replace(recordSubject, searchOptionName, optionValue);
                    recordMessage = Functions.cmm_replace(recordMessage, searchOptionName, optionValue);
                }


                findUnsubscribe = CMM.SurveyBengalUnSubscribe.Find(unsubscribeList, recordEmailTo);
                if (findUnsubscribe.SurveyBengalUnsubscribeID == 0)
                {
                    emailTest.To = recordEmailTo;
                    emailTest.Subject = recordSubject;
                    emailTest.Message = recordMessage;


                    if (numEmailsPerGroup != 0)
                    {
                        groupCounter++;

                        if (groupCounter > numEmailsPerGroup)
                        {
                            groupCounter = 0;

                            sendTime = Functions.DateAdd(sendTime, "min", 15);

                        }

                    }

                    //schedule the log
                    CMM.EmailScheduleLog.BuildFromEmail(emailTest, sendTime);
                }

            }


            return CMM.JSON.jsonWrite(true, emailList.Length + " Email(s) sent");

        }
        public static string UploadFileSingleEmail()
        {
            
            int iUploadedCnt = 0;
            string fileName = "";
            string fullPath = "";
            string dateStamp = CMM.Functions.FormData("DateStamp");
            string folderName=  GetFolderName(dateStamp);

            System.Web.HttpFileCollection hfc = System.Web.HttpContext.Current.Request.Files;

            // CHECK THE FILE COUNT.
            for (int iCnt = 0; iCnt <= hfc.Count - 1; iCnt++)
            {
                System.Web.HttpPostedFile hpf = hfc[iCnt];

                if (hpf.ContentLength > 0)
                {
                    fileName = Path.GetFileName(hpf.FileName);
                    fullPath = folderName + fileName;

                    /* remove if it exists */
                    Functions.FileRemove(fullPath);

                    // CHECK IF THE SELECTED FILE(S) ALREADY EXISTS IN FOLDER. (AVOID DUPLICATE)
                    if (!File.Exists(fullPath))
                    {
                        // SAVE THE FILES IN THE FOLDER.
                        hpf.SaveAs(fullPath);
                        iUploadedCnt++;
                        break;
                    }
                }
            }

            // RETURN A MESSAGE.
            if (iUploadedCnt > 0)
            {
                return fileName;
            }
            else
            {
                return "Upload Failed";
            }
        }

        public static string SingleFileGetFileInformation(string dateStamp = "")
        {
            try
            {

                if (string.IsNullOrEmpty(dateStamp))
                {
                    dateStamp = CMM.Functions.FormData("DateStamp");
                }
                string folderName = GetFolderName(dateStamp);

                string fullFileName = Functions.GetFileNameFromDirectory(folderName);

                FileInfo fileInfo = new FileInfo(fullFileName);
                return fileInfo.Name;


            }
            catch
            {
                return "Problem Finding File!";
            }
        }


        public static EmailBulkSend[] GetUploadList(string dateStamp = "")
        {
            EmailBulkSend[] emailList = new EmailBulkSend[0];

            try
            {
                if (string.IsNullOrEmpty(dateStamp))
                {
                    dateStamp = CMM.Functions.FormData("DateStamp");
                }
                string folderName = GetFolderName(dateStamp);

                string fullFileName = Functions.GetFileNameFromDirectory(folderName);

                if (!Functions.FileExists(fullFileName))
                {
                    return emailList;
                }


                DataTable dataTable = CMM.CMMExcel.ConvertToDataTable(fullFileName);


                //loop through all the data and load it into the table
                int counter = -1;
                for (int rowCounter = 0; rowCounter < dataTable.Rows.Count; rowCounter++)
                {
                    //get the row
                    DataRow row = dataTable.Rows[rowCounter];

                    bool doneColumns = false;
                    string option1 = "";
                    string option2 = "";
                    string option3 = "";
                    string option4 = "";
                    string option5 = "";

                    for (int columnCounter = 0; columnCounter < dataTable.Columns.Count; columnCounter++)
                    {
                        if (doneColumns)
                        {
                            break;
                        }
                        DataColumn column = dataTable.Columns[columnCounter];


                        string cellData = row[column].ToString();

                        switch (columnCounter)
                        {
                            case 0: //option 1
                                option1 = cellData;
                                break;
                            case 1: //option 2
                                option2 = cellData;
                                break;
                            case 2: //option 3
                                option3 = cellData;
                                break;
                            case 3: //option 4
                                option4 = cellData;
                                break;
                            case 4: //opion 5
                                option5 = cellData;
                                break;                           
                            default:
                                doneColumns = true;
                                break;

                        }
                    }

                    if (string.IsNullOrEmpty(option1))
                    {
                        break; //done reading rows
                    }

                    Array.Resize(ref emailList, emailList.Length + 1);
                    counter++;
                    emailList[counter] = new EmailBulkSend();
                    emailList[counter].Option1 = option1;
                    emailList[counter].Option2 = option2;
                    emailList[counter].Option3 = option3;
                    emailList[counter].Option4 = option4;
                    emailList[counter].Option5 = option5;
                }

                return emailList;

            }
            catch
            {
                return emailList;
            }

        }


    }
}
