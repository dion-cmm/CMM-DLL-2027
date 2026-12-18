using Azure.Identity;
using DocumentFormat.OpenXml.Bibliography;
using Microsoft.Graph;
using Microsoft.Win32.SafeHandles;
using Newtonsoft;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Runtime.ConstrainedExecution;
using System.Runtime.InteropServices;
using System.Runtime.InteropServices.ComTypes;
using System.Security;
using System.Security.Cryptography.Xml;
using System.Security.Permissions;
using System.Security.Principal;
using System.Threading.Tasks;
using System.Web.Services.Description;

namespace CMM
{
    public class Celebration
    {
        /************************************************************************/
        /* Variables */
        /************************************************************************/
        #region
        public string CelebrationMessage = "";
        bool BirthdayRecord = false;
        bool AnniversaryRecord = false;
        bool CelebrationRecord = false;
        int NumYears = 0;
        string EventDate = "";
        string AdjustEventDate = "";
        string PersonnelName = "";

        public bool ValidRecord = false;
        #endregion

        /************************************************************************/
        /* Initializer */
        /************************************************************************/
        #region
        public Celebration()
        {

        }
        #endregion

        /************************************************************************/
        /* Functions */
        /************************************************************************/
        #region
        public static Personnel[] PersonnelList()
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            Personnel[] personnelList = null;
            int counter = 0;
            string localFunction = "Celebration.PersonnelList()";
            
            try
            {
                data.StoredProcedure = "Personnel_Process";
                data.AddParam("@Type", "personnel-celebration-date-list");
                dt = data.GetData(true, localFunction);
                personnelList = new Personnel[dt.Rows.Count];
                foreach (DataRow row in dt.Rows)
                {
                    personnelList[counter] = new Personnel();
                    personnelList[counter].LoadRecord(row);
                    counter++;
                }
            }
            catch
            {

            }
            finally
            {
                data.Dispose();
            }

