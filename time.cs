

using System;

namespace CMM
{
    public class TimePicker
    {
        public string TimeOfDay = "";

        public TimePicker()
        {

        }

        public static CMM.TimePicker[] List(bool useMinutes)
        {
            CMM.TimePicker[] theList = null;

            DateTime dateTime = new DateTime(2026, 1, 1, 0, 0, 0);

            if (useMinutes)
            {
                theList = new CMM.TimePicker[1440];

                for (int counter = 0; counter < theList.Length; counter++)
                {
                    DateTime newDateTime = dateTime.AddMinutes(counter);

                    string writeTime = newDateTime.ToShortTimeString();
                    theList[counter] = new TimePicker();
                    theList[counter].TimeOfDay = writeTime;

                }
            }
            else
            {
                theList = new CMM.TimePicker[96];

                for (int counter = 0; counter < theList.Length; counter++)
                {
                    int addMinutes = counter * 15;
                    DateTime newDateTime = dateTime.AddMinutes(addMinutes);

                    string writeTime = newDateTime.ToShortTimeString();
                    theList[counter] = new TimePicker();
                    theList[counter].TimeOfDay = writeTime;

                }
            }
            
            

            return theList;

        }
        public static DropDownData[] DropDownList(CMM.TimePicker[] timeList, bool includeBlank = false)
        {
            DropDownData[] dropDownList = new CMM.DropDownData[timeList.Length];
            int optionCounter = -1;

            if (includeBlank)
            {
                dropDownList = new CMM.DropDownData[timeList.Length + 1];
                optionCounter++;
                dropDownList[optionCounter] = new CMM.DropDownData();
                dropDownList[optionCounter].DropDownValue = "";
                dropDownList[optionCounter].DropDownDescription = "-- N/A --";
            }

            for (int counter = 0; counter < timeList.Length; counter++)
            {
                optionCounter++;
                dropDownList[optionCounter] = new CMM.DropDownData();
                dropDownList[optionCounter].DropDownValue = timeList[counter].TimeOfDay.ToString();
                dropDownList[optionCounter].DropDownDescription = timeList[counter].TimeOfDay;
            }

            return dropDownList;

        }
       
    }
}
