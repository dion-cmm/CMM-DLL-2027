using System;
using System.Net;
using Renci.SshNet;
using System.IO;

namespace CMM
{
    public class ValidateReport
    {
        public int Year = 0;
        public int Month = 0;

        public bool ValidRecord = false;

        public ValidateReport()
        {

        }

        public static ValidateReport[] InitializeList(int year, int month, int numMonths)
        {
            //setup for 200
            ValidateReport[] reportList = new ValidateReport[200];

            //initialzie the 200
            for (int counter = 0; counter < reportList.Length; counter++)
            {
                reportList[counter] = new ValidateReport();
                reportList[counter].ValidRecord = false;
            }

            int currentYear = year;
            int currentMonth = month;

            int monthCounter = 0;
            int recordCounter = -1; 
            for (int counter = 0; counter < 200; counter++)
            {
                //setup the first one
                recordCounter++;
                reportList[recordCounter].Year = currentYear;
                reportList[recordCounter].Month = currentMonth;
                reportList[recordCounter].ValidRecord = true;
                monthCounter++;

                switch (currentMonth)
                {
                    case 9: //Sept ( Summer)
                        recordCounter++;
                        reportList[recordCounter].Year = currentYear;
                        reportList[recordCounter].Month = 102;
                        reportList[recordCounter].ValidRecord = true;
                        break;
                    case 12: //Fall ( December)
                        recordCounter++;
                        reportList[recordCounter].Year = currentYear;
                        reportList[recordCounter].Month = 103;
                        reportList[recordCounter].ValidRecord = true;
                        break;
                    case 3: //Winter (March)
                        recordCounter++;
                        reportList[recordCounter].Year = currentYear;
                        reportList[recordCounter].Month = 100;
                        reportList[recordCounter].ValidRecord = true;
                        break;
                    case 6: //Spring (June)
                        recordCounter++;
                        reportList[recordCounter].Year = currentYear;
                        reportList[recordCounter].Month = 101;
                        reportList[recordCounter].ValidRecord = true;
                        break;
                }

                //subrtract a month
                currentMonth--;
                if (currentMonth == 0)
                {
                    currentMonth = 13;

                    //we need to subtract a year
                    currentYear--;
                }
               
                if (monthCounter >= numMonths)
                {
                    break;
                }
            }

            //keep the good ones
            reportList = Array.FindAll(reportList, x => x.ValidRecord);

            return reportList;

        }

        public static bool IsValidReport(NielsenCalendar calendar, int reportYear, int reportMonth, int numMonths)
        {
            bool validReport = false;
            ValidateReport[] validReportList = InitializeList(calendar.BookYear, calendar.BookMonth, numMonths);


            for (int counter = 0; counter < validReportList.Length; counter++)
            {
                ValidateReport validateReport = validReportList[counter];

                if ((validateReport.Month == reportMonth) && (validateReport.Year == reportYear))
                {
                    validReport = true;
                    break;
                }
            }



            return validReport;
        }

    }
}
