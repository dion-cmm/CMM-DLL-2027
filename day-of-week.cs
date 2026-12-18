

namespace CMM
{
    public class DayOfWeek
    {
        public const int REPORT_STATUS_TOTAL_OPTIONS = 8;

        public const int DAY_OF_WEEK_NONE = 0;
        public const int DAY_OF_WEEK_SATURDAY = 1;
        public const int DAY_OF_WEEK_SUNDAY = 2;
        public const int DAY_OF_WEEK_MONDAY = 3;
        public const int DAY_OF_WEEK_TUESDAY = 4;
        public const int DAY_OF_WEEK_WEDNESDAY = 5;
        public const int DAY_OF_WEEK_THURSDAY = 6;
        public const int DAY_OF_WEEK_FRIDAY = 7;

        public int DayOfWeekID = 0;
         public string DayOfWeekName = "";

        public DayOfWeek()
        {

        }

        public static CMM.DayOfWeek[] List()
        {
            CMM.DayOfWeek[] theList = new CMM.DayOfWeek[REPORT_STATUS_TOTAL_OPTIONS];

            theList[0] = new CMM.DayOfWeek();
            theList[0].DayOfWeekID = DAY_OF_WEEK_NONE;
            theList[0].DayOfWeekName = GetDayOfWeekName(theList[0].DayOfWeekID);

            theList[1] = new CMM.DayOfWeek();
            theList[1].DayOfWeekID = DAY_OF_WEEK_SATURDAY;
            theList[1].DayOfWeekName = GetDayOfWeekName(theList[1].DayOfWeekID);

            theList[2] = new CMM.DayOfWeek();
            theList[2].DayOfWeekID = DAY_OF_WEEK_SUNDAY;
            theList[2].DayOfWeekName = GetDayOfWeekName(theList[2].DayOfWeekID);

            theList[3] = new CMM.DayOfWeek();
            theList[3].DayOfWeekID = DAY_OF_WEEK_MONDAY;
            theList[3].DayOfWeekName = GetDayOfWeekName(theList[3].DayOfWeekID);

            theList[4] = new CMM.DayOfWeek();
            theList[4].DayOfWeekID = DAY_OF_WEEK_TUESDAY;
            theList[4].DayOfWeekName = GetDayOfWeekName(theList[4].DayOfWeekID);

            theList[5] = new CMM.DayOfWeek();
            theList[5].DayOfWeekID = DAY_OF_WEEK_WEDNESDAY;
            theList[5].DayOfWeekName = GetDayOfWeekName(theList[5].DayOfWeekID);

            theList[6] = new CMM.DayOfWeek();
            theList[6].DayOfWeekID = DAY_OF_WEEK_THURSDAY;
            theList[6].DayOfWeekName = GetDayOfWeekName(theList[6].DayOfWeekID);

            theList[7] = new CMM.DayOfWeek();
            theList[7].DayOfWeekID = DAY_OF_WEEK_FRIDAY;
            theList[7].DayOfWeekName = GetDayOfWeekName(theList[7].DayOfWeekID);
            

            return theList;

        }
        public static DropDownData[] DropDownList()
        {

            CMM.DayOfWeek[] theList = CMM.DayOfWeek.List();

            DropDownData[] dropDownList = new CMM.DropDownData[theList.Length];


            for (int counter = 0; counter < theList.Length; counter++)
            {
                dropDownList[counter] = new CMM.DropDownData();
                dropDownList[counter].DropDownValue = theList[counter].DayOfWeekID.ToString();
                dropDownList[counter].DropDownDescription = theList[counter].DayOfWeekName;
            }

            return dropDownList;

        }
        public static string GetDayOfWeekName(int dayOfWeekID)
        {
            switch (dayOfWeekID)
            {
                case DAY_OF_WEEK_NONE:
                    return "None";
                case DAY_OF_WEEK_MONDAY:
                    return "Monday";
                case DAY_OF_WEEK_TUESDAY:
                    return "Tuesday";
                case DAY_OF_WEEK_WEDNESDAY:
                    return "Wednesday";
                case DAY_OF_WEEK_THURSDAY:
                    return "Thursday";
                case DAY_OF_WEEK_FRIDAY:
                    return "Friday";
                case DAY_OF_WEEK_SATURDAY:
                    return "Saturday";
                case DAY_OF_WEEK_SUNDAY:
                    return "Sunday";               
            }

            return "N/A";
        }
    }
}
