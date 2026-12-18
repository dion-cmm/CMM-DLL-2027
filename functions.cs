using System;
using System.Data;
using System.Configuration;
using System.Web;
using System.IO;
using System.Globalization;
using System.Text.RegularExpressions;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Collections.Specialized;
using System.Text;
using System.Drawing;
using Renci.SshNet.Sftp;

namespace CMM
{

    public class Functions
    {

        //these are the newley convered
        #region
        public static string CBoolToText(object value, bool boldYesText = false)
        {
            //old version CBoolToText
            //=================================================================================
            //This will bring in an object and it will first convert it to a boolean
            //and then based on the boolean value, it will return Yes or NO
            //=================================================================================

            //convert it to boolean first
            bool newValue = cmm_cbool(value);

            //based on the value
            switch (newValue)
            {
                case true:
                    if (boldYesText)
                    {
                        return "<strong>Yes</strong>";
                    }
                    else
                    {
                        return "Yes";

                    }

                default:
                    return "No";
            }
        }
        public static string CBoolToNumber(object value)
        {
            //old version - cmm_cbooltoNumber
            //=================================================================================
            //This will bring in an object and it will convert it to a boolean
            //and then based on the boolean value, it will return Yes or NO
            //=================================================================================

            //convert it to boolean
            bool newValue = cmm_cbool(value);

            //based on the value
            switch (newValue)
            {
                case true:
                    return "1";
                default:
                    return "0";
            }
        }
        public static string LowerCase(object text, bool trimText =true)
        {
            //old version - cmm_lower - 2.22.19

            //=================================================================================
            //This will bring in a text object and then lower case it
            //=================================================================================

            string newText = text.ToString();

            if (trimText)
            {
                newText = cmm_cstr(newText);
            }

            try
            {
                newText = newText.ToLower();
            }
            catch
            {

            }

            return newText;
        }
        public static string UpperCase(object text, bool trimText = true)
        {
            //old version - cmm_uppder - 2.22.19

            //=================================================================================
            //This will bring in a text object and then lower case it
            //=================================================================================
            string newText = cmm_cstr(text);

            try
            {
                newText = newText.ToUpper();
                if (trimText)
                {
                    newText = Functions.cmm_cstr(newText);
                }
            }
            catch
            {

            }

            return newText;
        }


        /*-----------------------------------------------------------------------------------------*/
        public static bool IsOddNumber(int numberValue)
        {
            return numberValue % 2 != 0;
        }
        public static bool IsEvenNumber(int numberValue)
        {
            bool isOddNumber = IsOddNumber(numberValue);
            return !isOddNumber;
        }
        /*-----------------------------------------------------------------------------------------*/

        /*-----------------------------------------------------------------------------------------*/
        public static string Checked(object value)
        {
            //this function recieves a value and then based on if it is
            //true or not, it will return the CHECKED value so that it
            //will show up on a form

            switch (Functions.LowerCase(Functions.cmm_cstr(value)))
            {
                //all the different variations of true
                case "true":
                case "1":
                case "yes":
                    return " checked";
                default:
                    return "";
            }
        }
        public static string Checked(object value1, object value2, string checkedType = "checked")
        {
            //this brings in two objects, converts them to strings
            //and then checks to see if the match up anywhere
            if (cmm_findValue(Functions.cmm_cstr(value1), Functions.cmm_cstr(value2)))
            {
                return " " + checkedType;
            }
            else
            {
                return "";
            }
        }
        public static string Checked(string formOption, string optionValues, int marketID)
        {
            //this brings in two objects, converts them to strings
            //and then checks to see if the match up anywhere            
            if (marketID == 0)
            {
                if (cmm_findValue(formOption, optionValues))
                {
                    return " checked";
                }
                else
                {
                    return "";
                }
            }
            else
            {
                string[] optionValueArray = Functions.Split(CMM.Functions.cmm_cstr(optionValues));
                for (int counter = 0; counter < optionValueArray.Length; counter++)
                {
                    string optionValue = optionValueArray[counter];
                    string[] optionValueMarketSplit = Functions.Split(optionValue, ";");

                    switch (optionValueMarketSplit.Length)
                    {
                        case 0: //none
                            break;
                        case 1: //no market
                            string checkOptionValue = optionValueMarketSplit[0];
                            if (cmm_findValue(formOption, checkOptionValue))
                            {
                                return " checked";
                            }
                            break;
                        case 2: //has market
                            string checkOptionValueMarket = optionValueMarketSplit[0];
                            int checkMarketID = CMM.Functions.cmm_cint(optionValueMarketSplit[1]);
                            if (checkMarketID == marketID)
                            {
                                if (cmm_findValue(formOption, checkOptionValueMarket))
                                {
                                    return " checked";
                                }
                            }
                            break;


                    }
                }

            }

            return "";
        }
        /*-----------------------------------------------------------------------------------------*/

        /*-----------------------------------------------------------------------------------------*/
        #region
        public static string FormData(string fieldName, bool trimData = true)
        {
            //=================================================================================
            //This will bring in a field name and try and look to see if we can't find
            //the data.  Either posted through a query string or a POST/GET
            //=================================================================================

            string fieldValue = "";

            try
            {
                fieldValue = System.Web.HttpContext.Current.Request.Form[fieldName];

                if (String.IsNullOrEmpty(fieldValue))
                {
                    fieldValue = System.Web.HttpContext.Current.Request.QueryString[fieldName];
                }
                if (string.IsNullOrEmpty(fieldValue))
                {
                    //this is a COMPLETE HACK to try and fix it
                    string queryString = System.Web.HttpContext.Current.Request.QueryString.ToString();

                    NameValueCollection query = HttpUtility.ParseQueryString(queryString);
                    fieldValue = query["amp;" + fieldName];
                }

            }
            catch
            {
                //do nothing	
            }

            //just clean up and make sure it's good to go

            if (trimData)
            {
                fieldValue = cmm_cstr(fieldValue);

            }
            return fieldValue;
        }
        public static int FormDataNumber(string fieldName)
        {
            string formValue = FormData(fieldName);
            return Functions.cmm_cint(formValue);
        }
        public static bool FormDataBool(string fieldName)
        {
            string formValue = FormData(fieldName);
            return Functions.cmm_cbool(formValue);
        }
        public static string FormDataDate(string fieldName)
        {
            string formValue = FormData(fieldName);
            return Functions.cmm_date(formValue);
        }
        #endregion
        /*-----------------------------------------------------------------------------------------*/

        /*-----------------------------------------------------------------------------------------*/
        public static string[] Split(string data, int numCharacters)
        {
            int numSections = data.Length / numCharacters;

            string[] returnData = new string[numSections];

            for (int counter = 0; counter < numSections; counter++)
            {
                returnData[counter] = cmm_left(data, numCharacters);
                data = cmm_right(data, data.Length - numCharacters);
            }

            return returnData;
        }
        public static string[] Split(string data, string delimiter = ",")
        {
            //++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++	
            //This will bring in a string and it will split it into a 
            //a string array
            //++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++	

            if (delimiter == "line")
            {
                string[] newData = data.Split(new string[] { "\n", "\r\n" }, StringSplitOptions.RemoveEmptyEntries);
                return newData;
            }
            else
            {
                if (delimiter.Length != 1)
                {
                    string[] newData = data.Split(new string[] { delimiter }, StringSplitOptions.RemoveEmptyEntries);
                    return newData;
                }
                else
                {
                    string[] newData = data.Split(System.Convert.ToChar(delimiter));
                    return newData;
                }
            }

        }
        /*-----------------------------------------------------------------------------------------*/

        /*-----------------------------------------------------------------------------------------*/
        public static string cmm_replace(string text, string findString, object replaceString, bool repeatTillDone = false)
        {

            if (findString == "linefeed")
            {
                text = cmm_replace(text, "\r\n", replaceString, repeatTillDone);
                text = cmm_replace(text, "\r", replaceString, repeatTillDone);
                text = cmm_replace(text, "\n", replaceString, repeatTillDone);
                text = cmm_replace(text, "|", replaceString, repeatTillDone);
                return text;
            }

            if (replaceString.ToString() == "linefeed")
            {

                while (text.Contains(findString))
                {

                    text = text.Replace(findString, System.Environment.NewLine);
                }

                return text;
            }

            if (repeatTillDone)
            {
                while (text.Contains(findString))
                {
                    text = text.Replace(findString, replaceString.ToString());
                }
                return text;
            }
            else
            {
                try
                {
                    return text.Replace(findString, replaceString.ToString());
                }
                catch
                {
                }
            }

            return text;
        }
        public static string ReplaceString(string str, string oldValue, string newValue, StringComparison comparison)
        {
            /* DION - do we need this */

            StringBuilder sb = new StringBuilder();

            int previousIndex = 0;
            int index = str.IndexOf(oldValue, comparison);
            while (index != -1)
            {
                sb.Append(str.Substring(previousIndex, index - previousIndex));
                sb.Append(newValue);
                index += oldValue.Length;

                previousIndex = index;
                index = str.IndexOf(oldValue, index, comparison);
            }
            sb.Append(str.Substring(previousIndex));

            return sb.ToString();
        }
        /*-----------------------------------------------------------------------------------------*/

