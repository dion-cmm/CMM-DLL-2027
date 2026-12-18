
using System;
using System.Data;
using System.Runtime.Serialization;

namespace CMM
{
    public class MonthDay
    {       
         public string MonthDayName = "";
        public string Date = "";

        public bool ValidRecord = false;

        public MonthDay()
        {

        }

        public static MonthDay[] List()
        {
            MonthDay[] monthDayList = new MonthDay[400];
            for (int counter = 0; counter < monthDayList.Length; counter++)
            {
                monthDayList[counter] = new MonthDay();
                monthDayList[counter].ValidRecord = false;
            }

            string startDate = "1/1/2024"; //using 20024 becauseit has a Leap Year
            bool continueProcess = true;
            int dayCounter = -1;

            int indexCounter = 0;
            monthDayList[indexCounter].ValidRecord = true;
            monthDayList[indexCounter].MonthDayName = "N/A";
            monthDayList[indexCounter].Date = "";

            while (continueProcess)
            {
                dayCounter++;
                string newDate = Functions.DateAdd(startDate, "d", dayCounter);

                int monthNumber = Functions.GetMonthNumber(newDate);
                int dayNumber = Functions.GetDayOfMonth(newDate);
                int year = Functions.GetYear(newDate);

                if (year != 2024)
                {
                    continueProcess = false;
                }
                else
                {
                    string monthName = Functions.GetMonthNameAbbreviation(monthNumber, false, false);
                    string monthDayName = monthName + " " + Functions.cmm_leadingZeros(dayNumber, 2);
                    indexCounter++;
                    monthDayList[indexCounter].ValidRecord = true;
                    monthDayList[indexCounter].MonthDayName = monthDayName;
                    monthDayList[indexCounter].Date = newDate;
                }
            }

            monthDayList = Array.FindAll(monthDayList, x => x.ValidRecord);

            return monthDayList;
        }
        public static DropDownData[] DropDownList()
        {

            CMM.MonthDay[] theList = CMM.MonthDay.List();

            DropDownData[] dropDownList = new CMM.DropDownData[theList.Length];


            for (int counter = 0; counter < theList.Length; counter++)
            {
                dropDownList[counter] = new CMM.DropDownData();
                dropDownList[counter].DropDownValue = theList[counter].Date.ToString();
                dropDownList[counter].DropDownDescription = theList[counter].MonthDayName;
            }

            return dropDownList;

        }
        public static string GetMonthDayName(string date)
        {
            date = Functions.cmm_date(date);

            if (string.IsNullOrEmpty(date))
            {
                return "";

            }
            int monthNumber = Functions.GetMonthNumber(date);
            int dayOfMonth = Functions.GetDayOfMonth(date);
            string monthName = Functions.GetMonthNameAbbreviation(monthNumber, false, false);

            string monthDayName = monthName + " " + Functions.AddOrdinalIndicatorToNumber(dayOfMonth); 

            return monthDayName;
        }
    }
}