            return personnelList;
        }
        public static Celebration[] List(string todaysDate)
        {
            /********************************************************/
            /* variables */
            /********************************************************/
            string endDate = "";
            int recordCounter = 0;

            /********************************************************/
            /* Let's get the end date to look at */
            /********************************************************/
            #region            
            int dayOfWeek = Functions.GetDayOfWeekNumber(todaysDate);
            switch (dayOfWeek)
            {
                case DayOfWeek.DAY_OF_WEEK_FRIDAY:
                    endDate = Functions.DateAdd(todaysDate, "d", 2);
                    break;
                case DayOfWeek.DAY_OF_WEEK_SATURDAY:
                    endDate = Functions.DateAdd(todaysDate, "d", 1);
                    break;
                default:
                    endDate = todaysDate;
                    break;
            }
            #endregion

            /********************************************************/
            /* Initialize 50 records */
            /********************************************************/
            #region
            Celebration[] celebrationList = new Celebration[50];
            for (int counter = 0; counter < celebrationList.Length; counter++)
            {
                celebrationList[counter] = new Celebration();
                celebrationList[counter].ValidRecord = false;
            }
            #endregion

            /********************************************************/
            /* Get Personnel Records that have some birthda/anniversary */
            /********************************************************/
            CMM.Personnel[] personnelList = PersonnelList();

            /********************************************************/
            /* Loop through the user records and figure out what
             * records to add to the Celebration List
            /********************************************************/
            for (int counter = 0; counter < personnelList.Length; counter++)
            {
                CMM.Personnel personnel = personnelList[counter];

                /********************************************************/
                /* Make sure we have some valid dates 
                /********************************************************/
                string birthday = Functions.cmm_date(personnel.Birthday);
                string workAnniversary = Functions.cmm_date(personnel.WorkAnniversary);
                string otherCelebrationDate = Functions.cmm_date(personnel.OtherCelebrationDate);

                /********************************************************/
                /* if we have a valid birthday
                /********************************************************/
                if (!string.IsNullOrEmpty(birthday))
                {
                    /********************************************************/
                    /* convert date to current year
                    /********************************************************/
                    int birthdayMonth = Functions.GetMonthNumber(birthday);
                    int birthdayDay = Functions.GetDayOfMonth(birthday);
                    string convertBirthday = birthdayMonth + "/" + birthdayDay + "/" + Functions.GetYear(todaysDate);

                    /****************************************************************************/
                    /* see if the converted date is between the valid date range */
                    /* if so, then add it to the celebration list /
                    /****************************************************************************/
                    bool birthdayValid = Functions.DateBetweenDates(todaysDate, endDate, convertBirthday);
                    if (birthdayValid)
                    {
                        recordCounter++;
                        celebrationList[recordCounter] = new Celebration();
                        celebrationList[recordCounter].ValidRecord = true;
                        celebrationList[recordCounter].BirthdayRecord = true;
                        celebrationList[recordCounter].EventDate = birthday;
                        celebrationList[recordCounter].AdjustEventDate = Functions.cmm_date(convertBirthday, true, true);
                        celebrationList[recordCounter].PersonnelName = personnel.Name;
                    }
                }

                /********************************************************/
                /* if we have a valid Anniversary
                /********************************************************/
                if (!string.IsNullOrEmpty(workAnniversary))
                {
                    /********************************************************/
                    /* convert date to current year
                    /********************************************************/
                    int anniversaryMonth = Functions.GetMonthNumber(workAnniversary);
                    int anniversaryDay = Functions.GetDayOfMonth(workAnniversary);
                    string convertAnniversary = anniversaryMonth + "/" + anniversaryDay + "/" + Functions.GetYear(todaysDate);

                    /****************************************************************************/
                    /* see if the converted date is between the valid date range */
                    /* if so, then add it to the celebration list /
                    /****************************************************************************/
                    bool workAnniversaryValid = Functions.DateBetweenDates(todaysDate, endDate, convertAnniversary);
                    if (workAnniversaryValid)
                    {

                        recordCounter++;
                        celebrationList[recordCounter] = new Celebration();
                        celebrationList[recordCounter].ValidRecord = true;
                        celebrationList[recordCounter].AnniversaryRecord = true;
                        celebrationList[recordCounter].EventDate = workAnniversary;
                        celebrationList[recordCounter].AdjustEventDate = Functions.cmm_date(convertAnniversary,true,true);
                        celebrationList[recordCounter].PersonnelName = personnel.Name;
                    }
                }


                /********************************************************/
                /* if we have a valid Anniversary
                /********************************************************/
                if (!string.IsNullOrEmpty(otherCelebrationDate))
                {
                    /********************************************************/
                    /* convert date to current year
                    /********************************************************/
                    int celebrationMonth = Functions.GetMonthNumber(otherCelebrationDate);
                    int celebrationDay = Functions.GetDayOfMonth(otherCelebrationDate);
                    string convertCelebrationDate = celebrationMonth + "/" + celebrationDay + "/" + Functions.GetYear(todaysDate);

                    /****************************************************************************/
                    /* see if the converted date is between the valid date range */
                    /* if so, then add it to the celebration list /
                    /****************************************************************************/
                    bool celebrationValid = Functions.DateBetweenDates(todaysDate, endDate, convertCelebrationDate);
                    if (celebrationValid)
                    {
                        recordCounter++;
                        celebrationList[recordCounter] = new Celebration();
                        celebrationList[recordCounter].ValidRecord = true;
                        celebrationList[recordCounter].CelebrationRecord = true;
                        celebrationList[recordCounter].EventDate = birthday;
                        celebrationList[recordCounter].AdjustEventDate = Functions.cmm_date(convertCelebrationDate, true, true);
                        celebrationList[recordCounter].PersonnelName = personnel.Name;
                        celebrationList[recordCounter].CelebrationMessage = personnel.OtherCelebrationMessage;
                    }
                }

            }

            /********************************************************/
            /* filter out the valid records to only have the the */
            /* need Celebrate List */
            /********************************************************/
            celebrationList = Array.FindAll(celebrationList, x => x.ValidRecord== true);

            /********************************************************/
            /* Sort list by date, so earliest is first
            /********************************************************/
            Array.Sort(celebrationList, delegate (Celebration x, Celebration y) { return x.AdjustEventDate.CompareTo(y.AdjustEventDate); });

            /********************************************************/
            /* return list */
            /********************************************************/
            return celebrationList;
        }
        public static string GetCelebrationMessages(bool isIntranet = false)
        {
            /************************************************************************/
            /* Variables and initialize values
            /************************************************************************/
            string celebrationMessage = "";
            string todaysDate = Functions.Today();
            bool showTodayHeader = false;
            bool showUpcomingHeader = false;

            /************************************************************************/
            /* Get list of valid celebrations
            /************************************************************************/
            Celebration[] celebrationList = List(todaysDate);

            /************************************************************************/
            /* loop through the celebration list and build the message string
            /************************************************************************/
            for (int counter = 0; counter < celebrationList.Length; counter++)
            {
                /************************************************************************/
                //refernce to the record
                /************************************************************************/
                CMM.Celebration celebration = celebrationList[counter];

                /************************************************************************/
                //initialize variables
                /************************************************************************/
                string currentCelebrationMessage = "";
                string upcomingDateMessage = "";

                /************************************************************************/
                //compute # of years since event
                /************************************************************************/
                int eventYear = Functions.GetYear(celebration.EventDate);
                int currentYear = Functions.GetYear(todaysDate);
                int numYears = currentYear - eventYear;

                /************************************************************************/
                //get the ordinal value of the number of years
                /************************************************************************/
                string yearsWithOrdinalValue = Functions.AddOrdinalIndicatorToNumber(numYears, true);

                /************************************************************************/
                //if it's not the current date, then add the upcoming date, and the 
                //COMING SOON header
                /************************************************************************/
                if (Functions.cmm_date(celebration.AdjustEventDate) != Functions.cmm_date(todaysDate))
                {

                    /************************************************************************/
                    //figure out how to write out future date
                    /************************************************************************/
                    string dateDifferenceMonthName = Functions.GetMonthNameAbbreviation(celebration.EventDate,false, false);
                    int dateDiffDayOfMonth = Functions.GetDayOfMonth(celebration.EventDate);
                    string ordinalDayOfMonth = Functions.AddOrdinalIndicatorToNumber(dateDiffDayOfMonth, true);
                    if (isIntranet)
                    {
                        upcomingDateMessage = " | " + dateDifferenceMonthName + " " + ordinalDayOfMonth;
                    }
                    else
                    {
                        upcomingDateMessage = "<br>" + dateDifferenceMonthName + " " + ordinalDayOfMonth;
                    }

                    /************************************************************************/
                    //if header hasn't been displayed yet
                    /************************************************************************/
                    if (!showUpcomingHeader)
                    {                        
                        showUpcomingHeader = true;
                    }
                }
                else
                {
                    //NOT USING
                    if (!showTodayHeader)
                    {
                        //currentCelebrationMessage += "TODAY<hr>";
                        showTodayHeader = true;
                    }
                }

                /************************************************************************/
                //Depending on the Celebration Type, write out the message
                /************************************************************************/
                #region
                if (celebration.BirthdayRecord)
                {
                    if (isIntranet)
                    {
                        currentCelebrationMessage += "Happy Birthday - " + celebration.PersonnelName + upcomingDateMessage;
                    }
                    else
                    {
                        currentCelebrationMessage += "Happy Birthday<br>" + celebration.PersonnelName + upcomingDateMessage;
                    }
                }

                if (celebration.AnniversaryRecord)
                {
                    if (isIntranet)
                    {
                        currentCelebrationMessage += "Happy " + yearsWithOrdinalValue + " Work Anniversary - " + celebration.PersonnelName + upcomingDateMessage;
                    }
                    else
                    {
                        currentCelebrationMessage += "Happy " + yearsWithOrdinalValue + " Work Anniversary<br>" + celebration.PersonnelName + upcomingDateMessage;
                    }
                }

                if (celebration.CelebrationRecord)
                {
                    currentCelebrationMessage = celebration.CelebrationMessage;
                }


                #endregion


                /************************************************************************/
                //if it's not the first message, then we want to put a line 
                /************************************************************************/
                if (!string.IsNullOrEmpty(celebrationMessage))
                {
                    celebrationMessage += "<hr>";
                }

                /************************************************************************/
                //Add to the Master Message
                /************************************************************************/
                celebrationMessage += currentCelebrationMessage;
            }


            /************************************************************************/
            /* return message */
            /************************************************************************/
            return celebrationMessage;

        }
        
        #endregion


    }
}