        /*-----------------------------------------------------------------------------------------*/
        /* FILE SYSTEM OPTIONS
        /*-----------------------------------------------------------------------------------------*/
        #region
        public static string ZipDirectory(string directoryPath, string zipCompletePathFileName)
        {
            //remove the file if it exists
            CMM.Functions.FileRemove(zipCompletePathFileName);

            System.IO.Compression.ZipFile.CreateFromDirectory(directoryPath, zipCompletePathFileName);

            return zipCompletePathFileName;
        }
        public static int NumFilesInDirectory(string directoryPath)
        {
            string[] fileEntries = Directory.GetFiles(directoryPath);
            int numFiles = fileEntries.Length;

            return numFiles;
        }
        public static string GetFileName(string fileNameWithPath)
        {
            //get the file information
            FileInfo fileInfo = new FileInfo(fileNameWithPath);
            string fileName = fileInfo.Name;
            return fileName;
        }
        public static string[] GetSubDirectories(string filePath)
        {
            string[] directories = Directory.GetDirectories(filePath);
            return directories;
        }
        public static string GetFileNameFromDirectory(string directoryPath, bool fileNameOnly = false)
        {
            string[] fileEntries = Directory.GetFiles(directoryPath);
            string fullFileName = "";
            foreach (string fileName in fileEntries)
            {
                //get the file information
                FileInfo fileInfo = new FileInfo(fileName);

                if (fileNameOnly)
                {
                    fullFileName = fileInfo.Name;
                }
                else
                {
                    fullFileName = fileInfo.FullName;
                }
                break;
            }

            return fullFileName;
        }
        public static void CleanFilesFromFolder(string mainFolderPath, int numHours)
        {

            //this function will bring in a path and clean out any folders taht are older than NUMHOURS
            //djr 9.4.18           
            DateTime currentTime = DateTime.Now;
            currentTime = currentTime.AddHours(-numHours); //subtract two days

            // Make a reference to a directory.
            DirectoryInfo mainDirectory = new DirectoryInfo(mainFolderPath);

            // Get a reference to each file in that directory.
            FileInfo[] fileList = mainDirectory.GetFiles();
            for (int counter = 0; counter < fileList.Length; counter++)
            {
                FileInfo file = fileList[counter];

                try
                {
                    if (file.CreationTime < currentTime)
                    {
                        file.Delete();
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Error: " + ex.Message);
                }
                finally
                {

                }

            }
        }
        public static void CleanFilesFromFolderIncludingSubDirectories(string mainFolderPath, int numHours)
        {
            string[] directoryList = Directory.GetDirectories(mainFolderPath);

            // clear out the current folder
            CleanFilesFromFolder(mainFolderPath, numHours);

            //now loop through the sub folders
            foreach (string directory in directoryList)
            {
                CleanFilesFromFolder(directory, numHours);
            }


        }

        public static string CleanTabName(string tabName)
        {
            tabName = Functions.cmm_replace(tabName, "/", "-");
            tabName = Functions.cmm_replace(tabName, "\\", "-");
            tabName = Functions.cmm_replace(tabName, ",", "");
            tabName = Functions.cmm_replace(tabName, "+", " ");
            tabName = Functions.cmm_replace(tabName, "#", "");
            tabName = Functions.cmm_replace(tabName, ";", "");

            // Get a list of invalid path characters.
            char[] invalidChars = Path.GetInvalidPathChars();

            for (int counter = 0; counter < invalidChars.Length; counter++)
            {
                char invalidChar = invalidChars[counter];
                tabName = Functions.cmm_replace(tabName, invalidChar.ToString(), "");
            }

            invalidChars = Path.GetInvalidFileNameChars();

            for (int counter = 0; counter < invalidChars.Length; counter++)
            {
                char invalidChar = invalidChars[counter];
                tabName = Functions.cmm_replace(tabName, invalidChar.ToString(), "");
            }


            return tabName;

        }
        public static string CleanFileName(string fileName)
        {
            fileName = Functions.cmm_replace(fileName, "/", "-");
            fileName = Functions.cmm_replace(fileName, "\\", "-");
            fileName = Functions.cmm_replace(fileName, ",", "");
            fileName = Functions.cmm_replace(fileName, "+", " ");
            fileName = Functions.cmm_replace(fileName, "#", "");

            // Get a list of invalid path characters.
            char[] invalidChars = Path.GetInvalidPathChars();

            for (int counter = 0; counter < invalidChars.Length; counter++)
            {
                char invalidChar = invalidChars[counter];
                fileName = Functions.cmm_replace(fileName, invalidChar.ToString(), "");
            }

            invalidChars = Path.GetInvalidFileNameChars();

            for (int counter = 0; counter < invalidChars.Length; counter++)
            {
                char invalidChar = invalidChars[counter];
                fileName = Functions.cmm_replace(fileName, invalidChar.ToString(), "");
            }


            return fileName;

        }
        public static string CleanFileNameForDownload(string fileName)
        {
            fileName = CleanFileName(fileName);
            fileName = Functions.cmm_cstr(fileName);
            fileName = Functions.cmm_replace(fileName, " ", "_");
            fileName = Functions.cmm_replace(fileName, "'", "");

            return fileName;

        }
        public static string CleanMarketNameForDownload(string marketName)
        {
            //get rid of PERIODS (.)
            marketName = CleanFileNameForDownload(marketName);
            marketName = Functions.cmm_replace(marketName, ".", "");


            return marketName;

        }
        public static void CleanFolder(string mainFolderPath, int numHours, bool cleanSubfolders = false)
        {
            //this function will bring in a path and clean out any folders taht are older than NUMHOURS
            //djr 9.4.18           
            DateTime currentTime = DateTime.Now;
            DirectoryInfo[] directoryList = null;

            currentTime = currentTime.AddHours(-numHours); //subtract two days

            // Make a reference to a directory.
            DirectoryInfo mainDirectory = new DirectoryInfo(mainFolderPath);

            if (cleanSubfolders)
            {
                directoryList = mainDirectory.GetDirectories();

                for (int counter = 0; counter < directoryList.Length; counter++)
                {
                    DirectoryInfo directory = directoryList[counter];

                    CleanFolder(directory.FullName, numHours, false);
                }
            }


            if (1 == 2)
            {
                directoryList = mainDirectory.GetDirectories();
                for (int counter = 0; counter < directoryList.Length; counter++)
                {
                    DirectoryInfo directory = directoryList[counter];

                    try
                    {
                        if (directory.LastAccessTime < currentTime)
                        {
                            directory.Delete(true);
                        }
                    }
                    finally
                    {

                    }

                }
            }

        }
        public static void DirectoryCreate(string path)
        {
            // Determine whether the directory exists. 
            if (Directory.Exists(path))
            {
                return;
            }

            // Try to create the directory.
            DirectoryInfo di = Directory.CreateDirectory(path);

        }
        public static void RenameFolder(string oldFolder, string newFolder)
        {
            // Determine whether the directory exists. 
            if (!Directory.Exists(oldFolder))
            {
                return;
            }

            try
            {

                Directory.Move(oldFolder, newFolder);
            }
            catch
            {

            }

        }
        public static bool MoveFolder(string source, string destination)
        {
            bool success = true;
            try
            {
                Directory.Move(source, destination);
            }
            catch
            {
                success = false;
            }

            return success;
        }
        public static void CopyFolder(string source, string destination)
        {
            try
            {
                if (!string.IsNullOrEmpty(destination))
                {
                    DirectoryCreate(destination);
                }
                // Process the list of files found in the directory. 
                string[] fileEntries = Directory.GetFiles(source);
                foreach (string fullFileName in fileEntries)
                {
                    string fileName = Functions.cmm_cstr(Functions.cmm_replace(fullFileName, source, ""));
                    string copyFileNamePatht = destination + fileName;

                    File.Copy(fullFileName, copyFileNamePatht);
                }
            }
            catch (Exception ex)
            {
                Log log = new Log("Functions.CopyFolder", Functions.WebsiteRootLocation());
                log.AddNote("Error", ex.Message);
                log.sendEmail = true;
                log.ErrorLog();

            }
        }

        public static double FileSizeByKilobytes(string fileName)
        {
            if (FileExists(fileName))
            {
                FileInfo fileInfo = new FileInfo(fileName);
                double filesize = fileInfo.Length;
                filesize = Functions.cmm_divide(filesize, 1000);

                return filesize;
            }
            else
            {
                return 0;
            }

        }
        public static void FileRename(string source, string destination)
        {
            if (Functions.FileExists(source))
            {
                File.Move(source, destination);
            }
        }
        public static void FileCopy(string source, string destination, bool removeSource = false)
        {
            try
            {
                File.Copy(source, destination, true);
            }
            catch
            {
                return;
            }

            if (removeSource)
            {
                Functions.FileRemove(source);
            }
        }
        public static Boolean FileExists(string fullPath)
        {

            if (string.IsNullOrEmpty(fullPath))
            {
                return false;
            }

            if (File.Exists(fullPath))
            {
                return true;
            }
            else
            {
                return false;
            }

        }
        public static void FileRemove(string fullPath)
        {

            try
            {

                if (string.IsNullOrEmpty(fullPath))
                {
                    return;
                }

                if (File.Exists(fullPath))
                {
                    File.Delete(fullPath);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error:" + ex.Message);
            }
            finally
            {

            }
            return;

        }
        public static void RemoveDirectory(string fullPath, bool deleteFiles = false)
        {
            try
            {
                if (string.IsNullOrEmpty(fullPath))
                {
                    return;
                }

                if (Directory.Exists(fullPath))
                {
                    Directory.Delete(fullPath, deleteFiles);
                }
                return;
            }
            catch
            {

            }
            return;

        }
        public static void DirectoryRename(string orignalPath, string newPath)
        {
            try
            {
                if (string.IsNullOrEmpty(orignalPath) || (string.IsNullOrEmpty(newPath)))
                {
                    return;
                }

                Directory.Move(orignalPath, newPath);

            }

            catch
            {

            }
            return;

        }
        public static bool DirectoryExists(string fullPath)
        {
            if (string.IsNullOrEmpty(fullPath))
            {
                return false;
            }

            if (Directory.Exists(fullPath))
            {
                return true;
            }
            return false;

        }
        public static string CreateTempFolder()
        {
            string tempFolder = "temp" + Functions.DateTimeStamp(true) + "\\";
            return tempFolder;
        }
        public static string FileCreatedDate(string fullPath)
        {
            FileInfo fileInfo = new FileInfo(fullPath);

            string createDate = Functions.cmm_date(fileInfo.CreationTime.ToString());

            return createDate;
        }

        public static string AddDateTimeToFileName(FileInfo fileInfo)
        {
            //this will only return the file name (not the full path)
            string reportFileName = "";

            string reportFileExtension = fileInfo.Extension;
            reportFileName = Functions.cmm_replace(fileInfo.Name, reportFileExtension, "");
            reportFileName += "_" + Functions.DateTimeStamp();
            reportFileName += reportFileExtension;

            return reportFileName;
        }
        #endregion
        /*-----------------------------------------------------------------------------------------*/





        /*-----------------------------------------------------------------------------------------*/
        /* Date Functions
        /*-----------------------------------------------------------------------------------------*/
        #region
        public static int GetYear(object oDate = null)
        {
            if (oDate == null)
            {
                oDate = CMM.Functions.Today();
            }
            try
            {
                DateTime date = Convert.ToDateTime(oDate);
                return date.Year;
            }
            catch
            {
                return 0;
            }

        }
        public static string DateTimeStamp(bool includeMilliseconds = false)

        {
            DateTime dateTime = DateTime.Now;
            string returnString = "";


            returnString = dateTime.Year + CMM.Functions.cmm_leadingZeros(dateTime.Month.ToString(), 2) + CMM.Functions.cmm_leadingZeros(dateTime.Day.ToString(), 2);
            returnString += CMM.Functions.cmm_leadingZeros(dateTime.Hour.ToString(), 2) + CMM.Functions.cmm_leadingZeros(dateTime.Minute.ToString(), 2);

            if (includeMilliseconds)
            {
                returnString += CMM.Functions.cmm_leadingZeros(dateTime.Second.ToString(), 2) + CMM.Functions.cmm_leadingZeros(dateTime.Millisecond.ToString(), 4);

            }
            return returnString;
        }
        public static string Today(bool twoDigitYear = true)
        {
            return cmm_date(DateTime.Now, twoDigitYear);
        }
        public static string Yesterday()
        {
            string today = Today();
            string yesterday = Functions.DateAdd(today, "d", -1);
            return yesterday;
        }
        public static string Now()
        {
            return DateTime.Now.ToString();
        }
        public static string CurrentTime()
        {
            return DateTime.Now.ToString("HH:mm tt");
        }

        /*-----------------------------------------------------------------------------------------*/
        /* MONTH Functions
        /*-----------------------------------------------------------------------------------------*/
        
        public static string GetMonthName(object tempValue, bool showNumbers = false)
        {
            string monthName = "";
            int monthNumber = 0;
            DateTime _dateValue;
            string _value = cmm_cstr(tempValue);

            if (Functions.cmm_date(_value) != "")
            {
                //if there is a valid date
                if (DateTime.TryParse(_value, out _dateValue))
                {
                    //get the month name
                    monthNumber = _dateValue.Month;
                    monthName = CultureInfo.CurrentCulture.DateTimeFormat.GetMonthName(monthNumber);
                    if (showNumbers)
                    {
                        monthName = Functions.cmm_leadingZeros(monthNumber, 2) + "-" + monthName;
                    }
                }
            }
            else
            {
                try
                {
                    monthNumber = Convert.ToInt16(_value);
                }
                catch { }

                if ((monthNumber >= 1) && (monthNumber <= 12))
                {
                    //get the month name
                    monthName = CultureInfo.CurrentCulture.DateTimeFormat.GetMonthName(monthNumber);
                    if (showNumbers)
                    {
                        monthName = Functions.cmm_leadingZeros(monthNumber, 2) + "-" + monthName;
                    }
                }
                else
                {
                    switch (monthNumber)
                    {
                        case 13:
                        case 23: //Tally
                            return "Holiday";
                        case 99:
                            return "Yearly";
                        case 100:
                            return "Winter";
                        case 101:
                            return "Spring";
                        case 102:
                            return "Summer";
                        case 103:
                            return "Fall";

                    }
                }


            }

            //if there is no month then return N/A
            //monthName = cmm_defaultValue(monthName, "TBD");

            return monthName;
        }
        public static string GetMonthNameAbbreviation(object tempValue, bool showNumbers = false, bool upperCase = true)
        {
            string monthName = "";
            int monthNumber = 0;
            DateTime _dateValue;
            string _value = cmm_cstr(tempValue);

            if (Functions.cmm_date(_value) != "")
            {
                //if there is a valid date
                if (DateTime.TryParse(_value, out _dateValue))
                {
                    //get the month name
                    monthNumber = _dateValue.Month;
                    monthName = CultureInfo.CurrentCulture.DateTimeFormat.GetAbbreviatedMonthName(monthNumber);
                    if (showNumbers)
                    {
                        monthName = Functions.cmm_leadingZeros(monthNumber, 2) + "-" + monthName;
                    }
                }
            }
            else
            {
                try
                {
                    monthNumber = Convert.ToInt16(_value);
                }
                catch { }

                if ((monthNumber >= 1) && (monthNumber <= 12))
                {
                    //get the month name
                    monthName = CultureInfo.CurrentCulture.DateTimeFormat.GetAbbreviatedMonthName(monthNumber);
                    if (showNumbers)
                    {
                        monthName = Functions.cmm_leadingZeros(monthNumber, 2) + "-" + monthName;
                    }
                }
                else
                {
                    switch (monthNumber)
                    {
                        case 13:
                        case 23: //Tally
                            return "HOL";
                        case 99:
                            return "YRL";
                        case 100:
                            return "WTR";
                        case 101:
                            return "SPR";
                        case 102:
                            return "SUM";
                        case 103:
                            return "FAL";

                    }
                }


            }

            //if there is no month then return N/A


            monthName = cmm_defaultValue(monthName, "TBD");

            if (upperCase)
            {
                monthName = Functions.UpperCase(monthName);
            }
            return monthName;
        }
        public static int GetMonthNumber(object oDate)
        {
            try
            {
                DateTime date = Convert.ToDateTime(oDate);
                return date.Month;
            }
            catch
            {
                //fall to the next test
            }

            string monthString = Functions.cmm_cstr(oDate);

            switch (Functions.LowerCase(monthString))
            {
                case "january":
                case "jan":
                case "1":
                    return 1;
                case "february":
                case "feb":
                case "2":
                    return 2;
                case "march":
                case "mar":
                case "3":
                    return 3;
                case "april":
                case "apr":
                case "4":
                    return 4;
                case "may":
                case "5":
                    return 5;
                case "june":
                case "jun":
                case "6":
                    return 6;
                case "july":
                case "jul":
                case "7":
                    return 7;
                case "august":
                case "aug":
                case "8":
                    return 8;
                case "september":
                case "sep":
                case "9":
                    return 9;
                case "october":
                case "oct":
                case "10":
                    return 10;
                case "november":
                case "nov":
                case "11":
                    return 11;
                case "december":
                case "dec":
                case "12":
                    return 12;
                case "holiday": //used for PPM
                case "hol": //used for ratings builder
                case "hl": //1.26.26
                case "13":
                    return 13;
                case "yearly":
                    return 99; //used for Insight/CPR
                case "winter":
                    return 100;//used for Insight/CPR
                case "spring":
                    return 101;//used for Insight/CPR
                case "summer":
                    return 102;//used for Insight/CPR
                case "fall":
                    return 103;//used for Insight/CPR

            }

            //return
            return 0;

        }
        public static int GetDayOfMonth(object oDate)
        {
            try
            {
                DateTime date = Convert.ToDateTime(oDate);
                return date.Day;
            }
            catch
            {
                return 0;
            }


        }

        /*-----------------------------------------------------------------------------------------*/
        /* TIME Functions
        /*-----------------------------------------------------------------------------------------*/
        public static string TimeAdjustment(string time, TimeZone timeZone)
        {
            time = DateAdd(time, "h", timeZone.TimeZoneDifferenceEastern);
            return time;


        }
        public static bool TimeNowValidBetweenTwoDates(string startTime, string endTime, TimeZone timeZone = null)
        {
            //used in Focus Group
            string timeNow = DateTime.Now.ToString();
            if (timeZone == null)
            {
                timeZone = new TimeZone();
            }
            timeNow = Functions.TimeAdjustment(timeNow, timeZone);

            //if value is negative then starttime is before Current Time (so valid)
            double validStartTime = cmm_validTime(startTime, timeNow);

            //if value is negative then CurrentTiem is before endTime (so valid)
            double validEndTime = cmm_validTime(timeNow, endTime);

            if ((validStartTime < 0) && (validEndTime < 0))
            {
                return true;
            }

            return false;
        }
        /*-----------------------------------------------------------------------------------------*/
        public static string GetDateFromPPM(string ppmDate)
        {
            string formattedDate = "";

            string month = Functions.cmm_left(ppmDate, 2);
            ppmDate = Functions.cmm_right(ppmDate, 6);

            string day = Functions.cmm_left(ppmDate, 2);
            string year = Functions.cmm_right(ppmDate, 4);

            formattedDate = month + "/" + day + "/" + year;

            formattedDate = Functions.cmm_date(formattedDate);

            return formattedDate;

        }
        public static string FormatMediaMonitorDate(DateTime dateTime)
        {
            //---------------------------------------------------------------------------------
            //this function formats the date/time so it works properly in the MediaMonitor calls
            //---------------------------------------------------------------------------------

            string newDate = dateTime.ToString("yyyy-MM-dd");

            return newDate;
        }

        public static string cmm_date(object text, bool twoDigitYear = true, bool twoDigitMonthDay = true)
        {
            //=================================================================================
            //This will make sure that the date return is a date.  If the data is 
            //bad then it will return BLANK
            //=================================================================================

            string newText = cmm_cstr(text);
            DateTime dt;
            bool isDate = false;
            string newDate = "";

            isDate = DateTime.TryParse(newText, out dt);

            if (isDate)
            {
                if (twoDigitYear)
                {
                    if (twoDigitMonthDay)
                    {
                        newDate = cmm_leadingZeros(dt.Month, 2) + "/" + cmm_leadingZeros(dt.Day, 2) + "/" + cmm_right(dt.Year, 2);
                    }
                    else
                    {
                        newDate = dt.Month + "/" + dt.Day + "/" + cmm_right(dt.Year, 2);

                    }
                }
                else
                {
                    if (twoDigitMonthDay)
                    {
                        newDate = cmm_leadingZeros(dt.Month, 2) + "/" + cmm_leadingZeros(dt.Day, 2) + "/" + dt.Year;
                    }
                    else
                    {
                        newDate = dt.Month + "/" + dt.Day + "/" + dt.Year;
                    }
                }
                return newDate;
            }
            else
            {
                return "";
            }
        }

        public static string cmm_date_NoYear(object text)
        {
            //=================================================================================
            //This will make sure that the date return is a date.  If the data is 
            //bad then it will return BLANK
            //=================================================================================

            string newText = cmm_date(text);
            DateTime dt;
            bool isDate = false;
            string newDate = "";

            isDate = DateTime.TryParse(newText, out dt);

            if (isDate)
            {
                newDate = Functions.cmm_leadingZeros(dt.Month, 2) + "/" + Functions.cmm_leadingZeros(dt.Day, 2);
                return newDate;
            }
            else
            {
                return "";
            }
        }
        public static string cmm_dateYearFirst(object text)
        {
            //=================================================================================
            //This will make sure that the date return is a date.  If the data is 
            //bad then it will return BLANK
            //=================================================================================

            string newText = cmm_cstr(text);
            DateTime dt;
            bool isDate = false;
            string newDate = "";

            isDate = DateTime.TryParse(newText, out dt);

            if (isDate)
            {
                newDate = dt.Year + "-" + cmm_leadingZeros(dt.Month, 2) + "-" + cmm_leadingZeros(dt.Day, 2);

                return newDate;
            }
            else
            {
                return "";
            }
        }
        public static bool IsDate(object value)
        {
            string checkValue = Functions.cmm_date(value);

            if (string.IsNullOrEmpty(checkValue))
            {
                return false;
            }

            return true;
        }


        public static int GetSecondsFromMusicPointTime(string timeString)
        {

            if (string.IsNullOrEmpty(timeString))
            {
                return -1;
            }

            try
            {
                string[] timeSplit = Functions.Split(timeString, ":");

                int minutes = Functions.cmm_cint(timeSplit[0]);
                int seconds = Functions.cmm_cint(timeSplit[1]);

                int totalSeconds = minutes * 60;
                totalSeconds += seconds;
                return totalSeconds;

            }
            catch
            {
                return -1;
            }

        }
        public static string ParseDate(string date, string format = "mmddyy")
        {
            string returnDate = date;
            string month = "";
            string day = "";
            string year = "";

            switch (format)
            {
                case "mmddyy":
                    month = cmm_left(date, 2);
                    year = cmm_right(date, 2);
                    day = cmm_mid(date, 3, 2);

                    returnDate = month + "/" + day + "/" + year;
                    break;
                case "mmddyyyy":
                    month = cmm_left(date, 2);
                    year = cmm_right(date, 4);

                    day = cmm_mid(date, 3, 2);

                    returnDate = month + "/" + day + "/" + year;
                    break;
            }
            return returnDate;
        }



        public static DateTime cmm_dateTimeNotNullable(object text)
        {
            //******************************************************************************
            //this will bring in a date time and convert it to a date time string
            //based on my custom functions
            //******************************************************************************		
            string newText = cmm_cstr(text);
            bool isDate = false;
            DateTime dt;

            string newDate = cmm_date(newText) + " " + cmm_time(newText, true);

            isDate = DateTime.TryParse(newDate, out dt);

            if (isDate)
            {
                return dt;
            }
            return dt;

        }
        public static DateTime? cmm_datetime(object text)
        {
            //******************************************************************************
            //this will bring in a date time and convert it to a date time string
            //based on my custom functions
            //******************************************************************************		
            string newText = cmm_cstr(text);
            bool isDate = false;
            DateTime dt;

            string newDate = cmm_date(newText) + " " + cmm_time(newText, true);

            isDate = DateTime.TryParse(newDate, out dt);

            if (isDate)
            {
                return dt;
            }
            else
            {
                return null;
            }

        }
        public static DateTime cmm_dateNonNullable(object text)
        {
            //******************************************************************************
            //this will bring in a date time and convert it to a date time string
            //based on my custom functions
            //******************************************************************************		
            string newText = cmm_cstr(text);
            bool isDate = false;
            DateTime dt;

            string newDate = cmm_date(newText);

            isDate = DateTime.TryParse(newDate, out dt);

            return dt;

        }
        public static DateTime GetDateTime(string text)
        {
            DateTime dt;

            //see if it will parse down to a datetime
            if (DateTime.TryParse(text, out dt) == false)
            {
                //if not return an error
                return dt;
            }

            return dt;
        }
        public static DateTime CDate(string date)
        {
            DateTime dateTime = DateTime.Parse(date);

            return dateTime;

        }



        public static string GetDayOfWeekName(object oValue, bool longName = true)
        {
            //convert to string
            string sValue = Functions.cmm_cstr(oValue);
            string dayOfWeekName = "";

            if (Functions.IsDate(sValue))
            {
                DateTime dateTimeValue;

                //if there is a valid date
                if (DateTime.TryParse(sValue, out dateTimeValue))
                {
                    dayOfWeekName = dateTimeValue.DayOfWeek.ToString();
                }
            }
            else
            {
                int dayOfWeekValue = Functions.cmm_cint(oValue);
                switch (dayOfWeekValue)
                {
                    case Globals.DAY_OF_WEEK_SATURDAY:
                        dayOfWeekName = "Saturday";
                        break;
                    case Globals.DAY_OF_WEEK_SUNDAY:
                        dayOfWeekName = "Sunday";
                        break;
                    case Globals.DAY_OF_WEEK_MONDAY:
                        dayOfWeekName = "Monday";
                        break;
                    case Globals.DAY_OF_WEEK_TUESDAY:
                        dayOfWeekName = "Tuesday";
                        break;
                    case Globals.DAY_OF_WEEK_WEDNESDAY:
                        dayOfWeekName = "Wednesday";
                        break;
                    case Globals.DAY_OF_WEEK_THURSDAY:
                        dayOfWeekName = "Thursday";
                        break;
                    case Globals.DAY_OF_WEEK_FRIDAY:
                        dayOfWeekName = "Friday";
                        break;
                    default:
                        dayOfWeekName = "N/A";
                        break;
                }
            }


            dayOfWeekName = cmm_defaultValue(dayOfWeekName, "N/A");

            if (!longName)
            {
                dayOfWeekName = Functions.cmm_left(dayOfWeekName, 3);
            }
            return dayOfWeekName;

        }
        public static int GetDayOfWeekNumber(object oValue)
        {
            string stringValue = Functions.cmm_cstr(oValue);

            //if we have an actual date
            #region
            if (Functions.IsDate(stringValue))
            {
                int dayOfWeek = -1;
                DateTime dateValue;

                //if there is a valid date
                if (DateTime.TryParse(stringValue, out dateValue))
                {
                    dayOfWeek = (int)dateValue.DayOfWeek; //Sunday = 0; Saturday = 6
                    switch (dayOfWeek)
                    {
                        case 0: //Sunday
                            return Globals.DAY_OF_WEEK_SUNDAY;
                        case 1: //Monday
                            return Globals.DAY_OF_WEEK_MONDAY;
                        case 2: //Tuesday
                            return Globals.DAY_OF_WEEK_TUESDAY;
                        case 3: //Wednesday
                            return Globals.DAY_OF_WEEK_WEDNESDAY;
                        case 4: //Thursday
                            return Globals.DAY_OF_WEEK_THURSDAY;
                        case 5: //Friday
                            return Globals.DAY_OF_WEEK_FRIDAY;
                        case 6: //Saturday
                            return Globals.DAY_OF_WEEK_SATURDAY;
                    }
                }
            }
            #endregion

            //if we have a string value
            #region
            stringValue = Functions.LowerCase(stringValue);
            switch (stringValue)
            {
                case "sunday":
                case "sun":
                    return Globals.DAY_OF_WEEK_SUNDAY;
                case "monday":
                case "mon":
                    return Globals.DAY_OF_WEEK_MONDAY;
                case "tuesday":
                case "tue":
                    return Globals.DAY_OF_WEEK_TUESDAY;
                case "wednesday":
                case "wed":
                    return Globals.DAY_OF_WEEK_WEDNESDAY;
                case "thursday":
                case "thu":
                case "thur":
                    return Globals.DAY_OF_WEEK_THURSDAY;
                case "friday":
                case "fri":
                    return Globals.DAY_OF_WEEK_FRIDAY;
                case "saturday":
                case "sat":
                    return Globals.DAY_OF_WEEK_SATURDAY;
            }
            #endregion

            return -1;
        }

        public static string WriteOutFullDate(object oDate)
        {
            string dayOfWeek = Functions.GetDayOfWeekName(oDate);
            string monthName = Functions.GetMonthName(oDate);
            int dayOfMOnth = Functions.GetDayOfMonth(oDate);
            int year = Functions.GetYear(oDate);

            string writeOutDate = dayOfWeek + " " + monthName + " " + dayOfMOnth + ", " + year;
            return writeOutDate;
        }





        public static string ConvertDateTime(object text, bool showSeconds = false)
        {
            //******************************************************************************
            //this will bring in a date time and convert it to a date time string
            //based on my custom functions
            //******************************************************************************		
            string newText = cmm_cstr(text);
            bool isDate = false;
            DateTime dt;

            string newDate = cmm_date(newText) + " " + cmm_time(newText, showSeconds);

            isDate = DateTime.TryParse(newDate, out dt);

            if (isDate)
            {
                return newDate;
            }
            else
            {
                return null;
            }

        }
        public static string cmm_datetime(object text, bool showSeconds = true)
        {
            //******************************************************************************
            //this will bring in a date time and convert it to a date time string
            //based on my custom functions
            //******************************************************************************		
            string newText = cmm_cstr(text);
            bool isDate = false;
            DateTime dt;

            string newDate = cmm_date(newText) + " " + cmm_time(newText, showSeconds);

            isDate = DateTime.TryParse(newDate, out dt);

            if (isDate)
            {
                return newDate;
            }
            else
            {
                return "";
            }

        }
        public static string BuildTime(string hour, string minute, string ampm)
        {
            string newTime = "";

            if (string.IsNullOrEmpty(hour) | string.IsNullOrEmpty(minute) | string.IsNullOrEmpty(ampm))
            {
                return newTime;
            }

            newTime = Functions.cmm_leadingZeros(hour, 2) + ":" + Functions.cmm_leadingZeros(minute, 2) + ampm;

            return newTime;
        }
        public static int GetHour(string text)
        {
            DateTime dt;

            int hour = 0;

            //see if it will parse down to a datetime
            if (DateTime.TryParse(text, out dt) == false)
            {
                //if not return an error
                return -1;
            }

            //get the current hour
            hour = dt.Hour;

            return hour;

        }
        public static int GetMinute(string text)
        {
            DateTime dt;

            int minute = 0;

            //see if it will parse down to a datetime
            if (DateTime.TryParse(text, out dt) == false)
            {
                //if not return an error
                return -1;
            }

            //get the current hour
            minute = dt.Minute;

            return minute;

        }
        public static int GetSeconds(string text)
        {
            DateTime dt;

            int minute = 0;

            //see if it will parse down to a datetime
            if (DateTime.TryParse(text, out dt) == false)
            {
                //if not return an error
                return -1;
            }

            //get the current hour
            minute = dt.Second;

            return minute;

        }
        public static string TimeHour(string text, int defaultValue = 12)
        {
            DateTime dt;

            int hour = 0;

            //see if it will parse down to a datetime
            if (DateTime.TryParse(text, out dt) == false)
            {
                //if not return an error
                return defaultValue.ToString();
            }

            //get the current hour
            hour = dt.Hour;
            switch (hour)
            {
                case 0:
                    hour = 12;
                    break;
                case 13:
                case 14:
                case 15:
                case 16:
                case 17:
                case 18:
                case 19:
                case 20:
                case 21:
                case 22:
                case 23:
                    hour = hour - 12;
                    break;
            }
            return hour.ToString();

        }
        public static string TimeMinute(string text, int defaultValue = 0)
        {
            DateTime dt;

            int minute = 0;

            //see if it will parse down to a datetime
            if (DateTime.TryParse(text, out dt) == false)
            {
                //if not return an error
                return Functions.cmm_leadingZeros(defaultValue, 2);
            }

            //get the current hour
            minute = dt.Minute;
            return minute.ToString();

        }
        public static string TimeSecond(string text, int defaultValue = 0)
        {
            DateTime dt;

            int minute = 0;

            //see if it will parse down to a datetime
            if (DateTime.TryParse(text, out dt) == false)
            {
                //if not return an error
                return Functions.cmm_leadingZeros(defaultValue, 2);
            }

            //get the current hour
            minute = dt.Second;
            return minute.ToString();

        }
        public static string TimeAMPM(string text)
        {
            DateTime dt;

            int hour = 0;
            string ampm = "am";

            //see if it will parse down to a datetime
            if (DateTime.TryParse(text, out dt) == false)
            {
                //if not return an error
                return "Error!";
            }

            //get the current hour
            hour = dt.Hour;

            switch (hour)
            {
                case 12:
                    ampm = "pm";
                    break;
                case 0:
                    ampm = "am";
                    break;
                case 13:
                case 14:
                case 15:
                case 16:
                case 17:
                case 18:
                case 19:
                case 20:
                case 21:
                case 22:
                case 23:
                    ampm = "pm";
                    break;
                default:
                    ampm = "am";
                    break;
            }

            return ampm;
        }
        public static string FormatTimeDiff(object value1, object value2)
        {
            string date1 = cmm_cstr(value1);
            string date2 = cmm_cstr(value2);
            DateTime dateTime1;
            DateTime dateTime2;

            //see if it will parse down to a datetime
            if (DateTime.TryParse(date1, out dateTime1) == false)
            {
                //if not return an error
                return "Error!";
            }

            //see if it will parse down to a datetime
            if (DateTime.TryParse(date2, out dateTime2) == false)
            {
                //if not return an error
                return "Error!";
            }

            TimeSpan timeDiff;
            string returnValue = "";

            timeDiff = dateTime2 - dateTime1;

            int iMins = Convert.ToInt32(timeDiff.TotalMinutes);
            int numDays = iMins / 1440;
            int numHours = ((iMins - (numDays * 1440)) / 60);
            int remainingMinutes = iMins - (numDays * 1440) - (numHours * 60);


            returnValue = numDays + "days&nbsp;" + numHours + "hrs&nbsp;" + remainingMinutes + "mins";

            return returnValue;

        }
        public static string cmm_time(string text, bool showSeconds = false)
        {
            //******************************************************************************
            //this will bring in string.  Check to see if it's a date
            //if it is it will try and get the time
            //******************************************************************************		
            string newText = cmm_cstr(text);
            string returnTime = "";
            DateTime dt;

            int hour = 0;
            string ampm = "am";

            //see if it will parse down to a datetime
            if (DateTime.TryParse(newText, out dt) == false)
            {
                //if not return an error
                return "Error!";
            }

            //get the current hour
            hour = dt.Hour;

            switch (hour)
            {
                case 12:
                    ampm = "pm";
                    break;
                case 0:
                    ampm = "am";
                    hour = 12;
                    break;
                case 13:
                case 14:
                case 15:
                case 16:
                case 17:
                case 18:
                case 19:
                case 20:
                case 21:
                case 22:
                case 23:
                    ampm = "pm";
                    hour = hour - 12;
                    break;
                default:
                    ampm = "am";
                    break;
            }

            returnTime = hour + ":" + cmm_leadingZeros(dt.Minute, 2);

            if (showSeconds)
            {
                returnTime += ":" + cmm_leadingZeros(dt.Second, 2);
            }


            returnTime += " " + ampm;

            return returnTime;
        }
        public static string cmm_timeString(double seconds = 0)
        {
            double dMinutes = seconds / 60;
            dMinutes = dMinutes - .5;
            int minutes = Convert.ToInt32(dMinutes);
            int remainingSecs = Convert.ToInt32(seconds) - (minutes * 60);

            if (seconds == 0)
            {
                return "N/A";
            }
            else
            {
                switch (minutes)
                {
                    case 0:
                        return remainingSecs + "secs";
                    default:
                        return minutes + "m " + remainingSecs + "s";
                }
            }
        }

        public static double cmm_validTime(string startTime, string endTime)
        {
            if ((startTime == "") | (endTime == ""))
            {
                return 0;
            }
            //=================================================================================
            //
            //=================================================================================
            //if it returns a NEGATIVE number, then startTime is before endtime
            DateTime startDateTime = Convert.ToDateTime(startTime);
            DateTime startEndTime = Convert.ToDateTime(endTime);

            TimeSpan timeDiff;

            timeDiff = startDateTime - startEndTime;

            return timeDiff.TotalMinutes;
        }
        public static string TimeGroup(int hour)
        {
            switch (hour)
            {
                case 0:
                    return "12:00-12:59am";
                case 1:
                    return "1:00-1:59am";
                case 2:
                    return "2:00-2:59am";
                case 3:
                    return "3:00-3:59am";
                case 4:
                    return "4:00-4:59am";
                case 5:
                    return "5:00-5:59am";
                case 6:
                    return "6:00-6:59am";
                case 7:
                    return "7:00-7:59am";
                case 8:
                    return "8:00-1:59am";
                case 9:
                    return "9:00-1:59am";
                case 10:
                    return "10:00-18:59am";
                case 11:
                    return "11:00-11:59am";
                case 12:
                    return "12:00-12:5pm";
                case 13:
                    return "1:00-1:59pm";
                case 14:
                    return "2:00-2:59pm";
                case 15:
                    return "3:00-3:59pm";
                case 16:
                    return "4:00-4:59pm";
                case 17:
                    return "5:00-5:59pm";
                case 18:
                    return "6:00-6:59pm";
                case 19:
                    return "7:00-7:59pm";
                case 20:
                    return "8:00-1:59pm";
                case 21:
                    return "9:00-1:59pm";
                case 22:
                    return "10:00-18:59pm";
                case 23:
                    return "11:00-11:59pm";
            }

            return "N/A";
        }
        public static bool cmm_validDate(string firstDate, string secondDate, string durationType = "d")
        {
            //=================================================================================
            //_DurationType
            //d - Days
            //m - minutes
            //=================================================================================
            //if it returns a NEGATIVE number, then firstDate is before secondDate
            DateTime startDateTime = Convert.ToDateTime(firstDate);
            DateTime startEndTime = Convert.ToDateTime(secondDate);
            TimeSpan timeDiff;
            bool validDate = false;

            timeDiff = startDateTime - startEndTime;

            switch (durationType)
            {
                case "m":   //minutes
                    if (timeDiff.TotalMinutes < 0)
                    {
                        validDate = false;
                    }
                    else
                    {
                        validDate = true;
                    }
                    break;
                default:
                    if (timeDiff.TotalDays < 0)
                    {
                        validDate = false;
                    }
                    else
                    {
                        validDate = true;
                    }
                    break;
            }
            return validDate;
        }
        public static int cmm_dateDiff(string latest2021, string earliest2020, string durationType = "d")
        {
            try
            {
                //=================================================================================
                //_DurationType
                //d - Days
                //m - minutes
                //=================================================================================
                DateTime startDateTime = Convert.ToDateTime(latest2021);
                DateTime startEndTime = Convert.ToDateTime(earliest2020);
                TimeSpan timeDiff;

                timeDiff = startDateTime - startEndTime;

                switch (durationType)
                {
                    case "w": //weeks
                    case "weeks":
                    case "week":
                        int numDays = Functions.cmm_cint(timeDiff.TotalDays);
                        double numWeeks = numDays / 7;
                        return Functions.cmm_cint(numWeeks);
                    case "m":   //minutes
                    case "min":
                    case "mins":
                    case "minute":
                    case "minutes":
                        return Functions.cmm_cint(timeDiff.TotalMinutes);
                    case "s": //seconds
                    case "secs":
                    case "seconds":
                    case "sec":
                    case "second":
                        return Functions.cmm_cint(timeDiff.TotalSeconds);
                    case "h":
                    case "hour":
                    case "hours":
                    case "hr":
                    case "hrs":
                        return Functions.cmm_cint(timeDiff.TotalHours);
                    case "year":
                    case "y":
                    case "years":
                        double yearDays = timeDiff.TotalDays;
                        double numYears = yearDays / 365;
                        return Functions.cmm_cint(numYears);
                    case "months":
                    case "month":
                        double monthDays = timeDiff.TotalDays;
                        double numMonths = monthDays / 31;
                        return Functions.cmm_cint(numMonths);
                    default:

                        //days
                        return Functions.cmm_cint(timeDiff.TotalDays);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                return -1;
            }

        }
        public static int cmm_timeDiff(string firstDate, string secondDate, string durationType = "h")
        {
            try
            {
                //=================================================================================
                //_DurationType

                //=================================================================================
                DateTime startDateTime = Convert.ToDateTime(firstDate);
                DateTime startEndTime = Convert.ToDateTime(secondDate);
                TimeSpan timeDiff;

                timeDiff = startDateTime - startEndTime;

                switch (durationType)
                {
                    case "h": //hours
                        return Functions.cmm_cint(timeDiff.TotalHours);
                    case "q":   //quarterHours
                        double minutes = Functions.cmm_cint(timeDiff.TotalMinutes);
                        double quarterHours = minutes / 15;
                        return Functions.cmm_cint(Functions.cmm_round(quarterHours));
                    case "m":   //minutes
                    case "min":
                    case "minutes":
                    case "mins":
                        return Functions.cmm_cint(timeDiff.TotalMinutes);
                    case "s":
                    case "secs":
                    case "seconds":
                        return Functions.cmm_cint(timeDiff.TotalSeconds);

                    default:
                        return 0;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                return 0;
            }

        }
        public static string cmm_firstDayOfMonth(string _tempDate)
        {
            string returnValue = "";
            DateTime testDate;

            //make sure we have a date
            if (cmm_date(_tempDate) != "")
            {
                testDate = Convert.ToDateTime(_tempDate);
                returnValue = cmm_leadingZeros(testDate.Month, 2) + "/01/" + testDate.Year;
            }

            return returnValue;
        }
        public static string cmm_lastDayOfMonth(string _tempDate)
        {
            string returnValue = "";
            DateTime testDate;

            //first get the first day of the current month
            _tempDate = cmm_firstDayOfMonth(_tempDate);

            //make sure we have a date
            if (cmm_date(_tempDate) != "")
            {
                testDate = Convert.ToDateTime(_tempDate);

                //add a month to the date
                testDate = testDate.AddMonths(1);

                //now subtract a day
                testDate = testDate.AddDays(-1);

                returnValue = cmm_date(testDate);
            }

            return returnValue;
        }

        public static string cmm_sundaysDate(string _tempDate)
        {
            string returnValue = "";
            DateTime testDate;

            //make sure we have a date
            if (cmm_date(_tempDate) != "")
            {
                testDate = Convert.ToDateTime(_tempDate);

                switch (testDate.DayOfWeek)
                {
                    case System.DayOfWeek.Sunday:
                        returnValue = cmm_date(testDate);
                        break;
                    case System.DayOfWeek.Monday:
                        returnValue = cmm_date(testDate.AddDays(-1));
                        break;
                    case System.DayOfWeek.Tuesday:
                        returnValue = cmm_date(testDate.AddDays(-2));
                        break;
                    case System.DayOfWeek.Wednesday:
                        returnValue = cmm_date(testDate.AddDays(-3));
                        break;
                    case System.DayOfWeek.Thursday:
                        returnValue = cmm_date(testDate.AddDays(-4));
                        break;
                    case System.DayOfWeek.Friday:
                        returnValue = cmm_date(testDate.AddDays(-5));
                        break;
                    case System.DayOfWeek.Saturday:
                        returnValue = cmm_date(testDate.AddDays(-6));
                        break;
                }
            }

            return returnValue;

        }
        public static string cmm_saturdaysDate(string _tempDate)
        {
            string returnValue = "";
            DateTime testDate;

            _tempDate = cmm_sundaysDate(_tempDate);

            //make sure we have a date
            if (cmm_date(_tempDate) != "")
            {
                testDate = Convert.ToDateTime(_tempDate);
                returnValue = cmm_date(testDate.AddDays(-1));
            }

            return returnValue;
        }
        public static string cmm_mondaysDate(string _tempDate)
        {
            string returnValue = "";
            DateTime testDate;

            _tempDate = cmm_sundaysDate(_tempDate);

            //make sure we have a date
            if (cmm_date(_tempDate) != "")
            {
                testDate = Convert.ToDateTime(_tempDate);
                returnValue = cmm_date(testDate.AddDays(1));
            }

            return returnValue;

        }
        public static string FridaysDateFromMondaysDate(string mondaysDate)
        {
            string fridaysDate = Functions.DateAdd(mondaysDate, "d", 4);
            return fridaysDate;
        }

        public static int WeekOfMonth(string stringDate)
        {
            DateTime date;
            DateTime.TryParse(stringDate, out date);
            DateTime firstMonthDay = new DateTime(date.Year, date.Month, 1);
            DateTime firstMonthMonday = firstMonthDay.AddDays((System.DayOfWeek.Monday + 7 - firstMonthDay.DayOfWeek) % 7);
            if (firstMonthMonday > date)
            {
                firstMonthDay = firstMonthDay.AddMonths(-1);
                firstMonthMonday = firstMonthDay.AddDays((System.DayOfWeek.Monday + 7 - firstMonthDay.DayOfWeek) % 7);
            }
            return (date - firstMonthMonday).Days / 7 + 1;
        }
        public static bool TimeInPast(string date, bool todayIsPast = false)
        {


            if (!string.IsNullOrEmpty(CMM.Functions.cmm_date(date)))
            {

                int dateDiff = Functions.cmm_dateDiff(date, DateTime.Now.ToString(), "s");

                if (dateDiff < 0)
                {
                    return true;
                }

                if ((dateDiff == 0) && (todayIsPast))
                {
                    return true;
                }
            }



            return false;



        }
        public static bool TimeInPast(string checkDateTime, string durationType = "day")
        {
            string nowDate = DateTime.Now.ToString();

            int dateDiff = Functions.cmm_dateDiff(checkDateTime, nowDate, durationType);

            if (dateDiff < 0)
            {
                return true;
            }

            return false;



        }
        public static bool DateInPast(string date, bool todayIsPast = false)
        {


            if (!string.IsNullOrEmpty(CMM.Functions.cmm_date(date)))
            {

                int dateDiff = Functions.cmm_dateDiff(date, Functions.Today(), "day");

                if (dateDiff < 0)
                {
                    return true;
                }

                if ((dateDiff == 0) && (todayIsPast))
                {
                    return true;
                }
            }



            return false;



        }

        public static bool DateBetweenDates(string startDate, string endDate, string dateValue)
        {
            bool inBetweenDates = false;

            //make sure we have a valid ddates
            dateValue = Functions.cmm_date(dateValue);
            if (string.IsNullOrEmpty(dateValue))
            {
                return false;
            }

            //check the first date
            int dateDiff = Functions.cmm_dateDiff(startDate, dateValue, "d");
            if (dateDiff > 0)
            {
                return false;
            }

            //check the first date
            dateDiff = Functions.cmm_dateDiff(endDate, dateValue, "d");
            if (dateDiff < 0)
            {
                return false;
            }

            return true;

        }
        public static string DateAdd(string startDate, string timeFrame, int value)
        {
            DateTime testDate;


            try
            {
                testDate = Convert.ToDateTime(startDate);
                switch (timeFrame)
                {
                    case "day":
                    case "days":
                    case "d":
                        return cmm_date(testDate.AddDays(value));
                    case "years":
                    case "year":
                    case "y":
                        return cmm_date(testDate.AddYears(value));
                    case "months":
                    case "month":
                    case "m":
                        return cmm_date(testDate.AddMonths(value));
                    case "weeks":
                    case "week":
                    case "w":
                        return cmm_date(testDate.AddDays(value * 7));
                    case "hours":
                    case "hour":
                    case "h":
                        return testDate.AddHours(value).ToString();
                    case "sec":
                    case "secs":
                    case "s":
                    case "seconds":
                        return testDate.AddSeconds(value).ToString();
                    case "min":
                    case "mins":
                        return testDate.AddMinutes(value).ToString();

                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);

            }
            return startDate;

        }

        #endregion

        /*-----------------------------------------------------------------------------------------*/

        /*-----------------------------------------------------------------------------------------*/
        /* Website Functions
        /*-----------------------------------------------------------------------------------------*/
        #region
        public static string WebsiteConnect()
        {
            //******************************************************************************
            //this takes the place of the global variable and looks at the IIS
            //Configurtion settings to get the site path
            //******************************************************************************		
            string websitePath = "connect.criticalmassmedia.com/";

            //if we are in debug status then add the developer site
            if (DebugStatus())
            {
                string devWebsite = "dev.criticalmassmedia.com/";
                websitePath = devWebsite + websitePath;
            }

            websitePath = "https://" + websitePath;

            return websitePath;
        }
        public static string WebsitePortal()
        {
            //******************************************************************************
            //this takes the place of the global variable and looks at the IIS
            //Configurtion settings to get the site path
            //******************************************************************************		
            string websitePath = "portal.criticalmassmedia.com/";



            //if we are in debug status then add the developer site
            if (DebugStatus())
            {
                string devWebsite = "dev.criticalmassmedia.com/";
                websitePath = devWebsite + websitePath;
            }
            websitePath = "https://" + websitePath;

            return websitePath;
        }
        public static string WebsiteIntranet()
        {
            //******************************************************************************
            //this takes the place of the global variable and looks at the IIS
            //Configurtion settings to get the site path
            //******************************************************************************		
            string websitePath = "intranet.criticalmassmedia.com/";



            //if we are in debug status then add the developer site
            if (DebugStatus())
            {
                string devWebsite = "dev.criticalmassmedia.com/";
                websitePath = devWebsite + websitePath;
            }
            websitePath = "https://" + websitePath;

            return websitePath;
        }
        public static string WebsiteAPI()
        {
            //******************************************************************************
            //this takes the place of the global variable and looks at the IIS
            //Configurtion settings to get the site path
            //******************************************************************************		
            string websitePath = "api.criticalmassmedia.com/";



            //if we are in debug status then add the developer site
            if (DebugStatus())
            {
                string devWebsite = "dev.criticalmassmedia.com/";
                websitePath = devWebsite + websitePath;
            }
            websitePath = "http://" + websitePath;

            return websitePath;
        }

        public static string WebsiteSurveyResearchFM()
        {
            //******************************************************************************
            //this takes the place of the global variable and looks at the IIS
            //Configurtion settings to get the site path
            //******************************************************************************		
            string websitePath = "https://survey.research.fm/";


            //if we are in debug status then add the developer site
            if (DebugStatus())
            {
                websitePath = "https://dev-survey.research.fm/";
            }

            return websitePath;
        }
        public static string WebsiteBlogResearchFM()
        {
            //******************************************************************************
            //this takes the place of the global variable and looks at the IIS
            //Configurtion settings to get the site path
            //******************************************************************************		
            string websitePath = "https://blog.research.fm/";


            //if we are in debug status then add the developer site
            if (DebugStatus())
            {
                websitePath = "https://dev-blog.research.fm/";
            }

            return websitePath;
        }


        public static void MaintenanceRedirect()
        {
            string redirectPath = WebsiteRootLocation() + "maintenance.html";

            Redirect(redirectPath, false);
        }


        public static string ServerStats()
        {
            string serverStats = "";
            int webSiteID = 0;

            //get the web it
            try
            {
                webSiteID = Functions.cmm_cint(ConfigurationManager.AppSettings["WebsiteID"]);
            }
            catch
            {
                webSiteID = 0;
            }


            serverStats += "<br><strong>WebServer: </strong> ";
            try
            {
                serverStats += Functions.WebServer();
            }
            catch
            {
                serverStats += " Error!";
            }

            //blank line
            serverStats += "<hr>";

            serverStats += "<strong>WebsiteRootLocation (Web.Config): </strong> ";
            try
            {
                serverStats += cmm_cstr(ConfigurationManager.AppSettings["WebsiteRootLocation"]);
            }
            catch
            {
                serverStats += " Error!";
            }

            serverStats += "<br><strong>WebsiteRootLocation (Actual): </strong> ";
            try
            {
                if (webSiteID == 9) //research.fm
                {
                    serverStats += WebsiteSurveyResearchFM();
                }
                else
                {
                    serverStats += WebsiteRootLocation();
                }

            }
            catch
            {
                serverStats += " Error!";
            }

            //blank line
            serverStats += "<hr>";

            serverStats += "<strong>IP Address: </strong> ";
            try
            {
                serverStats += ServerVariable("remote_host");
            }
            catch
            {
                serverStats += " Error!";
            }

            //blank line
            serverStats += "<hr>";


            serverStats += "<strong>Debug Mode: </strong>";
            try
            {
                bool debugMode = DebugStatus();
                serverStats += Functions.CBoolToText(debugMode);
            }
            catch
            {
                serverStats += " Error!";
            }


            //blank line
            serverStats += "<hr>";

            serverStats += "<strong>Website ID: </strong> ";
            try
            {
                serverStats += cmm_cstr(ConfigurationManager.AppSettings["WebsiteID"]);
            }
            catch
            {
                serverStats += " Error!";
            }

            serverStats += "<br><strong>Website Name: </strong> ";
            try
            {
                CMM.AdminWebsite adminWebsite = new CMM.AdminWebsite(webSiteID);
                serverStats += adminWebsite.AdminWebsiteName;
            }
            catch
            {
                serverStats += " Error!";
            }




            return serverStats;

        }
        public static string WebServer()
        {

            try
            {
                return cmm_cstr(ConfigurationManager.AppSettings["WebServer"]);
            }
            catch (System.Exception excep)
            {

                Log log = new Log("Functions.WebsiteRootLocation", "????");
                log.AddNote("Error", excep.Message);
                log.sendEmail = true;
                log.ErrorLog();

            }
            return "";
        }
        public static string DION_DELETE_WebsiteRootPath(string folder)
        {
            return System.Web.Hosting.HostingEnvironment.MapPath("~/" + folder + "/");

        }

        public static int GetWebsiteID()
        {

            try
            {


                //get the website it
                int webSiteID = cmm_cint(ConfigurationManager.AppSettings["WebsiteID"]);
                return webSiteID;
            }
            catch
            {
                return 0;
            }

        }
        public static string WebsiteRootLocation()
        {
            //******************************************************************************
            //this takes the place of the global variable and looks at the IIS
            //Configurtion settings to get the site path
            //******************************************************************************		
            string finalWebsite = "";
            string websitePath = "";
            string devWebsite = "";
            string http = "https://"; //default
            int webSiteID = 0;  //3 RESEARCH.FM

            try
            {
                websitePath = cmm_cstr(ConfigurationManager.AppSettings["WebsiteRootLocation"]);

                if (string.IsNullOrEmpty(websitePath))
                {
                    websitePath = "connect.criticalmassmedia.com/";
                }

                //get the website it
                webSiteID = cmm_cint(ConfigurationManager.AppSettings["WebsiteID"]);

                //if we are in debug status then add the developer site
                if (DebugStatus())
                {
                    devWebsite = "dev.criticalmassmedia.com/";
                }

                if (webSiteID == 9)
                {
                    http = WebsiteSurveyResearchFM();
                    return http;
                }
                if (webSiteID == 8)
                {
                    http = WebsiteBlogResearchFM();
                    return http;
                }
            }
            catch (System.Exception excep)
            {

                Log log = new Log("Functions.WebsiteRootLocation", "????");
                log.AddNote("Error", excep.Message);
                log.sendEmail = true;
                log.ErrorLog();

            }


            //let's build it
            finalWebsite = http + devWebsite + websitePath;

            return finalWebsite;
        }

        public static bool DebugStatus()
        {
            //******************************************************************************
            //this will get the debug status (1-True) from the configuration manager
            //in IIS.
            //******************************************************************************		

            bool debugMode = false;
            string hostServer = "";

            try
            {
                hostServer = HttpContext.Current.Request.ServerVariables["HTTP_HOST"];
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                return debugMode;
            }

            if (Functions.FindStringLocation(hostServer, "dev.criticalmassmedia.com") >= 0)
            {
                debugMode = true;
            }
            if (Functions.FindStringLocation(hostServer, "dev-blog") >= 0)
            {
                debugMode = true;
            }

            if (Functions.FindStringLocation(hostServer, "dev-survey") >= 0)
            {
                debugMode = true;
            }

            return debugMode;
        }
        #endregion
        /*-----------------------------------------------------------------------------------------*/

        #endregion
        /*-----------------------------------------------------------------------------------------*/
        /*  END OF NEW FUNCTIONS */
        /*-----------------------------------------------------------------------------------------*/


        #region


        /**********************************************************************************/
        public static string WriteGreenClass(bool fieldValue)
        {
            string writeClass = "";

            if (fieldValue)
            {
                writeClass = "cmm_green";
            }
            return writeClass;

        }
        public static string WriteRedClass(bool fieldValue)
        {
            string writeClass = "";

            if (!fieldValue)
            {
                writeClass = "cmm_red";
            }
            return writeClass;

        }

        public static string WriteGreenRedClass(bool fieldValue)
        {
            string writeClass = "";

            if ((fieldValue))
            {
                writeClass = WriteGreenClass(fieldValue);
            }
            else
            {
                writeClass = WriteRedClass(fieldValue);
            }

            return writeClass;
        }
        /**********************************************************************************/

        public static string ClearPunctuation(string searchString)
        {
            searchString = new string(searchString.Where(c => char.IsLetterOrDigit(c) || char.IsWhiteSpace(c) || c == '-').ToArray());
            return searchString;

        }
        public static int MatrixColumnWidth(int numOptions, int totalResponseWidth = 600)
        {
            double columnWidth = 0;

            if (numOptions > 0)
            {
                columnWidth = totalResponseWidth / numOptions;
            }

            return cmm_cint(cmm_round(columnWidth));

        }
        public static DropDownData[] Combine(DropDownData[] firstList, DropDownData[] secondList)
        {
            DropDownData[] dropDownList = new DropDownData[firstList.Length + secondList.Length];
            int recordCounter = 0;

            if (firstList == null)
            {
                return secondList;
            }

            if (secondList == null)
            {
                return firstList;

            }


            for (int counter = 0; counter < firstList.Length; counter++)
            {
                dropDownList[recordCounter] = new DropDownData();
                dropDownList[recordCounter].DropDownValue = firstList[counter].DropDownValue.ToString();
                dropDownList[recordCounter].DropDownDescription = firstList[counter].DropDownDescription;
                recordCounter++;
            }

            for (int counter = 0; counter < secondList.Length; counter++)
            {
                dropDownList[recordCounter] = new DropDownData();
                dropDownList[recordCounter].DropDownValue = secondList[counter].DropDownValue.ToString();
                dropDownList[recordCounter].DropDownDescription = secondList[counter].DropDownDescription;
                recordCounter++;
            }


            return dropDownList;

        }
        public static string StripHTMLTags(string source)
        {
            char[] array = new char[source.Length];
            int arrayIndex = 0;
            bool inside = false;

            for (int i = 0; i < source.Length; i++)
            {
                char let = source[i];
                if (let == '<')
                {
                    inside = true;
                    continue;
                }
                if (let == '>')
                {
                    inside = false;
                    continue;
                }
                if (!inside)
                {
                    array[arrayIndex] = let;
                    arrayIndex++;
                }
            }
            return new string(array, 0, arrayIndex);
        }
        public static string LineToComma(string data)
        {
            string returnString = "";

            string[] records = Functions.Split(data, "line");

            for (int counter = 0; counter < records.Length; counter++)
            {
                string currentRecord = Functions.cmm_cstr(records[counter]);
                if (!string.IsNullOrEmpty(currentRecord))
                {
                    if (!string.IsNullOrEmpty(returnString))
                    {
                        returnString += ", ";
                    }

                    returnString += currentRecord;
                }
            }

            return returnString;
        }
        public static string RandomColor(int seedNumber = 0)
        {
            Random rnd = new Random();
            string hexOutput = "";

            seedNumber++;
            for (int counter = 0; counter < (seedNumber * 15); counter++)
            {
                hexOutput = String.Format("{0:X}", rnd.Next(0, 0xFFFFFF));
            }

            while (hexOutput.Length < 6)
                hexOutput = "0" + hexOutput;
            return "#" + hexOutput;
        }

        public static JSONMessage FTPSSL(string ftpServer, string ftpFileName, string localFileName, string login, string password)
        {
            string fullFTPPath = ftpServer + ftpFileName;
            JSONMessage message = new JSONMessage();

            FtpWebRequest request = (FtpWebRequest)WebRequest.Create(fullFTPPath);
            request.Credentials = new NetworkCredential(login, password);
            request.EnableSsl = true;
            request.Method = WebRequestMethods.Ftp.UploadFile;

            try
            {
                using (Stream fileStream = File.OpenRead(localFileName))
                using (Stream ftpStream = request.GetRequestStream())
                {
                    fileStream.CopyTo(ftpStream);
                }
            }
            catch (Exception ex)
            {
                message.success = false;
                message.message = "FTP Error: " + ex.Message;
            }


            return message;

        }

        public static JSONMessage FTP(string ftpServer, string ftpFileName, string localFileName, string login, string password)
        {
            string fullFTPPath = ftpServer + ftpFileName;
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
        public static string CleanCommas(string textValue)
        {
            string[] textList = Functions.Split(textValue);
            string newString = "";

            for (int counter = 0; counter < textList.Length; counter++)
            {
                string tempString = textList[counter];
                if (!string.IsNullOrEmpty(tempString))
                {
                    if (!string.IsNullOrEmpty(newString))
                    {
                        newString += ",";
                    }

                    newString += tempString;
                }
            }

            return newString;
        }
        public static bool IsRightText(string fullText, string searchText)
        {
            try
            {
                string fullTextRight = Functions.cmm_right(fullText, searchText.Length);

                if (Functions.LowerCase(fullTextRight) == Functions.LowerCase(searchText))
                {
                    return true;
                }

            }
            catch
            {
                return false;
            }

            return false;


        }


        public static string WriteDropDownList(CMM.DropDownData[] list, string defaultValue = "", string optionClass = "")
        {
            string optionList = "";

            if (list != null)
            {
                for (int counter = 0; counter < list.Length; counter++)
                {
                    CMM.DropDownData dropDownOption = list[counter];
                    string optionIDName = "";

                    if (string.IsNullOrEmpty(dropDownOption.DropDownIDName))
                    {
                        optionIDName = "option" + counter;
                    }
                    else
                    {
                        optionIDName = dropDownOption.DropDownIDName;
                    }

                    if ((!string.IsNullOrEmpty(defaultValue)) & (defaultValue != "0"))
                    {
                        optionList += "<option id=\"" + optionIDName + "\" class=\"" + optionClass + "\" value =\"" + list[counter].DropDownValue + "\"" + Functions.cmm_dropdown(list[counter].DropDownValue, defaultValue) + ">" + list[counter].DropDownDescription + "</option>";
                    }
                    else
                    {
                        if (list[counter].DefaultValue)
                        {
                            optionList += "<option id=\"" + optionIDName + "\"  class=\"" + optionClass + "\" value=\"" + list[counter].DropDownValue + "\"" + Functions.cmm_dropdown(1, 1) + ">" + list[counter].DropDownDescription + "</option>";
                        }
                        else
                        {
                            if (list[counter].disable)
                            {
                                optionList += "<option disabled id=\"" + optionIDName + "\" class=\"" + optionClass + "\" value=\"" + list[counter].DropDownValue + "\">" + list[counter].DropDownDescription + "</option>";

                            }
                            else
                            {
                                optionList += "<option id=\"" + optionIDName + "\" class=\"" + optionClass + "\" value=\"" + list[counter].DropDownValue + "\">" + list[counter].DropDownDescription + "</option>";
                            }

                        }
                    }

                }
            }


            return optionList;

        }
        public static string WriteOptionList(CMM.DropDownData[] list, string fieldName, string optionValues = "", string optionClass = "radio")
        {
            string optionList = "";

            if (list != null)
            {
                for (int counter = 0; counter < list.Length; counter++)
                {
                    bool isChecked = Functions.cmm_findStringArray(optionValues, list[counter].DropDownValue.ToString());

                    optionList += "<div class=\"form-check\">";
                    optionList += "<label>";
                    optionList += "<input type=\"" + optionClass + "\" name=\"" + fieldName + "\" value=\"" + list[counter].DropDownValue + "\" " + Checked(isChecked) + ">&nbsp;" + list[counter].DropDownDescription + " </label>";
                    optionList += "</div>";
                }
            }


            return optionList;

        }
        public static string VisibleState(string value1, string value2)
        {
            string returnText = "";

            if (!CMM.Functions.cmm_findValue(value1, value2))
            {
                returnText = " style=\"display: none;\"";
            }

            return returnText;
        }
        public static string cmm_javascript(string text, bool newLine = false)
        {
            if (!string.IsNullOrEmpty(text))
            {
                if (newLine)
                {
                    text = cmm_replace(text, "</br>", "\n");
                    text = cmm_replace(text, "<br/>", "\n");
                    text = cmm_replace(text, System.Environment.NewLine, "\n");
                }
                else
                {
                    text = cmm_replace(text, "</br>", "");
                    text = cmm_replace(text, "<br/>", "");
                    text = cmm_replace(text, System.Environment.NewLine, "");
                    text = cmm_replace(text, "'", " ");
                    text = cmm_replace(text, "\"", "");
                }

                text = cmm_replace(text, "\"", "'");
                text = cmm_replace(text, "\\", "/");

            }
            return text;
        }
        public static string cmm_json(string text, bool newLine = false)
        {
            if (!string.IsNullOrEmpty(text))
            {
                if (newLine)
                {
                    text = cmm_replace(text, "</br>", "\n");
                    text = cmm_replace(text, "<br/>", "\n");
                    text = cmm_replace(text, System.Environment.NewLine, "\n");
                }
                else
                {
                    text = cmm_replace(text, "</br>", "");
                    text = cmm_replace(text, "<br/>", "");
                    text = cmm_replace(text, System.Environment.NewLine, "");
                }


            }
            return text;
        }
        public static string cmm_cleanList(string list, string delimiter = ",")
        {
            //we want to rebuild the list to make sure we only have a list of values and
            //not blanks
            string[] tempList = Split(list, delimiter);
            string newList = "";
            string newValue = "";

            for (int counter = 0; counter < tempList.Length; counter++)
            {
                newValue = cmm_cstr(tempList[counter]);

                if (newValue != "")
                {
                    if (newList != "")
                    {
                        newList += delimiter;
                    }
                    newList += newValue;
                }
            }

            return newList;
        }
        public static string cmm_rotate(string rotateList, string delimiter = ",", int randomSeed = 0)
        {

            string returnList = "";
            string newList = cmm_cleanList(rotateList, delimiter);

            //now put the new list into a string array
            string[] arrList = Functions.Split(newList, delimiter);

            //create a random key
            Random _random = null;
            if (randomSeed == 0)
            {
                _random = new Random();
            }
            else
            {
                _random = new Random(randomSeed);
            }


            //create a list to store values
            List<KeyValuePair<int, string>> list = new List<KeyValuePair<int, string>>();

            //add list with a random number
            for (int counter = 0; counter < arrList.Length; counter++)
            {
                list.Add(new KeyValuePair<int, string>(_random.Next(), arrList[counter]));
            }

            // Sort the list by the random number
            var sorted = from item in list orderby item.Key select item;

            // Allocate new string array
            string[] finalResult = new string[arrList.Length];

            // Copy values to array
            int index = 0;
            foreach (KeyValuePair<int, string> pair in sorted)
            {
                finalResult[index] = pair.Value;
                index++;
            }

            //now loop through the new array and print out the results
            for (int counter = 0; counter < finalResult.Length; counter++)
            {
                if (finalResult[counter] != "")
                {
                    if (returnList != "")
                    {
                        returnList += delimiter;
                    }

                    returnList += finalResult[counter];
                }
            }

            // Return copied array
            return returnList;



        }
        public static void cmm_write(object tempText, bool showTime = false, bool toConsole = false)
        {
            //=================================================================================
            //This is just a simple function to write stuff to the screen
            //mainly for debug testing
            //=================================================================================

            string text = tempText.ToString();

            //if we aren't in debug status, then exit and 
            //and don't do anything else			
            if ((!DebugStatus()) & (!toConsole))
            {
                return;
            }
            string newString = "";

            //initialize the newString variables and add the HTML line break
            if (!toConsole)
            {
                newString = text + "<br />";
            }
            else
            {
                newString = text;
            }

            //if we want to show the time
            if (showTime)
            {
                if (toConsole)
                {
                    //add the time and a line break
                    newString += "; " + DateTime.Now.ToString();

                }
                else
                {
                    //add the time and a line break
                    newString += "; " + DateTime.Now.ToString() + "<br />";
                    newString += "----------------------<br />";

                }
            }

            //write out the new text to the web browser
            if (toConsole)
            {
                //keep this one
                Console.WriteLine(newString); //DO NOT REMOVE
            }
            else
            {
                System.Web.HttpContext.Current.Response.Write(newString);
            }
        }
        public static string cmm_defaultValue(object currentValue, object newValue, string defaultValue = "")
        {
            //=================================================================================
            //This function brings in a value.  If there isn't a value
            //then it will replace it with the new Value
            //=================================================================================			
            string returnValue = "";

            if (string.IsNullOrEmpty(defaultValue))
            {
                if (currentValue == null)
                {
                    returnValue = newValue.ToString();
                }
                else
                {
                    if (string.IsNullOrEmpty(currentValue.ToString()))
                    {
                        returnValue = newValue.ToString();
                    }
                    else
                    {
                        returnValue = currentValue.ToString();
                    }
                }
            }
            else
            {
                if (currentValue.ToString() == defaultValue)
                {
                    returnValue = newValue.ToString();
                }
                else
                {
                    returnValue = currentValue.ToString();
                }
            }

            return returnValue;
        }
        public static string cmm_cstr(object text)
        {
            //=================================================================================
            //This function just brings in an object.
            //It will add some blank to the end, trim it up and force it back as 
            //a string
            //=================================================================================
            string newText = text + "";

            newText = newText.Trim();
            return newText;
        }
        public static int cmm_cint(object text)
        {
            //=================================================================================
            //This will take an object and try and can convert it to a number (int)
            //if it can't it will send back a ZERO
            //=================================================================================
            string newText;
            newText = text + "";

            double numValue;
            bool parsed = double.TryParse(newText, out numValue);
            if (!parsed)
            {
                return 0;
            }
            else
            {
                numValue = cmm_round(numValue);
                int intValue;
                parsed = int.TryParse(numValue.ToString(), out intValue);
                if (!parsed)
                {
                    return 0;
                }
                else
                {
                    return intValue;
                }
            }
        }
        public static short cmm_short(object text)
        {
            //=================================================================================
            //This will take an object and try and can convert it to a number (int)
            //if it can't it will send back a ZERO
            //=================================================================================
            string newText;
            newText = text + "";

            double numValue;
            bool parsed = double.TryParse(newText, out numValue);
            if (!parsed)
            {
                return 0;
            }
            else
            {
                numValue = cmm_round(numValue);
                short shortValue;
                parsed = short.TryParse(numValue.ToString(), out shortValue);
                if (!parsed)
                {
                    return 0;
                }
                else
                {
                    return shortValue;
                }
            }
        }
        public static long cmm_clng(object text)
        {
            //=================================================================================
            //This will take an object and try and can convert it to a number (long)
            //if it can't it will send back a ZERO
            //=================================================================================
            string newText;
            newText = text + "";

            long numValue;
            bool parsed = Int64.TryParse(newText, out numValue);
            if (!parsed)
            {
                numValue = 0;
            }

            return numValue;
        }
        public static double cmm_csng(object text)
        {
            //=================================================================================
            //This will take an object and try and can convert it to a number (double)
            //if it can't it will send back a ZERO
            //=================================================================================
            string newText;
            newText = text + "";

            double numValue;
            bool parsed = double.TryParse(newText, out numValue);
            if (!parsed)
            {
                numValue = 0;
            }

            return numValue;
        }
        public static bool cmm_cbool(object text)
        {
            //=================================================================================
            //This will bring in an object and try and convert it to a boolean value
            //
            //=================================================================================

            //first will make sure it's a STRING object
            string newText = cmm_cstr(text);

            //we will check the lower case
            switch (newText.ToLower())
            {
                case "true":
                case "1":
                case "-1":
                case "yes":
                case "2":
                    return true;
                default:
                    return false;
            }
        }
        public static string cmm_text(object text)
        {
            //=================================================================================
            //This will bring in a text object, convert it to a text
            //and then create line feeds
            //=================================================================================
            string newText = cmm_cstr(text);
            char tempChar9 = (char)9;
            char tempChar10 = (char)10;
            char tempChar11 = (char)11;
            char tempChar12 = (char)12;

            newText = cmm_replace(newText, tempChar9.ToString(), "<br/>");
            newText = cmm_replace(newText, tempChar10.ToString(), "<br/>");
            newText = cmm_replace(newText, tempChar11.ToString(), "<br/>");
            newText = cmm_replace(newText, tempChar12.ToString(), "<br/>");
            newText = cmm_replace(newText, "<br>", "<br/>");
            newText = cmm_replace(newText, "<BR>", "<br/>");

            newText = HTMLDecode(newText);

            return newText;
        }
        public static string cmm_text_csv(object text)
        {
            //=================================================================================
            //This will bring in a text object, convert it to a text
            //and then create line feeds
            //=================================================================================
            string newText = cmm_cstr(text);
            char tempChar34 = (char)34;
            char tempChar160 = (char)160;
            char tempChar226 = (char)226; //’


            newText = cmm_replace(newText, "<br/>", "|");
            newText = cmm_replace(newText, "<br>", "|");
            newText = cmm_replace(newText, tempChar34.ToString(), "'");
            newText = cmm_replace(newText, tempChar160.ToString(), " ");
            newText = cmm_replace(newText, tempChar226.ToString(), "'");
            newText = cmm_replace(newText, "’", "'");
            // Convert a string to utf-8 bytes.

            byte[] utf8Bytes = System.Text.Encoding.UTF8.GetBytes(newText);


            // Convert utf-8 bytes to a string.
            newText = System.Text.Encoding.UTF8.GetString(utf8Bytes);



            return newText;
        }
        public static string cmm_text_excel(object text)
        {
            //=================================================================================
            //This will bring in a text object, convert it to a text
            //and then create line feeds
            //=================================================================================
            string newText = cmm_cstr(text);

            //get rid of bullets
            newText = cmm_replace(newText, "<ul>", "");
            newText = cmm_replace(newText, "</ul>", "");
            newText = cmm_replace(newText, "</li>", "");
            newText = cmm_replace(newText, "<li>", "<br>");

            newText = cmm_replace(newText, "&lsquo;", "'");


            newText = cmm_replace(newText, "<br/>", "\n");
            newText = cmm_replace(newText, "<br>", "\n");
            newText = cmm_replace(newText, "<br />", "\n");
            newText = cmm_replace(newText, "\r\n", "\n");
            newText = cmm_replace(newText, "\r", "\n");
            newText = cmm_replace(newText, "\t", " "); //trab
            newText = cmm_replace(newText, "\\n", "\n"); //trab

            //     newText = cmm_replace(newText, "\n", "\r\n");




            return newText;
        }
        public static string cmm_text_moderator_notes(object text)
        {
            //=================================================================================
            //This will bring in a text object, convert it to a text
            //and then create line feeds
            //=================================================================================
            string newText = cmm_cstr(text);

            newText = cmm_replace(newText, "<br/>", " ");
            newText = cmm_replace(newText, "<br>", " ");
            newText = cmm_replace(newText, "<br />", " ");

            return newText;
        }
        public static string cmm_mid(object text, int start, int length)
        {
            //=================================================================================
            //This will return the MID (lenght) starting at "start" characters of a string
            //=================================================================================
            string newText = cmm_cstr(text);
            newText = cmm_right(newText, newText.Length - start + 1);
            newText = cmm_left(newText, length);

            return newText;
        }
        public static string cmm_left(object text, int length)
        {
            //=================================================================================
            //This will return the LEFT (length) characters of a string
            //=================================================================================
            string newText = text.ToString(); // cmm_cstr(text);
            newText = cmm_cstr(newText);


            return newText.Substring(0, Math.Min(newText.Length, length));
        }
        public static string cmm_left(object text, int length, bool trimText)
        {
            //=================================================================================
            //This will return the LEFT (length) characters of a string
            //=================================================================================
            string newText = text.ToString(); // cmm_cstr(text);

            if (trimText)
            {
                newText = cmm_cstr(newText);
            }

            return newText.Substring(0, Math.Min(newText.Length, length));
        }
        public static string cmm_right(object text, int length, bool trimText = true)
        {
            //=================================================================================
            //This will return the RIGHT (length) characters of a string
            //=================================================================================
            string newText = text.ToString();
            if (trimText)
            {
                newText = cmm_cstr(newText);
            }

            if (length >= 0)
            {
                if (newText.Length >= length)
                {
                    return newText.Substring(newText.Length - length, length);
                }
                else
                {
                    return newText;
                }
            }

            return newText;
        }
    

public static bool cmm_stringExists(string mainString, string findString)
{
    if (!string.IsNullOrEmpty(mainString))
    {
        return mainString.Contains(findString);
    }
    else
    {
        return false;
    }


}
public static void SendErrorMessage(string function, string errorMessage, string otherMessage = "")
{        
    Log log = new Log(function, Functions.WebsiteRootLocation());
    log.AddNote("Error", errorMessage);
    log.AddNote("Other Information", otherMessage);
    log.sendEmail = true;
    log.ErrorLog();

}
public static bool cmm_isNumeric(string text)
{
    //=================================================================================
    //This will bring in an object, convert it to text, and then it will
    //check to see if it can be converted to any kind of number (double)
    //=================================================================================
    string newText = cmm_cstr(text);
    double result;
    bool valid;

    valid = double.TryParse(newText, out result);
    return valid;
}
public static bool IsInteger(string text)
{
    //=================================================================================
    //This will bring in an object, convert it to text, and then it will
    //check to see if it can be converted to any kind of number (double)
    //=================================================================================
    string newText = cmm_cstr(text);
    int result;
    bool valid;

    valid = int.TryParse(newText, out result);
    return valid;
}
public static string cmm_language(object language)
{

    switch (Functions.cmm_cint(language))
    {
        case 3:
            return "English and Spanish";
        case 1:
            return "English";
        case 2:
            return "Spanish";
        default:
            return "Unknown";                    
    }
}
public static string MediaType(object mediaType)
{
    switch (Functions.cmm_cint(mediaType))
    {
        case 1:
            return "Audio";
        case 2:
            return "Video";
        case 3:
            return "Image";
        default:
            return "Unknown";
    }
}
public static string cmm_leadingZeros(object text, int totalLength)
{
    //******************************************************************************
    //this function will bring in some text and it will add ZEROS
    //to the front of it to make the total length equal to totalLength
    //******************************************************************************		
    string newText = cmm_cstr(text);
    int textLength = newText.Length;
    int counter = 0;

    for (counter = (textLength + 1); counter <= totalLength; counter++) 
    {
        newText = "0" + newText;
    }


    return newText;

}
public static string cmm_leadingSpaces(object text, int totalLength)
{
    //******************************************************************************
    //this function will bring in some text and it will add SPACES
    //to the front of it to make the total length equal to totalLength
    //******************************************************************************		
    string newText = cmm_cstr(text);
    int textLength = newText.Length;
    int counter = 0;

    for (counter = (textLength + 1); counter <= totalLength; counter++)
    {
        newText = " " + newText;
    }


    return newText;
}
public static string cmm_trailingSpaces(object text, int totalLength)
{
    //******************************************************************************
    //this function will bring in some text and it will add SPACES
    //to the front of it to make the total length equal to totalLength
    //******************************************************************************		
    string newText = cmm_cstr(text);
    int textLength = newText.Length;
    int counter = 0;

    for (counter = (textLength + 1); counter <= totalLength; counter++)
    {
        newText += " ";
    }


    return newText;
}
public static string cmm_leftJustify(object text, int totalLength)
{ 
    string newText = cmm_cstr(text);
    int stringLength = newText.Length;

    for (int counter = (stringLength + 1); counter <= totalLength; counter++)
    {
        newText = string.Concat(newText," ");
    }

    return newText;

}
public static string AddNote(string initialValue, string note)
{
    initialValue += System.Environment.NewLine + "--------" + System.Environment.NewLine + note + System.Environment.NewLine + "By: " + CurrentUser() + " @ " + DateTime.Now.ToString();
    return initialValue;

}
public static string HookScale(object value)
{
    string newValue = cmm_cstr(value);

    switch (newValue)
    {
        case "1":
            return "UNF";
        case "2":
            return "NEG";
        case "3":
            return "DDL";
        case "4":
            return "NOP";
        case "5":
            return "LIK";
        case "6":
            return "FAV";
        case "7":
            return "POP";
        case "8":
            return "PTL";
        default:
            return "N/A";
    }
}
public static string cmm_phone(object phone, string delimeter = "-", bool showParentheses = false)
{
    //******************************************************************************
    //this will bring in a phone and try to convert it to a phone format
    //******************************************************************************		
    string newPhone = cmm_cstr(phone);
    string updatedPhone = "";

    //let's clean out any thing we can think of
    newPhone = cmm_replace(newPhone, "-", "");
    newPhone = cmm_replace(newPhone, "(", "");
    newPhone = cmm_replace(newPhone, ")", "");
    newPhone = cmm_replace(newPhone, ".", "");
    newPhone = cmm_replace(newPhone, "[", "");
    newPhone = cmm_replace(newPhone, "]", "");

    //if we have a 10 digiti number
    try
    {
        if (newPhone.Length == 10)
        {
            if (showParentheses)
            {
                updatedPhone = "(" + cmm_left(newPhone,3) + ")&nbsp;" + cmm_mid(newPhone, 4, 3) + delimeter + cmm_right(newPhone, 4);
                return updatedPhone;
            }
            else
            {
                updatedPhone = cmm_left(newPhone,3) + delimeter + cmm_mid(newPhone, 4, 3) + delimeter + cmm_right(newPhone, 4);
                return updatedPhone;			
            }
        }
        else
        {
            return "N/A";	
        }
    }
    catch
    {
        //do nothing				
    }

    return "Error!";
}               
public static string RandomCode(int length, int seed = 0)
{
    string returnCode = "";

    for (int counter = seed; counter < (length + seed); counter++)
    {
        returnCode += RandomAsciiValue(counter);
    }
    return returnCode;
}
public static string AgeGroup(int ageGroup, int range = 5)
{
    int numGroups = Functions.cmm_cint(Functions.cmm_round(Functions.cmm_divide(100, range)));

    int startAge = ageGroup;
    int endAge = ageGroup + range - 1;

    if (startAge == endAge)
    {
        return startAge.ToString();
    }
    else
    {
        return startAge.ToString() + "-" + endAge.ToString();
    }

}
public static string[] RemoveDuplicates(string[] theList)
{
    string returnList = RemoveDuplicates("", theList);

    return Functions.Split(returnList);
}
public static string RemoveDuplicates(string commaList = "", string[] newList = null)           
{

    if (newList == null)
    {
        newList = Functions.Split(commaList);
    }

    string returnList = "";

    // List with duplicate elements.
    List<string> list = new List<string>();
    for (int counter = 0; counter < newList.Length; counter++)
    {
        list.Add(Functions.cmm_cstr(newList[counter]));
    }


    // Get distinct elements and convert into a list again.
    List<string> distinct = list.Distinct().ToList();

    foreach (string value in distinct)
    {
        if (!string.IsNullOrEmpty(returnList))
        {
            returnList += ",";
        }
        returnList += value;
    }

    return returnList;
}

public static string RemoveDuplicatesSemiColon(string semiColonList = "")
{
    string[] newList = Functions.Split(semiColonList, ";");

    string returnList = "";

    // List with duplicate elements.
    List<string> list = new List<string>();
    for (int counter = 0; counter < newList.Length; counter++)
    {
        list.Add(Functions.cmm_cstr(newList[counter]));
    }


    // Get distinct elements and convert into a list again.
    List<string> distinct = list.Distinct().ToList();

    foreach (string value in distinct)
    {
        if (!string.IsNullOrEmpty(returnList))
        {
            returnList += ";";
        }
        returnList += value;
    }

    return returnList;
}

//++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++
// COLOR OPTIONS
//++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++
#region
public static string LightenColor(string hexValue)
{
    float correctionFactor = .50f;
    hexValue = Functions.cmm_replace(hexValue, "#", "");
    int decValue = Convert.ToInt32(hexValue, 16);
    Color color = Color.FromArgb(decValue);
    float red = (float)color.R;
    float green = (float)color.G;
    float blue = (float)color.B;

    if (correctionFactor < 0)
    {
        correctionFactor = 1 + correctionFactor;
        red *= correctionFactor;
        green *= correctionFactor;
        blue *= correctionFactor;
    }
    else
    {
        red = (255 - red) * correctionFactor + red;
        green = (255 - green) * correctionFactor + green;
        blue = (255 - blue) * correctionFactor + blue;
    }

    Color finalColor = Color.FromArgb(color.A, (int)red, (int)green, (int)blue);
    string colorHex = ColorTranslator.ToHtml(finalColor);

    return colorHex;
}
public static int GetRedColorFromHex(string hexValue)
{
    hexValue = Functions.cmm_replace(hexValue, "#", "");
    int decValue = Convert.ToInt32(hexValue, 16);
    Color color = Color.FromArgb(decValue);
    int redColor = (int)color.R;

    return redColor;

}
public static int GetGreenColorFromHex(string hexValue)
{
    hexValue = Functions.cmm_replace(hexValue, "#", "");
    int decValue = Convert.ToInt32(hexValue, 16);
    Color color = Color.FromArgb(decValue);
    int greenColor = (int)color.G;
    float blue = (float)color.B;

    return greenColor;

}
public static int GetBlueColorFromHex(string hexValue)
{
    hexValue = Functions.cmm_replace(hexValue, "#", "");
    int decValue = Convert.ToInt32(hexValue, 16);
    Color color = Color.FromArgb(decValue);
    int blueColor = (int)color.B;

    return blueColor;

}
#endregion
//++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++	
public static string PassFail(object value)
{
    int tempValue = Functions.cmm_cint(value);

    switch (tempValue)
    {
        case 1:
            return "Pass";
        case 2:
            return "Fail";
        default:
            return "N/A";
    }
}
public static int cmm_arraycount(string stringArray,string delimiter = ",")
{
    //++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++	
    //This will bring in a string it will runthe SPLIT function
    //and return the number of records
    //++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++	
    string[] data = Split(stringArray, delimiter);
    int numRecords = data.Length;

    return numRecords;
}
public static string cmm_number(object number, int decimals = 0)
{
    string newNumber = cmm_cstr(number);
    string returnNumber = "";

    //if the value isn't a number, then
    //just return what came in
    if (cmm_isNumeric(newNumber) == false)
    {
        return newNumber;
    }

    double number2 = cmm_csng(newNumber);

    switch (decimals)
    {
        case 0:
            returnNumber = string.Format("{0:#,###0}", number2);
            return returnNumber;
        case 1:
            returnNumber = Convert.ToDecimal(number2).ToString("#,##0.0");
            return returnNumber;
        case 3:
            returnNumber = Convert.ToDecimal(number2).ToString("#,##0.000");
            return returnNumber;
        default:
            returnNumber = Convert.ToDecimal(number2).ToString("#,##0.00");
            return returnNumber;
    }
}
public static string CleanArtistTitle(string hookFile)
{
    hookFile = Functions.cmm_replace(hookFile, "\\", "\\^5c");
    hookFile = Functions.cmm_replace(hookFile, "error", "errror");
    hookFile = Functions.cmm_replace(hookFile, "ERROR", "ERRROR");
    hookFile = Functions.cmm_replace(hookFile, "'", "");
    //hookFile = Functions.cmm_replace(hookFile, chr(146), "");

    return hookFile;
}
public static string cmm_money(object number, int decimals = 0)
{
    //++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++	
    // This function brings in an object and checks to see if it is a number.
    // and returns the value as Currency
    // DJR - 06.15.07
    //++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++	
    string newNumber = cmm_cstr(number);
    string returnNumber = "";

    if (cmm_isNumeric(newNumber) == false)
    {
        return newNumber;
    }

    returnNumber = cmm_number(newNumber, decimals);

    returnNumber = "$" + returnNumber;

    return returnNumber;

}
public static string cmm_percentage(object number, int decimals = 0)
{
    //++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++	
    // This function brings in an object and checks to see if it is a number.
    // and returns the value as Currency
    // DJR - 06.15.07
    //++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++	
    string newNumber = cmm_cstr(number);
    string returnNumber = "";
    double dblNumber = 0;

    if (!cmm_isNumeric(newNumber))
    {
        return newNumber;
    }

    if (newNumber == "-999")
    {
        return "N/A";
    }

    dblNumber = cmm_csng(newNumber);
    returnNumber = String.Format("{0:P" + decimals + "}", dblNumber);

    return returnNumber;

}
public static string writeData(object data, bool includeComma = false)
{
    System.Text.StringBuilder sb = new System.Text.StringBuilder();

    string dataString = cmm_cstr(data);

    dataString = cmm_text(dataString);
    dataString = cmm_text_csv(dataString);

    sb.Append("\"");
    sb.Append(dataString);
    sb.Append("\"");

    if (includeComma)
    {
        sb.Append(",");
    }

    return sb.ToString();

}      
public static bool cmm_findValue(object _value1, object _value2)
{
    //=================================================================================
    //This will bring in two strings and see fi the second one is
    //is in the first one
    //=================================================================================
    string _string1 = _value1.ToString();
    string _string2 = _value2.ToString();

    _string1 = LowerCase(cmm_cstr(_string1));
    _string2 = LowerCase(cmm_cstr(_string2));

    string[] _arrString1 = Split(_string1,",");
    string[] _arrString2 = Split(_string2,",");


    foreach(string s1 in _arrString1)
    {
        foreach (string s2 in _arrString2)
        {
            if (Functions.cmm_cstr(s1) == Functions.cmm_cstr(s2))
            {
                return  true;
            }
        }
    }

    return false;;
}
public static string ExtractStringData(string[] stringData)
{
    string finalData = "";

    for (int counter = 0; counter < stringData.Length; counter++)
    {
        string data = stringData[counter];

        if (!string.IsNullOrEmpty(finalData))
        {
            finalData += ",";
        }
        finalData += data;
    }

    return finalData;
}
public static string[] CombineData(string[] masterData, string[] addData)
{
    string masterString = ExtractStringData(masterData);

    for (int counter = 0; counter < addData.Length; counter++)
    {
        string tempData = addData[counter];


        if (!string.IsNullOrEmpty(tempData))
        {
            if (!cmm_findStringArray(masterString, tempData))
            {

                if (!string.IsNullOrEmpty(masterString))
                {
                    masterString += ",";
                }

                masterString += tempData;
            }

        }
    }

    return Functions.Split(masterString);
}
public static string CombineData(string masterData, string addData)
{
    string[] arrAddData = Split(addData, ",");

    for (int counter = 0; counter < arrAddData.Length; counter++)
    {
        string tempData = arrAddData[counter];


        if (!string.IsNullOrEmpty(tempData))
        {
            if (!cmm_findStringArray (masterData, tempData))
            {

                if (!string.IsNullOrEmpty(masterData))
                {
                    masterData += ",";
                }

                masterData += tempData;
            }

        }



    }
    return masterData;

}
public static bool cmm_matchAll(string sData1, string sData2)
{
    //This will check to see if ALL items in one match all the ones in the other

    bool exactMatch = true;
    bool tempExists = false;
    string[] arrData1 = Split(sData1, ",");
    string[] arrData2 = Split(sData2, ",");

    //first if we don't have the same amount records
    //then we don't have a match
    if (arrData1.Length != arrData2.Length)
    {
        return false;
    }


    for (int counter1 = 0; counter1 < arrData1.Length; counter1++)
    {
        //we want to initialize each time
        tempExists = false;
        for (int counter2 = 0; counter2 < arrData2.Length; counter2++)
        {
            //if we found the a record, then tag this loop through as good
            if (LowerCase(arrData1[counter1]) == LowerCase(arrData2[counter2]))
            {
                tempExists = true;
            }
            if (tempExists)
            {
                break; //break out of loop
            }
        }
        //if we come out of the nCounter2 loop and didn't find a match
        //then the two aren't the same,
        if (tempExists == false)
        {
            exactMatch = false;
            break; // TODO: might not be correct. Was : Exit For
        }
    }

    return exactMatch;

}
public static int FindStringLocation(int startLocation, string searchString, string findString)
{
    //lowercase
    searchString = Functions.LowerCase(searchString);
    findString = Functions.LowerCase(findString);

    int foundLocation = -1;

    try
    {
        foundLocation = searchString.IndexOf(findString, startLocation);
    }
    catch
    {
        foundLocation = -1;
    }
    return foundLocation;

}
public static int FindStringLocation(string searchString, string findString, bool goBackwards = false)
{

    if (!goBackwards)
    {
        return searchString.IndexOf(findString);
    }
    else
    {
        char[] arr = searchString.ToCharArray();
        Array.Reverse(arr);
        string reverseString = new string(arr);

        //this will find the location, in reverse
        int reverseLocation = reverseString.IndexOf(findString);
        int location = reverseString.Length - reverseLocation;
        return location;
    }
}

        public static int FindStringLocationStartFromBack(string searchString, string findString)
        {


            char[] arr = searchString.ToCharArray();
            Array.Reverse(arr);
            string reverseSearchString = new string(arr);

            char[] arrFindString = findString.ToCharArray();
            Array.Reverse(arrFindString);
            string reverseFindString = new string(arrFindString);

            //this will find the location, in reverse
            int reverseLocation = reverseSearchString.IndexOf(reverseFindString);
            int location = reverseSearchString.Length - reverseLocation;
            return location;
        
        }

        public static bool cmm_findStringArray(string stringArray, string string2)
{
    //=================================================================================
    //This will bring a list of options in the first string and then 
    //see if the option in the second string exists in the first string
    //=================================================================================

    string newString = cmm_cstr(stringArray);
    string[] arrString = Split(newString);

    foreach(string s in arrString)
    {
        if (cmm_findValue(s, string2))
        {
            return true;
        }
    }

    return false;
}
public static string cmm_readFile(string filePath)
{
    string returnText = "";

    try
    {
        // Create an instance of StreamReader to read from a file. 
        // The using statement also closes the StreamReader. 
        using (StreamReader sr = new StreamReader(filePath))
        {
            string line;
            // Read and display lines from the file until the end of  
            // the file is reached. 
            while ((line = sr.ReadLine()) != null)
            {
                returnText = returnText + System.Environment.NewLine + line;
            }
        }
    }

    catch (Exception ex)
    {

        Log log = new Log("cmm_readFile", Functions.WebsiteRootLocation());
        log.AddNote("Path", filePath);
        log.AddNote("Error", ex.Message);
        log.sendEmail = true;
        log.ErrorLog();

    }

    return returnText;

}
public static int cmm_readFileLineCount(string filePath)
{
    int numLines = 0;

    try
    {
        // Create an instance of StreamReader to read from a file. 
        // The using statement also closes the StreamReader. 
        using (StreamReader sr = new StreamReader(filePath))
        {
            string line;
            // Read and display lines from the file until the end of  
            // the file is reached. 
            while ((line = sr.ReadLine()) != null)
            {
                numLines++;
            }
        }
    }

    catch (Exception ex)
    {

        Log log = new Log("cmm_readFileLineCount", Functions.WebsiteRootLocation());
        log.AddNote("Path", filePath);
        log.AddNote("Error", ex.Message);
        log.sendEmail = true;
        log.ErrorLog();

    }


    return numLines;

}
public static string GetEmailHTML(string folderName, string htmlFile)
{
    //This function looks for a file that simply has TEXT (not a template)
    //that can be quickly edited.  This TEXT will then be insereted into the
    //proper TEMPLATE

    string templateFullPath = "";
    string htmlText = "";

    //if we don't have a file, then we can't do anything else, so move on	
    if (string.IsNullOrEmpty(htmlFile)) 
    {
        return "";
    }


    //build the FULL Path of the email html to use
    templateFullPath = Globals.EmailTemplatePath() + folderName + "\\" + htmlFile;

    try 
    {
        // Create an instance of StreamReader to read from a file. 
        // The using statement also closes the StreamReader. 
        using (StreamReader sr = new StreamReader(templateFullPath))
        {
            string line;
            // Read and display lines from the file until the end of  
            // the file is reached. 
            while ((line = sr.ReadLine()) != null)
            {
                htmlText += line;
            }
        }
    }

    catch (Exception ex)
    {

        Log log = new Log("cmm_getHTML", Functions.WebsiteRootLocation());
        log.AddNote("Path", templateFullPath);
        log.AddNote("Error", ex.Message);
        log.sendEmail = true;
        log.ErrorLog();

    }

    return htmlText;
}
public static string cmm_getHTML(string folderName, string htmlFile)
{
    //This function looks for a file that simply has TEXT (not a template)
    //that can be quickly edited.  This TEXT will then be insereted into the
    //proper TEMPLATE

    string templateFullPath = "";
    string htmlText = "";

    //if we don't have a file, then we can't do anything else, so move on	
    if (string.IsNullOrEmpty(htmlFile))
    {
        return "";
    }


    //build the FULL Path of the email html to use
    templateFullPath = Globals.EmailTemplatePath() + folderName + "\\" + htmlFile;

    try
    {
        // Create an instance of StreamReader to read from a file. 
        // The using statement also closes the StreamReader. 
        using (StreamReader sr = new StreamReader(templateFullPath))
        {
            string line;
            // Read and display lines from the file until the end of  
            // the file is reached. 
            while ((line = sr.ReadLine()) != null)
            {
                htmlText += line;
            }
        }
    }

    catch (Exception ex)
    {

        Log log = new Log("cmm_getHTML", Functions.WebsiteRootLocation());
        log.AddNote("Path", templateFullPath);
        log.AddNote("Error", ex.Message);
        log.sendEmail = true;
        log.ErrorLog();

    }

    return htmlText;
}
public static string ReadTextFile(string filePath)
{
    string returnText = "";

    //if we don't have a file, then we can't do anything else, so move on	
    if (string.IsNullOrEmpty(filePath))
    {
        return "";
    }

    try
    {
        // Create an instance of StreamReader to read from a file. 
        // The using statement also closes the StreamReader. 
        using (StreamReader sr = new StreamReader(filePath))
        {
            string line;
            // Read and display lines from the file until the end of  
            // the file is reached. 
            while ((line = sr.ReadLine()) != null)
            {
                returnText += line;
            }
        }
    }

    catch (Exception ex)
    {

        Log log = new Log("ReadTextFile", Functions.WebsiteRootLocation());
        log.AddNote("Path", returnText);
        log.AddNote("Error", ex.Message);
        log.sendEmail = true;
        log.ErrorLog();

    }

    return returnText;
}        
public static void WriteTextFile(string fullFilePath, string text)
{           
    System.IO.File.WriteAllText(fullFilePath, text);
}
public static void ReadTextFile(string filePath, StreamWriter writer)
{
    string returnText = "";

    //if we don't have a file, then we can't do anything else, so move on	
    if (string.IsNullOrEmpty(filePath))
    {
        return;
    }

    try
    {
        // Create an instance of StreamReader to read from a file. 
        // The using statement also closes the StreamReader. 
        using (StreamReader sr = new StreamReader(filePath))
        {
            string line;
            // Read and display lines from the file until the end of  
            // the file is reached. 
            while ((line = sr.ReadLine()) != null)
            {
                writer.WriteLine(line);
            }
        }
    }

    catch (Exception ex)
    {

        Log log = new Log("ReadTextFile", Functions.WebsiteRootLocation());
        log.AddNote("Path", returnText);
        log.AddNote("Error", ex.Message);
        log.sendEmail = true;
        log.ErrorLog();

    }

}
public static string GetWebPage(string webPage)
{
    WebClient client = new WebClient();
    string content = client.DownloadString(webPage);

    return content;
}
public static bool FindCharacter(string searchText, string characterList)
{
    string[] charArray = Functions.Split(characterList);

    for (int counter = 0; counter < charArray.Length; counter++)
    {
        string temp = Functions.cmm_cstr(charArray[counter]);

        if (FindStringLocation(searchText,temp) >= 0)
        {
            return true;
        }
    }

    return false;
}
public static JSONMessage validateEmail(string email, int language = 1)
{
    JSONMessage message = new JSONMessage() ;
    //'let's clean it up and make it lowercase
    email = LowerCase(email);

    if (string.IsNullOrEmpty(email))
    {
        message.success = false;
        message.message = Messages.GetMessage(10, language); //msg: Need to enter an email address
        return message;
    }

    if (!ValidEmailFormat(email))
    {
        message.success = false;
        message.message = Messages.GetMessage(10, language); //msg: Email isn't in the proper format
        return message;
    }
    message.success = true;
    message.message = email;
    return message;
}
public static bool ValidEmailFormat(string email)
{
    if (string.IsNullOrEmpty(email))
    {
        return false;
    }


    if ((email.IndexOf("@") <= 0) || (email.IndexOf(".") <= 0) || (email.Length < 7))
    {
        return false;
    }

    return true;
}
public static JSONMessage validatePhone(string phone, int language = 1)
{
    JSONMessage message = new JSONMessage();
    if (!ValidPhoneFormat(phone))
    {
        message.success = false;
        message.message = Messages.GetMessage(11, language); //msg: Please enter a valid phone
        return message;
    }

    message.success = true;
    message.message = phone;
    return message;
}
public static bool ValidPhoneFormat(string number)
{
    //clean up the number
    number = clean_phone(number);

    if (number.Length != 10)
    {
        return false;
    }

    if (cmm_isNumeric(number) == false)
    {
        return false;
    }
    return true;
}
public static bool ValidZipFormat(string number)
{
    if (number.Length != 5)
    {
        return false;
    }

    if (cmm_isNumeric(number) == false)
    {
        return false;
    }
    return true;
}
public static string ClusterRenumberType(int renumberType)
{
    switch (renumberType)
    {
        case 0:
            return "None";
        case 1:
            return "Alpha (A-Z)";
        case 2:
            return "Numeric";
        default:
            return "N/A";
    }
}
public static JSONMessage validateZip(string zip, int language = 1)
{
    JSONMessage message = new JSONMessage();
    if (zip.Length != 5)
    {
        message.success = false;
        message.message = Messages.GetMessage(9, language);
        return message;
    }

    if (cmm_isNumeric(zip) == false)
    {
        message.success = false;
        message.message = Messages.GetMessage(9, language);
        return message;
    }

    message.success = true;
    message.message = zip;
    return message;
}
public static string RandomVerbatim(string type, int lowLength = 1, int highLength = 10)
{
    string returnValue = "";

    switch (type)
    {
        case "email":
            int emailLength = RandomNumber(5, 20,1);
            string emailName = RandomCode(emailLength);
            returnValue = Functions.LowerCase(emailName + "@.com");
            break;
        case "zip":
            for (int counter = 0; counter < 5; counter++)
            {
                returnValue += Functions.cmm_cstr(RandomNumber(0, 9, counter));
            }
            break;
        case "phone":
            for (int counter = 0; counter < 10; counter++)
            {
                returnValue += Functions.cmm_cstr(RandomNumber(0, 9, counter));
            }
            break;
        case "number":
            returnValue = Functions.cmm_cstr(RandomNumber(lowLength, highLength, 1));
            break;
        default:
            //text
            int textLength = RandomNumber(lowLength, highLength, 1);
            returnValue = RandomCode(textLength);
            break;
    }

    return returnValue;
}
public static int RandomNumber(int maxNumber, int ranCount)
{
    // This function simply sets the RANDOMIZE seed, and then
    // creates a number between 1 and the value sent in
    // DJR - 7.26.06
    ///\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\

    int ranNumber = 0;
    int seed = DateTime.Now.Millisecond;

    Random randObj = new Random(seed);

    for (int counter = 0; counter <= ranCount; counter++ )
    {
        ranNumber = randObj.Next(0, maxNumber);
    }

    //Randomize the number, and adjust it to get betwwen 1 and Number
    return ranNumber + 1;
}
public static int RandomNumber(int minNumber, int maxNumber, int ranCount)
{
    // This function simply sets the RANDOMIZE seed, and then
    // creates a number between 1 and the value sent in
    // DJR - 7.26.06
    ///\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\

    int ranNumber = 1;
    int seed = DateTime.Now.Millisecond;

    Random randObj = new Random(seed);

    for (int counter = 0; counter <= ranCount; counter++)
    {                
        ranNumber = randObj.Next(minNumber, maxNumber+1);
    }


    //Randomize the number, and adjust it to get betwwen 1 and Number
    //  return ranNumber + 1;
    return ranNumber;
}
public static string RandomAsciiValue(int seedValue = 0)
{
    // This function will randomly create a value between 0-9, A-Z, or a-z
    // it will first randomly generate a number between 1 and 62.  Based on
    // this number it will get return a value
    // DJR - 7.26.06
    ///\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\/\

    int ranNumber = 0;
    int asciiNumber = 0;
    bool found = false;
    string returnValue = "";

    while (!found)
    {
        //Create a RandomNumber between 1 and 62
        ranNumber = RandomNumber(62, seedValue);

        //this will take the random number if between 1 and 10 and add 47 to create 
        //a number between 48 and 57 (to create a value between 0-9)
        if ((ranNumber >= 1) && (ranNumber <= 10))
        {
            asciiNumber = ranNumber + 47;
        }

        //this will take the random number if between 11 and 36 and add 54 to create 
        //a number between 65 and 90 (to create a value between A-Z)
        if ((ranNumber >= 11) && (ranNumber <= 36))
        {
            asciiNumber = ranNumber + 54;
        }

        //this will take the random number if between 37 and 62 and add 60 to create 
        //a number between 97 and 122 (to create a value between a-z)
        if ((ranNumber >= 37) && (ranNumber <= 62))
        {
            asciiNumber = ranNumber + 60;
        }

        returnValue = Convert.ToChar(asciiNumber).ToString();

        switch (returnValue)
        {
            case "0":
            case "O":
            case "o":
            case "I":
            case "i":
            case "l":
            case "1":
                found = false;
                break;
            default:
                found = true;
                break;
        }//switch
    }


    //This will take the adjusted ASCII number and return the character value 
    //associated with it, and return the value
    return returnValue;

}
public static string cmm_dropdown(string fieldValue, string defaultValue)
{

    string tempValue = "";

    if (Functions.cmm_findValue(fieldValue, defaultValue))
    {
        tempValue = " selected";
    }

    return tempValue;

}
public static int WholeNumber(double numericValue)
{
    int wholeNumber = (int)numericValue;
    return wholeNumber;
}
public static double AbsoluteNumber(double numericValue)
{
    double absoluteNumber = Math.Abs(numericValue);
    return absoluteNumber;
}
public static double cmm_divide(object _topValue, object _bottomValue)
{
    double result = 0;

    try
    {
        double _topValueDouble = Convert.ToDouble(_topValue);
        double _bottomValueDouble = Convert.ToDouble(_bottomValue);

        if (_bottomValueDouble != 0)
        {
            result = _topValueDouble / _bottomValueDouble;
        }
    }
    catch
    {

    }

    return result;
}
public static string IncidenceRate(object started, object completed)
{
    double result = cmm_divide(completed, started);

    return cmm_percentage(result, 1);

}
public static double cmm_cph(double _hours, double _conversions)
{
    double result = 0;

    try
    {
        if (_conversions != 0)
        {
            result = _conversions / _hours;
        }
    }
    catch
    {

    }

    return result;
}

public static int GetModValue(int topNumber, int bottomValue)
{
    int modValue = topNumber % bottomValue;
    return modValue;
}
public static string cmm_search(string _searchString)
{

    return Functions.cmm_replace(_searchString, "%20", " ");
}
public static string cmm_clean(string _tempString)
{
    _tempString = cmm_replace(_tempString,"/","-");
    _tempString = cmm_replace(_tempString,"\\","-");
    return _tempString;

}
public static string cmm_dropdown(object _value1, object _value2)
{
    string _string1 = _value1.ToString();
    string _string2 = _value2.ToString();

    if (cmm_findValue(_string1, _string2)) 
    {
        return " selected";
    }
    else
    {
        return "";
    }
}
public static string cmm_dropdown(bool isChecked)
{
    if (isChecked)
    {
        return " selected";
    }
    else
    {
        return "";
    }
}
public static string cmm_formatAddress(string _address1, string _city, string _state, string _zip, string _viewType = "multi")
{
    string _addressLine = "";

    //just clean up any data
    _address1 = cmm_cstr(_address1);
    _city = cmm_cstr(_city);
    _state = cmm_cstr(_state);
    _zip = cmm_cstr(_zip);

    switch (_viewType)
    {
        case "multi":
            if (_address1 != "")
            {
                _addressLine = _address1 + "<br>";
            }
            _addressLine += _city + ", " + UpperCase(_state) + "&nbsp;&nbsp;" + _zip;
            break;
        case "single":
            _addressLine = _address1 + ";&nbsp;" + _city + ", " + UpperCase(_state) + "&nbsp;&nbsp;" + _zip;
            break;
        default:
            _addressLine = "Bad Address Format";
            break;
    }

    return _addressLine;
}
public static string cmm_race(object race, bool advanced = false)
{
    int raceValue = cmm_cint(race);
    string raceName = "";

    switch (raceValue)
    {
        case Globals.RACE_WHITE:
            if (advanced)
            {
                raceName = "White/Non-Hispanic";
            }
            else
            {
                raceName = "White";
            }
            break;
        case Globals.RACE_BLACK:
            if (advanced)
            {
                raceName = "African American or Black/Non-Hispanic";
            }
            else
            {
                raceName = "Black";
            }
            break;
        case Globals.RACE_HISPANIC:
            if (advanced)
            {
                raceName = "Hispanic/Latino/Latina American";
            }
            else
            {
                raceName = "Hispanic";
            }
            break;
        case Globals.RACE_ASIAN:
            if (advanced)
            {
                raceName = "Asian/Pacific Islander/Filipino";
            }
            else
            {
                raceName = "Asian";
            }
            break;
        case Globals.RACE_OTHER:
            raceName = "Other";
            break;
        case 7: //
            raceName = "Multi-Ethnic or bi-racial (with African American)";
            break;
        default:
            raceName = "Misc";
            break;
    }
    return raceName;
}
public static string cmm_race_simple(object race)
{
    int raceValue = cmm_cint(race);
    string raceName = "";

    switch (raceValue)
    {
        case Globals.RACE_WHITE:
            raceName = "White";                    
            break;
        case Globals.RACE_BLACK:
            raceName = "Black";                   
            break;
        case Globals.RACE_HISPANIC:
            raceName = "Hispanic";                   
            break;
        case Globals.RACE_ASIAN:
            raceName = "Asian";                   
            break;
        case Globals.RACE_OTHER:
            raceName = "Other";
            break;
        case 7: //
            raceName = "Black";
            break;
        default:
            raceName = "Refused";
            break;
    }
    return raceName;
}
public static string cmm_sex(object sex)
{
    int sexValue = cmm_cint(sex);
    string sexText = "";

    switch (sexValue)
    {
        case 1://male
            sexText = "Male";
            break;
        case 2://Female
            sexText = "Female";
            break;
        case 3: //both
            sexText = "M/F";
            break;
        default:
            sexText = "N/A";
            break;
    }
    return sexText;
}

public static string GetQueryServerVariable(string paramName)
{
    string resultValue = "";

    if ((HttpContext.Current.Request.QueryString[paramName] != null) && (HttpContext.Current.Request.QueryString[paramName] != string.Empty))
    {
        resultValue = HttpContext.Current.Request.QueryString[paramName];
    }

    return resultValue;

}
public static string ServerVariable(string _name)
{

    return HttpContext.Current.Request.ServerVariables[_name];
}
public static double ConvertBytesToMegabytes(double bytes)
{
    return (bytes / 1024f) / 1024f;
}
public static double ConvertKilobytesToMegabytes(double kilobytes)
{
    return kilobytes / 1024f;
}
public static double ConvertMegabytesToGigabytes(double megabytes) // SMALLER
{
    // 1024 megabyte in a gigabyte
    return megabytes / 1024.0;
}
public static double ConvertKilobytesToGigabytes(double kilobytes) // SMALLER
{
    // 1024 megabyte in a gigabyte
    return ConvertMegabytesToGigabytes(ConvertKilobytesToMegabytes(kilobytes));
}
public static string CleanString(string textString)
{
    string newString = "";

    foreach (char c in textString)
    {
        int charValue = (int)c;
        string tempChar = c.ToString();

        switch (charValue)
        {
            case 160: //
                tempChar = " ";
                break;
            case 8217:
                tempChar = "'";
                break;
            case 8211:
                tempChar = "-";
                break;
        }

        newString += tempChar;
    }

    return newString;

}
public static int IntranetUserID()
{
    int userID = Functions.cmm_cint(CMM.Cookies.GetCookie("UserID"));

    if (userID > 0)
    {
        return userID;
    }
    else
    {
        try
        {
            HttpContext.Current.Response.Redirect(WebsiteRootLocation() + "login.aspx?url=" + ServerVariable("SERVER_NAME") + ServerVariable("URL") + ServerVariable("QUERY_STRING"), false);
        }
        catch
        {

        }
        finally
        {

        }
        return Globals.USER_ADMIN;
    }
}
public static double cmm_round(double value)
{
    return Math.Round(value, MidpointRounding.AwayFromZero);
}
public static double RoundDownAt5(double value, int numDecimals = 0)
{
    return Math.Round(value, numDecimals);
}
public static double RoundToInt(double value, int numZeros = 0)
{
    int totalRoundBy = 1;
    for (int counter = 1; counter <= numZeros; counter++)
    {
        totalRoundBy = totalRoundBy * 10;
    }

    double finalValue = Math.Round(value / totalRoundBy) * totalRoundBy;

    return finalValue;
}
public static double RoundTo100(double value)
{
    value = Functions.cmm_divide(value, 100);
    value = Functions.cmm_round(value);
    value = value * 100;
    return value;
}
public static string HTMLDecode(string text)
{
    return System.Web.HttpUtility.HtmlDecode(text);
}
public static int ConnectUserID(bool redirectBadLogin = false)
{
    long userID = Hashcode.DecodeValue(CMM.Cookies.GetCookie("uid"));

    if (userID == 0)
    {
        userID = Functions.cmm_clng(CMM.Cookies.GetCookie("uid"));
    }
    string message = "";

    if ((redirectBadLogin) & (userID == 0))
    {
        message = "Please Login";
        CMM.Cookies.SetCookie("msg", message);
        Functions.Redirect("login.aspx?p=err", true);
        return 0;
    }

    Personnel.Update(cmm_cint(userID), "LastConnectActivity", "getdate()");
    return cmm_cint(userID);
}
public static string CurrentUser()
{
    //this will get the current website that is running the give Process
    int websiteID = cmm_cint(ConfigurationManager.AppSettings["WebsiteID"]);
    string userName = "";


   //based on the website, figure out who made the change
    switch (websiteID)
    {
        case AdminWebsite.WEBSITE_API:
            userName = "API System";
            break;
        case AdminWebsite.WEBSITE_CONNECT:
            int connectPersonnelID = Functions.ConnectUserID();
            Personnel connectPersonnel = new Personnel(connectPersonnelID);
            userName = connectPersonnel.Name;
            break;
        case AdminWebsite.WEBSITE_INTRANET:
            int intranetPersonnelID = Functions.IntranetUserID();
            Personnel intranetPersonnel = new Personnel(intranetPersonnelID);
            userName = intranetPersonnel.Name;
            break;
        case AdminWebsite.WEBSITE_PORTAL:
            int portalPersonnelID = CMM.Portal.GetUserID(false);
            Personnel portalPersonnel = new Personnel(portalPersonnelID);
            userName = "Portal: " + portalPersonnel.Name;
            break;

    }

    if (string.IsNullOrEmpty(userName))
    {
        userName = "Unknown: Site ID: " + websiteID;
    }

    return userName;


}
public static string FontSize(int sizeType)
{
    switch(sizeType)
    {
        case 1://small
            return "Small";
        case 2: //x-small
            return "X-Small";
        default:
            return "Normal";
    }
}
public static void Redirect(string _page, bool useLocalWebsite = true)
{
    string fullPage = "";
    if (useLocalWebsite)
    {
        fullPage = WebsiteRootLocation() + _page;
        HttpContext.Current.Response.Redirect(fullPage, false);
    }
    else
    {
        fullPage = _page;
        HttpContext.Current.Response.Redirect(_page, false);
    }
    return;
}
public static int Seed(int _seed)
{
    int seedValue = DateTime.Now.Millisecond;
    return (seedValue * _seed);

}
public static int DeviceType()
{
    int _deviceType = Globals.BROWSER_TYPE_UNKNOWN;
    try
    {
        string _userAgent = ServerVariable("HTTP_USER_AGENT");
        Regex _mobile1 = new Regex("android|avantgo|blackberry|blazer|compal|elaine|fennec|hiptop|iemobile|ip(hone|od)|iris|kindle|lge |maemo|midp|mmp|opera m(ob|in)i|palm( os)?|phone|p(ixi|re)\\/|plucker|pocket|psp|symbian|treo|up\\.(browser|link)|vodafone|wap|windows (ce|phone)|xda|xiino", RegexOptions.IgnoreCase);
        Regex _mobile2 = new Regex("1207|6310|6590|3gso|4thp|50[1-6]i|770s|802s|a wa|abac|ac(er|oo|s\\-)|ai(ko|rn)|al(av|ca|co)|amoi|an(ex|ny|yw)|aptu|ar(ch|go)|as(te|us)|attw|au(di|\\-m|r |s )|avan|be(ck|ll|nq)|bi(lb|rd)|bl(ac|az)|br(e|v)w|bumb|bw\\-(n|u)|c55\\/|capi|ccwa|cdm\\-|cell|chtm|cldc|cmd\\-|co(mp|nd)|craw|da(it|ll|ng)|dbte|dc\\-s|devi|dica|dmob|do(c|p)o|ds(12|\\-d)|el(49|ai)|em(l2|ul)|er(ic|k0)|esl8|ez([4-7]0|os|wa|ze)|fetc|fly(\\-|_)|g1 u|g560|gene|gf\\-5|g\\-mo|go(\\.w|od)|gr(ad|un)|haie|hcit|hd\\-(m|p|t)|hei\\-|hi(pt|ta)|hp( i|ip)|hs\\-c|ht(c(\\-| |_|a|g|p|s|t)|tp)|hu(aw|tc)|i\\-(20|go|ma)|i230|iac( |\\-|\\/)|ibro|idea|ig01|ikom|im1k|inno|ipaq|iris|ja(t|v)a|jbro|jemu|jigs|kddi|keji|kgt( |\\/)|klon|kpt |kwc\\-|kyo(c|k)|le(no|xi)|lg( g|\\/(k|l|u)|50|54|e\\-|e\\/|\\-[a-w])|libw|lynx|m1\\-w|m3ga|m50\\/|ma(te|ui|xo)|mc(01|21|ca)|m\\-cr|me(di|rc|ri)|mi(o8|oa|ts)|mmef|mo(01|02|bi|de|do|t(\\-| |o|v)|zz)|mt(50|p1|v )|mwbp|mywa|n10[0-2]|n20[2-3]|n30(0|2)|n50(0|2|5)|n7(0(0|1)|10)|ne((c|m)\\-|on|tf|wf|wg|wt)|nok(6|i)|nzph|o2im|op(ti|wv)|oran|owg1|p800|pan(a|d|t)|pdxg|pg(13|\\-([1-8]|c))|phil|pire|pl(ay|uc)|pn\\-2|po(ck|rt|se)|prox|psio|pt\\-g|qa\\-a|qc(07|12|21|32|60|\\-[2-7]|i\\-)|qtek|r380|r600|raks|rim9|ro(ve|zo)|s55\\/|sa(ge|ma|mm|ms|ny|va)|sc(01|h\\-|oo|p\\-)|sdk\\/|se(c(\\-|0|1)|47|mc|nd|ri)|sgh\\-|shar|sie(\\-|m)|sk\\-0|sl(45|id)|sm(al|ar|b3|it|t5)|so(ft|ny)|sp(01|h\\-|v\\-|v )|sy(01|mb)|t2(18|50)|t6(00|10|18)|ta(gt|lk)|tcl\\-|tdg\\-|tel(i|m)|tim\\-|t\\-mo|to(pl|sh)|ts(70|m\\-|m3|m5)|tx\\-9|up(\\.b|g1|si)|utst|v400|v750|veri|vi(rg|te)|vk(40|5[0-3]|\\-v)|vm40|voda|vulc|vx(52|53|60|61|70|80|81|83|85|98)|w3c(\\-| )|webc|whit|wi(g |nc|nw)|wmlb|wonu|x700|xda(\\-|2|g)|yas\\-|your|zeto|zte\\-", RegexOptions.IgnoreCase);
        Regex _tablet = new Regex("ipad", RegexOptions.IgnoreCase);

        if (_mobile1.IsMatch(_userAgent) | _mobile2.IsMatch(_userAgent))
        {
            _deviceType = Globals.BROWSER_TYPE_MOBILE_PHONE;     //mobile phone
            return _deviceType;
        }

        if (_tablet.IsMatch(_userAgent))
        {
            _deviceType = Globals.BROWSER_TYPE_MOBILE_TABLET;    //tablet
            return _deviceType;
        }

    }
    catch
    {
        _deviceType = Globals.BROWSER_TYPE_DESKTOP;    //destop
    }



    return _deviceType;
}
public static string DeviceType(int deviceType)
{
    switch (deviceType)
    {
        case Globals.BROWSER_TYPE_UNKNOWN:
            return  "Unknown";
        case Globals.BROWSER_TYPE_DESKTOP:
            return "Desktop";
        case Globals.BROWSER_TYPE_MOBILE_PHONE:
            return "Mobile Phone";
        case Globals.BROWSER_TYPE_MOBILE_TABLET:
            return "Tablet";
        case Globals.BROWSER_TYPE_MFOUR:
            return "mFour App";
        default:
            return "Unknown (No Value)";
    }
}
public static string DeviceOSType(int osType)
{
    switch (osType)
    {
        case Globals.MOBILE_OS_APPLE:
            return "Apple";
        case Globals.MOBILE_OS_ANDROID:
            return "Android";
        case Globals.MOBILE_OS_WINDOWS:
            return "Windows";
        case Globals.MOBILE_OS_LINK_EMAIL:
            return "Desktop";
        default:
            return "N/A";
    }
}

public static string GetIPAddress()
{
    string ipAddress = "";

    ipAddress = HttpContext.Current.Request.ServerVariables["HTTP_X_FORWARDED_FOR"];

    if (string.IsNullOrEmpty(ipAddress))
    {
        ipAddress = HttpContext.Current.Request.ServerVariables["REMOTE_ADDR"];
    }


    return ipAddress;
}
public static string ShowDisplay(bool value)
{
    string display = "";

    switch (value)
    {
        case true:
            display = "";
            break;
        case false:
            display = "style='display: none';";
            break;
    }
    return display;
}
public static string FindTag(string mainText, string startTag, string endTag)
{
    string returnTag = "";
    int startLocation = 0;
    int endLocation = 0;

    if (string.IsNullOrEmpty(mainText))
    {
        return returnTag;
    }

    //see if we can find the first tag
    startLocation = Functions.FindStringLocation(mainText, startTag);
    if (startLocation >= 0)
    {
        for (int counter = startLocation; counter < mainText.Length; counter++)
        {
            endLocation = mainText.IndexOf(endTag, startLocation);
        }

        if (endLocation > startLocation)
        {
            int length = endLocation - startLocation + endTag.Length;
            returnTag = mainText.Substring(startLocation, length);

        }
    }

    return returnTag;


}
public static string ShowLanguage(Project project, string language)
{
    string display = "";

    switch (language)
    {
        case "english":
            if (project.Language == Globals.LANGUAGE_SPANISH)
            {
                display = "style='display: none';";
            }
            break;
        case "spanish":
            if (project.Language == Globals.LANGUAGE_ENGLISH)
            {
                display = "style='display: none';";
            }
            break;
    }
    return display;
}
public static string clean_text(string message)
{
    message = cmm_replace(message, "<br/>", "\n");

    return message;
}
public static string clean_phone(string phone)
{
    phone = cmm_replace(phone, "(", "");
    phone = cmm_replace(phone, ")", "");
    phone = cmm_replace(phone, "+", "");
    phone = cmm_replace(phone, "-", "");
    phone = cmm_replace(phone, ".", "");
    phone = cmm_replace(phone, " ", "");

    return phone;
}
public static string LinkType(int linkType)
{
    switch (linkType)
    {
        case Globals.MOBILE_OS_ANDROID:
            return "Android";
        case Globals.MOBILE_OS_APP_UNKNOWN:
            return "UnKnown";
        case Globals.MOBILE_OS_APPLE:
            return "Apple";
        case Globals.MOBILE_OS_LINK_EMAIL:
            return "Email Link";
        case Globals.MOBILE_OS_LINK_WEBSITE:
            return "Website Link";
        case Globals.MOBILE_OS_UNKNOWN:
            return "UnKnown (Pre 2012)";
        case Globals.MOBILE_OS_WINDOWS:
            return "Windows";
        case Globals.MOBILE_OS_MFOUR:
            return "mFour App";
        case Globals.MOBILE_OS_RDG:
            return "RDG";
        case Globals.MOBILE_OS_SURVEYPANEL:
            return "Outside Survey Panel";                   
        default:
            return "Not Quite Sure";
    }
}
public static string WebLink(string link, string caption = "Click Here")
{
   string returnLink = "";

   returnLink = "<a href=\"" + link + "\" target=\"_blank\">" + caption + "</a>";

    return returnLink;

}
public static string IntranetSearch(string searchType, string searchText, int year = 0)
{
    string searchResults = "";
    string[] resultList = null;
    int recordCount = 0;

    if ((searchText.Length >= 3) | (Functions.cmm_isNumeric(searchText)))
    {
        switch (searchType)
        {
            #region
            case "station":
                #region
                CMM.Station[] stationList = CMM.Station.Search(searchText);
                string tempStation = "";
                resultList = new string[stationList.Length];
                for (int counter = 0; counter < stationList.Length; counter++)
                {
                    CMM.Station station = stationList[counter];
                    tempStation = station.StationName;

                    //'if we can't find it in the station calls
                    if (!Functions.cmm_stringExists(tempStation, searchText))
                    {
                        if (Functions.cmm_stringExists(station.FormerStationInfo, searchText))
                        {
                            //'lets search the previous 
                            tempStation += " [Previous Calls: " + station.FormerStationInfo + "]";
                        }
                        else
                        {
                            //search format
                            if (Functions.cmm_stringExists(station.Format, searchText))
                            {
                                tempStation += " [Format: " + station.Format + "]";
                            }
                            else
                            {
                                //search former format
                                if (Functions.cmm_stringExists(station.FormerFormat, searchText))
                                {
                                    tempStation += " [Previous Format: " + station.FormerFormat + "]";
                                }
                                else
                                {
                                    //let's search market
                                    if (Functions.cmm_stringExists(station.MarketName, searchText))
                                    {
                                        tempStation += " [Market: " + station.MarketName + "]";
                                    }
                                }//=FormerFormat
                            }//=Format
                        }//=FormerStationInfo
                    } //!tempStation

                    searchResults += "<li>" + station.Link() + "</li>";
                    recordCount++;
                }//for in counter
                break;
                #endregion
            case "personnel": 
                #region
                CMM.Personnel[] personnelList = CMM.Personnel.Search(searchText);

                for (int counter = 0; counter < personnelList.Length; counter++)
                {
                    CMM.Personnel personnel = personnelList[counter];
                    string personnelTag = personnel.Name + " (" + personnel.Email + ")";

                    searchResults += "<li>" + personnel.Link(personnelTag) + "</li>";
                }
                break;
                #endregion
            case "salesorder":
            case "project":
                #region

                if (year == 0)
                {
                    int currentSearchYear = Functions.GetYear(CMM.Functions.Today());
                    year = currentSearchYear - 2;

                }
                searchResults += "<li class=\"text-center\"><strong>Search is for Projects Since " + year + "</strong></li>";
                searchResults += "<li class=\"text-center\"><button type=\"button\" class=\"btn btn-cmm\" onclick=\"searchData('main','" + searchText + "', '', '', 'salesorder', '2000');\">Search All Years</button>";
                searchResults += "<li><hr></li>";
                CMM.Project[] projectList = CMM.Project.Search(searchText, year);
                int currentProjectTypeID = 0;
                int currentYear = 0;
                bool isCallout = false;
                for (int counter = 0; counter < projectList.Length; counter++)
                {
                    CMM.Project project = projectList[counter];
                    CMM.SalesOrder salesOrder = new CMM.SalesOrder(project.SalesOrderID);
                    string tempProjectName = "";

                    if (currentYear != salesOrder.Year)
                    {
                        searchResults += "<li><strong>" + salesOrder.Year + "</strong></li>";
                        currentProjectTypeID = 0;

                    }
                    if (currentProjectTypeID != salesOrder.ProjectTypeID)
                    {
                        CMM.ProjectType projectType = new ProjectType(salesOrder.ProjectTypeID);
                        searchResults += "<li><strong>   " + projectType.ProjectTypeName + "</strong></li>";
                        isCallout = false;
                    }

                    if (salesOrder.ProjectTypeID == Globals.CALLOUT)
                    {
                        if (!isCallout)
                        {
                            tempProjectName = salesOrder.SalesOrderName;

                        }
                        else
                        {
                            tempProjectName = "";
                        }
                        isCallout = true;
                    }
                    else
                    {
                        tempProjectName = salesOrder.SalesOrderName + ": " + project.ProjectNameFull;
                    }

                    string stealthClass = "";

                    if (project.IsStealthProject)
                    {
                        stealthClass = " search-stealth"; 
                    }
                    if (!string.IsNullOrEmpty(tempProjectName))
                    {

                        searchResults += "<li class=\"" + stealthClass + "\">" + project.Link(tempProjectName) + "</li>";

                    }


                    currentYear = salesOrder.Year;
                    currentProjectTypeID = salesOrder.ProjectTypeID;
                }
                break;
                #endregion
            case "owner":
                #region
                CMM.Owner[] ownerList = CMM.Owner.Search(searchText);

                for (int counter = 0; counter < ownerList.Length; counter++)
                {
                    CMM.Owner owner = ownerList[counter];
                    searchResults += "<li>" + owner.Link() + "</li>";
                }
                break;
                #endregion
            case "market":
                #region
                CMM.Market[] marketList = CMM.Market.Search(searchText);

                for (int counter = 0; counter < marketList.Length; counter++)
                {
                    CMM.Market market = marketList[counter];
                    searchResults += "<li>" + market.Link() + "</li>";
                }
                break;
                #endregion
            case "surveypanel":
                #region
                CMM.SurveyPanel[] surveyPanelList = CMM.SurveyPanel.Search(searchText);

                for (int counter = 0; counter < surveyPanelList.Length; counter++)
                {
                    CMM.SurveyPanel surveyPanel = surveyPanelList[counter];
                    searchResults += "<li>" + surveyPanel.Link() + "</li>";
                }
                break;
                #endregion
            case "song":
                #region
                break;
                #endregion

            case "pages":
                break;
            case "callcenter":
                break;
            case "email":
                break;

            case "usersurvey":
                #region
                CMM.UserSurvey[] userSurveyList = CMM.UserSurvey.Search(searchText);

                for (int counter = 0; counter < userSurveyList.Length; counter++)
                {
                    CMM.UserSurvey userSurvey = userSurveyList[counter];
                    searchResults += "<li>" + userSurvey.Link() + "</li>";
                }
                break;
            #endregion
            case "kb":
                #region
                CMM.KnowledgeBase[] kbList = CMM.KnowledgeBase.Search(searchText,0, 1);

                for (int counter = 0; counter < kbList.Length; counter++)
                {
                    CMM.KnowledgeBase article = kbList[counter];
                    searchResults += "<li>" + article.Link(article.Title) + "</li>";
                }
                break;
            #endregion

                #endregion
        }
    }//if length > 3
    return searchResults;
}
public static string RenumberValue(int counter, int renumberType)
{
    switch (renumberType)
    {

        case 1: //alpha

            int asciiNumber = counter + 64;
            return Convert.ToChar(asciiNumber).ToString();
        case 2: //numeric
            return counter.ToString();
        default:
            return counter.ToString();
    }
}
public static string GetWebRequest(string url)
{
    // Create a request for the URL. 
    WebRequest request = WebRequest.Create(url);
    // Get the response.
    WebResponse response = request.GetResponse ();
    // Display the status.
    // Get the stream containing content returned by the server.
    Stream dataStream = response.GetResponseStream ();
    // Open the stream using a StreamReader for easy access.
    StreamReader reader = new StreamReader (dataStream);
    // Read the content.
    string responseFromServer = reader.ReadToEnd ();
    // Display the content.
    // Clean up the streams and the response.
    reader.Close ();
    response.Close ();

    return responseFromServer;

}
public static int CheckUnicode(string data)
{
    ASCIIEncoding ascii = new ASCIIEncoding();
    byte[] byteArray = Encoding.UTF8.GetBytes(data);

    for (int counter = 0; counter < byteArray.Length; counter++)
    {

        byte value = byteArray[counter];
        if (value > 128)
        {
            return counter+1;
        }
    }

    return 0;


}
public static string CleanUnicode(string data)
{

    ASCIIEncoding ascii = new ASCIIEncoding();
    byte[] byteArray = Encoding.UTF8.GetBytes(data);

    for (int counter = 0; counter < byteArray.Length; counter++)
    {

        byte value = byteArray[counter];
    }

    byte[] asciiArray = Encoding.Convert(Encoding.UTF8, Encoding.ASCII, byteArray);
    string finalString = ascii.GetString(asciiArray);


    return finalString;

}
public static string MenuFavoriteLink()
{
    return "";
}
public static string CleanHTML(string textData)
{
    textData = Functions.cmm_replace(textData, "<b>", "");
    textData = Functions.cmm_replace(textData, "</b>", "");
    textData = Functions.cmm_replace(textData, "{b}", "");
    textData = Functions.cmm_replace(textData, "{/b}", "");
    textData = Functions.cmm_replace(textData, "<i>", "");
    textData = Functions.cmm_replace(textData, "</i>", "");
    textData = Functions.cmm_replace(textData, "<u>", "");
    textData = Functions.cmm_replace(textData, "</u>", "");
    textData = Functions.cmm_replace(textData, "{u}", "");
    textData = Functions.cmm_replace(textData, "{/u}", "");
    textData = Functions.cmm_replace(textData, "{i}", "");
    textData = Functions.cmm_replace(textData, "{/i}", "");
    textData = Functions.cmm_replace(textData, "<br/>", "");

    char tempChar34 = (char)34;
    char tempChar160 = (char)160;

    textData = Functions.cmm_replace(textData, tempChar34.ToString(), "'");
    textData = Functions.cmm_replace(textData, tempChar160.ToString(), "'");


    char[] array = new char[textData.Length];
    int arrayIndex = 0;
    bool inside = false;

    for (int i = 0; i < textData.Length; i++)
    {
        char let = textData[i];
        if (let == '<')
        {
            inside = true;
            continue;
        }
        if (let == '>')
        {
            inside = false;
            continue;
        }
        if (!inside)
        {
            array[arrayIndex] = let;
            arrayIndex++;
        }
    }
    return new string(array, 0, arrayIndex);
}
public static string ComputeNextRunDate(string lastRunDate, string nextRunDate, int frequencyType, int frequencyTypeSub, int frequencyTypeEveryWeekNum, string frequencyTypeDayOfWeek, string frequencyDayOfTheMonth, string frequencyTypeWeek, string frequencyTypeDayOfWeekMonth )
{
    //frequencyType: 0 = None; 1 = Now; 2=EveryWeek; 3:EveryMonth

    //we need a starting point
   if (string.IsNullOrEmpty(lastRunDate))
   {
        lastRunDate = CMM.Functions.Today();
   }

    switch (frequencyType)
    {
        case 0: //none
            #region
            nextRunDate = "";
            return nextRunDate;
            #endregion
        case 1: //onne time
            #region
            return nextRunDate;
            //don't do anything
            #endregion
        case 2: //everyweek
            #region
            //what is
            //get the day of the week
            int dayofweek = CMM.Functions.GetDayOfWeekNumber(lastRunDate);
            switch (dayofweek)
            {
                case 1://if it's monday\
                    #region
                    //see if there is a tuesday
                    if (CMM.Functions.cmm_findStringArray(frequencyTypeDayOfWeek, "2"))
                    {
                        nextRunDate = CMM.Functions.DateAdd(lastRunDate, "d", 1);
                        return nextRunDate;
                    }
                    //see if there is a wed
                    if (CMM.Functions.cmm_findStringArray(frequencyTypeDayOfWeek, "3"))
                    {
                        nextRunDate = CMM.Functions.DateAdd(lastRunDate, "d", 2);
                        return nextRunDate;
                    }
                    //see if there is a thur
                    if (CMM.Functions.cmm_findStringArray(frequencyTypeDayOfWeek, "4"))
                    {
                        nextRunDate = CMM.Functions.DateAdd(lastRunDate, "d", 3);
                        return nextRunDate;
                    }
                    //see if there is a fri
                    if (CMM.Functions.cmm_findStringArray(frequencyTypeDayOfWeek, "5"))
                    {
                        nextRunDate = CMM.Functions.DateAdd(lastRunDate, "d", 4);
                        return nextRunDate;
                    }
                    break;
                #endregion
                case 2://if it's tuedsay
                    #region                           
                    //see if there is a wed
                    if (CMM.Functions.cmm_findStringArray(frequencyTypeDayOfWeek, "3"))
                    {
                        nextRunDate = CMM.Functions.DateAdd(lastRunDate, "d", 1);
                        return nextRunDate;
                    }
                    //see if there is a thur
                    if (CMM.Functions.cmm_findStringArray(frequencyTypeDayOfWeek, "4"))
                    {
                        nextRunDate = CMM.Functions.DateAdd(lastRunDate, "d", 2);
                        return nextRunDate;
                    }
                    //see if there is a fri
                    if (CMM.Functions.cmm_findStringArray(frequencyTypeDayOfWeek, "5"))
                    {
                        nextRunDate = CMM.Functions.DateAdd(lastRunDate, "d", 3);
                        return nextRunDate;
                    }
                    break;
                #endregion
                case 3://if it's wed
                    #region                                                      
                    //see if there is a thur
                    if (CMM.Functions.cmm_findStringArray(frequencyTypeDayOfWeek, "4"))
                    {
                        nextRunDate = CMM.Functions.DateAdd(lastRunDate, "d", 1);
                        return nextRunDate;
                    }
                    //see if there is a fri
                    if (CMM.Functions.cmm_findStringArray(frequencyTypeDayOfWeek, "5"))
                    {
                        nextRunDate = CMM.Functions.DateAdd(lastRunDate, "d", 2);
                        return nextRunDate;
                    }
                    break;
                #endregion
                case 4://if it's thur
                    #region                                                                                
                    //see if there is a fri
                    if (CMM.Functions.cmm_findStringArray(frequencyTypeDayOfWeek, "5"))
                    {
                        nextRunDate = CMM.Functions.DateAdd(lastRunDate, "d", 1);
                        return nextRunDate;
                    }
                    break;
                #endregion
                case 5: //if it's frid
                    lastRunDate = CMM.Functions.DateAdd(lastRunDate,"d",0);//add twodays to get to the next wek
                    lastRunDate = CMM.Functions.cmm_mondaysDate(lastRunDate);
                    break;
                case 6: //saturd
                    lastRunDate = CMM.Functions.DateAdd(lastRunDate, "d", -1);//add twodays to get to the next wek
                    lastRunDate = CMM.Functions.cmm_mondaysDate(lastRunDate);
                    break;
                default:    //sunday
                    lastRunDate = CMM.Functions.DateAdd(lastRunDate,"d",-2);//add twodays to get to the next wek
                    lastRunDate = CMM.Functions.cmm_mondaysDate(lastRunDate);
                    break;
            }
            //if we get this far there was no more during the current week
            //let's get the monday date
            lastRunDate = CMM.Functions.cmm_mondaysDate(lastRunDate);

            //let's add number of weeks
            lastRunDate = CMM.Functions.DateAdd(lastRunDate, "w", frequencyTypeEveryWeekNum);

            //now look for each day of the week and find the next one
            #region
            //see if there is a monday
            if (CMM.Functions.cmm_findStringArray(frequencyTypeDayOfWeek, "1"))
            {
                nextRunDate = lastRunDate;
                return nextRunDate;
            }
            //see if there is a tuesday
            if (CMM.Functions.cmm_findStringArray(frequencyTypeDayOfWeek, "2"))
            {
                nextRunDate = CMM.Functions.DateAdd(lastRunDate, "d", 1);
                return nextRunDate;
            }
            //see if there is a wed
            if (CMM.Functions.cmm_findStringArray(frequencyTypeDayOfWeek, "3"))
            {
                nextRunDate = CMM.Functions.DateAdd(lastRunDate, "d", 2);
                return nextRunDate;
            }
            //see if there is a thur
            if (CMM.Functions.cmm_findStringArray(frequencyTypeDayOfWeek, "4"))
            {
                nextRunDate = CMM.Functions.DateAdd(lastRunDate, "d", 3);
                return nextRunDate;
            }
            //see if there is a fri
            if (CMM.Functions.cmm_findStringArray(frequencyTypeDayOfWeek, "5"))
            {
                nextRunDate = CMM.Functions.DateAdd(lastRunDate, "d", 4);
                return nextRunDate;
            }
            #endregion
            break;
        #endregion
        case 3://everymonth
            #region
            switch (frequencyTypeSub)
            {
                case 1: //specific days
                    #region
                    //ge the day of the month whenn report last ru
                    int dayLastRunDate = CMM.Functions.GetDayOfMonth(lastRunDate);
                    int dayToday = CMM.Functions.GetDayOfMonth(CMM.Functions.Today());

                    //if it was the last day of the month
                    if (dayLastRunDate > 28)
                    {
                        lastRunDate = CMM.Functions.cmm_lastDayOfMonth(lastRunDate);
                        lastRunDate = CMM.Functions.DateAdd(lastRunDate, "d", 1); //first day of month

                        //find the first day they wannt the report
                        for (int dayCounter = 1; dayCounter <= 28; dayCounter++)
                        {
                            //starting with the first of the mot'
                            if (CMM.Functions.cmm_findStringArray(frequencyDayOfTheMonth, dayCounter.ToString()))
                            {

                                nextRunDate = CMM.Functions.DateAdd(lastRunDate, "d", dayCounter - 1);

                                return nextRunDate;
                            }

                        }

                        if (CMM.Functions.cmm_findStringArray(frequencyDayOfTheMonth, "99"))
                        {
                            nextRunDate = CMM.Functions.cmm_lastDayOfMonth(lastRunDate);
                            return nextRunDate;

                        }
                    }

                    //find the first day they wannt the report
                    dayLastRunDate++;
                    for (int dayCounter = dayLastRunDate; dayCounter <= 28; dayCounter++)
                    {
                        //starting with the first of the mot'
                        if (CMM.Functions.cmm_findStringArray(frequencyDayOfTheMonth, dayCounter.ToString()))
                        {
                            nextRunDate = CMM.Functions.DateAdd(lastRunDate, "d", dayCounter-1);
                            return nextRunDate;
                        }

                    }

                    if (CMM.Functions.cmm_findStringArray(frequencyDayOfTheMonth, "99"))
                    {
                        nextRunDate = CMM.Functions.cmm_lastDayOfMonth(lastRunDate);
                        return nextRunDate;

                    }

                    lastRunDate = CMM.Functions.cmm_lastDayOfMonth(lastRunDate);
                    lastRunDate = CMM.Functions.DateAdd(lastRunDate, "d", 1); //first day of month                           
                    for (int dayCounter = 1; dayCounter < dayLastRunDate; dayCounter++)
                    {
                        //starting with the first of the mot'
                        if (CMM.Functions.cmm_findStringArray(frequencyDayOfTheMonth, dayCounter.ToString()))
                        {
                            nextRunDate = CMM.Functions.DateAdd(lastRunDate, "d", dayCounter-1);
                            return nextRunDate;
                        }

                    }
                    #endregion
                    break;
                case 2://every/week
                    #region
                    int weekNum = Functions.WeekOfMonth(lastRunDate);
                    int dayofweek2 = CMM.Functions.GetDayOfWeekNumber(lastRunDate);
                    switch (dayofweek2)
                    {
                        case 1://if it's monday\
                            #region
                            //see if there is a tuesday
                            if (CMM.Functions.cmm_findStringArray(frequencyTypeDayOfWeekMonth, "2"))
                            {
                                nextRunDate = CMM.Functions.DateAdd(lastRunDate, "d", 1);
                                return nextRunDate;
                            }
                            //see if there is a wed
                            if (CMM.Functions.cmm_findStringArray(frequencyTypeDayOfWeekMonth, "3"))
                            {
                                nextRunDate = CMM.Functions.DateAdd(lastRunDate, "d", 2);
                                return nextRunDate;
                            }
                            //see if there is a thur
                            if (CMM.Functions.cmm_findStringArray(frequencyTypeDayOfWeekMonth, "4"))
                            {
                                nextRunDate = CMM.Functions.DateAdd(lastRunDate, "d", 3);
                                return nextRunDate;
                            }
                            //see if there is a fri
                            if (CMM.Functions.cmm_findStringArray(frequencyTypeDayOfWeekMonth, "5"))
                            {
                                nextRunDate = CMM.Functions.DateAdd(lastRunDate, "d", 4);
                                return nextRunDate;
                            }
                            break;
                        #endregion
                        case 2://if it's tuedsay
                            #region                           
                            //see if there is a wed
                            if (CMM.Functions.cmm_findStringArray(frequencyTypeDayOfWeekMonth, "3"))
                            {
                                nextRunDate = CMM.Functions.DateAdd(lastRunDate, "d", 1);
                                return nextRunDate;

                            }
                            //see if there is a thur
                            if (CMM.Functions.cmm_findStringArray(frequencyTypeDayOfWeekMonth, "4"))
                            {
                                nextRunDate = CMM.Functions.DateAdd(lastRunDate, "d", 2);
                                return nextRunDate;

                            }
                            //see if there is a fri
                            if (CMM.Functions.cmm_findStringArray(frequencyTypeDayOfWeekMonth, "5"))
                            {
                                nextRunDate = CMM.Functions.DateAdd(lastRunDate, "d", 3);
                                return nextRunDate;

                            }
                            break;
                        #endregion
                        case 3://if it's wed
                            #region                                                      
                            //see if there is a thur
                            if (CMM.Functions.cmm_findStringArray(frequencyTypeDayOfWeekMonth, "4"))
                            {
                                nextRunDate = CMM.Functions.DateAdd(lastRunDate, "d", 1);
                                return nextRunDate;

                            }
                            //see if there is a fri
                            if (CMM.Functions.cmm_findStringArray(frequencyTypeDayOfWeekMonth, "5"))
                            {
                                nextRunDate = CMM.Functions.DateAdd(lastRunDate, "d", 2);
                                return nextRunDate;

                            }
                            break;
                        #endregion
                        case 4://if it's thur
                            #region                                                                                
                            //see if there is a fri
                            if (CMM.Functions.cmm_findStringArray(frequencyTypeDayOfWeekMonth, "5"))
                            {
                                nextRunDate = CMM.Functions.DateAdd(lastRunDate, "d", 1);
                                return nextRunDate;
                            }
                            break;
                        #endregion
                        default: //fri/sat/sund - add three days and then get mondays date
                            #region
                            lastRunDate = CMM.Functions.DateAdd(lastRunDate, "d", 3);
                            lastRunDate = CMM.Functions.cmm_mondaysDate(lastRunDate);
                            #endregion
                            break;

                    }

                    lastRunDate = CMM.Functions.cmm_mondaysDate(lastRunDate);
                    weekNum++;
                    for (int weekCounter = weekNum; weekCounter <= 5; weekCounter++)
                    {

                        if (Functions.cmm_findStringArray(frequencyTypeWeek, weekCounter.ToString()))
                        {
                            #region
                            //see if there is a monnday
                            if (CMM.Functions.cmm_findStringArray(frequencyTypeDayOfWeekMonth, "1"))
                            {
                                nextRunDate = lastRunDate;
                                return nextRunDate;
                            }
                            //see if there is a tuesday
                            if (CMM.Functions.cmm_findStringArray(frequencyTypeDayOfWeekMonth, "2"))
                            {
                                nextRunDate = CMM.Functions.DateAdd(lastRunDate, "d", 1);
                                return nextRunDate;
                            }
                            //see if there is a wed
                            if (CMM.Functions.cmm_findStringArray(frequencyTypeDayOfWeekMonth, "3"))
                            {
                                nextRunDate = CMM.Functions.DateAdd(lastRunDate, "d", 2);
                                return nextRunDate;
                            }
                            //see if there is a thur
                            if (CMM.Functions.cmm_findStringArray(frequencyTypeDayOfWeekMonth, "4"))
                            {
                                nextRunDate = CMM.Functions.DateAdd(lastRunDate, "d", 3);
                                return nextRunDate;
                            }
                            //see if there is a fri
                            if (CMM.Functions.cmm_findStringArray(frequencyTypeDayOfWeekMonth, "5"))
                            {
                                nextRunDate = CMM.Functions.DateAdd(lastRunDate, "d", 4);
                                return nextRunDate;
                            }
                            break;
                            #endregion
                        }
                        lastRunDate = Functions.DateAdd(lastRunDate, "week", 1);
                    }

                    for (int weekCounter = 1; weekCounter < weekNum; weekCounter++)
                    {

                        if (Functions.cmm_findStringArray(frequencyTypeWeek, weekCounter.ToString()))
                        {
                            #region
                            //see if there is a monnday
                            if (CMM.Functions.cmm_findStringArray(frequencyTypeDayOfWeekMonth, "1"))
                            {
                                nextRunDate = lastRunDate;
                                return nextRunDate;
                            }
                            //see if there is a tuesday
                            if (CMM.Functions.cmm_findStringArray(frequencyTypeDayOfWeekMonth, "2"))
                            {
                                nextRunDate = CMM.Functions.DateAdd(lastRunDate, "d", 1);
                                return nextRunDate;
                            }
                            //see if there is a wed
                            if (CMM.Functions.cmm_findStringArray(frequencyTypeDayOfWeekMonth, "3"))
                            {
                                nextRunDate = CMM.Functions.DateAdd(lastRunDate, "d", 2);
                                return nextRunDate;
                            }
                            //see if there is a thur
                            if (CMM.Functions.cmm_findStringArray(frequencyTypeDayOfWeekMonth, "4"))
                            {
                                nextRunDate = CMM.Functions.DateAdd(lastRunDate, "d", 3);
                                return nextRunDate;
                            }
                            //see if there is a fri
                            if (CMM.Functions.cmm_findStringArray(frequencyTypeDayOfWeekMonth, "5"))
                            {
                                nextRunDate = CMM.Functions.DateAdd(lastRunDate, "d", 4);
                                return nextRunDate;
                            }
                            break;
                            #endregion
                        }
                        lastRunDate = Functions.DateAdd(lastRunDate, "week", 1);
                    }
                    #endregion
                    break;
            }
            break;
        #endregion
        case 4: //right now
            #region
            nextRunDate = Functions.Today();
            #endregion
            break;
    }

    return nextRunDate;
}
#endregion

public static string AddOrdinalIndicatorToNumber(int number, bool includeHtml = false)
{
    string stringNumber = number.ToString();
    string ordinalValue = "";

    if (string.IsNullOrEmpty(stringNumber))
    {
        return "";
    }

    //get he first digit
    string firstNumber = Functions.cmm_right(stringNumber, 1);

    switch (firstNumber)
    {
        case "1":
                    if (number ==  11)
                    {
                        ordinalValue = "th";
                    }
                    else
                    {
                        ordinalValue = "st";
                    }
                    break;
        case "2":
                    if (number==12)
                    {
                        ordinalValue = "th";
                    }
                    else
                    {
                        ordinalValue = "nd";
                    }
                    break;
        case "3":
                    if (number == 13)
                    {
                        ordinalValue = "th";
                    }
                    else
                    {
                        ordinalValue = "rd";
                    }
                    break;
        case "4":
        case "5":
        case "6":
        case "7":
        case "8":
        case "9":
        case "0":
            ordinalValue = "th";
            break;

    }

    if (includeHtml)
    {
        ordinalValue = "<sup>" + ordinalValue + "</sup>";
    }
    string returnValue = stringNumber + ordinalValue;

    return returnValue;
}

public static string TimeZoneToProcess()
{
    //based on the time zone, decide which markets to send.
    string timeZone = "";

    DateTime dateTime = DateTime.Now;

    switch (dateTime.Hour)
    {
        case 12:    //noon
            timeZone = "EST";
            break;
        case 13:    //1pm
            timeZone = "CST";
            break;
        case 14:    //2pm
            timeZone = "MST";
            break;
        case 15:    //3pm
            timeZone = "PST";
            break;
    }

    return timeZone;
}
public static string HourlyName(int hourlyCounter)
{

    switch (hourlyCounter)
    {
        case 0:
            return "MID";
        case 1:
            return "1AM";
        case 2:
            return "2AM";
        case 3:
            return "3AM";
        case 4:
            return "4AM";
        case 5:
            return "5AM";
        case 6:
            return "6AM";
        case 7:
            return "7AM";
        case 8:
            return "8AM";
        case 9:
            return "9AM";
        case 10:
            return "10AM";
        case 11:
            return "11AM";
        case 12:
            return "NOON";
        case 13:
            return "1PM";
        case 14:
            return "2PM";
        case 15:
            return "3PM";
        case 16:
            return "4PM";
        case 17:
            return "5PM";
        case 18:
            return "6PM";
        case 19:
            return "7PM";
        case 20:
            return "8PM";
        case 21:
            return "9PM";
        case 22:
            return "10PM";
        case 23:
            return "11PM";
    }

    return "Error!";
}

} //class CMMFunctions
}	//namespcae CMM
















