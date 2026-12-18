
namespace CMM
{
    public class FrequencyRun
    {
       /********************************************************/
        public const int FREQUENCY_TYPE_NONE = 0;
        public const int FREQUENCY_TYPE_ONETIME = 1;
        public const int FREQUENCY_TYPE_EVERY_WEEK = 2;
        public const int FREQUENCY_TYPE_EVERY_MONTH = 3;
        public const int FREQUENCY_TYPE_NOW = 4;
        public const int FREQUENCY_TYPE_NEW_PROJECTS = 5;
        public const int FREQUENCY_TYPE_NEW_TAA = 6;
        public const int FREQUENCY_TYPE_OMT_SORT = 7;
        public const int FREQUENCY_TYPE_NEW_NIELSEN_DATA = 8;

        /********************************************************/


        //frequencdy/report status
        public int FrequencyType = 0; // 0 = None; 1 = Now; 2=EveryWeek; 3:EveryMonth; 4-When new Book
        public int FrequencyTypeSub = 0;
        public string FrequencyTypeDayOfMonth = "";
        public string FrequencyTypeDayOfWeek = "";
        public string FrequencyTypeMonthDayOfWeek = "";
        public int FrequencyTypeEverWeekNum = 0;
        public string FrequencyTypeWeek = "";
        public bool FrequencyTypeCreateNow = false;
        public string FrequencyNextRunDate = "";
        public string FrequencyLastRunDate = "";
   //DION_DELETE     public bool WaitForSpinsProcessToRun = false;

        public string FrequencyMessages = "";

       // public int WaitForTAAFormat = 0;


        //     public string LastRunDate = "";
        //    public string NextRunDate = "";

        public FrequencyRun() { }


        public static FrequencyRun ComputeNextRunDate(CMM.SongsToBeAddedSurveyRequest songsToBeAddedSurveyRequest)
        {
            CMM.FrequencyRun frequencyRun = new FrequencyRun();

            frequencyRun.FrequencyType = songsToBeAddedSurveyRequest.FrequencyType;
            frequencyRun.FrequencyTypeSub = songsToBeAddedSurveyRequest.FrequencyTypeSub;
            frequencyRun.FrequencyTypeDayOfMonth = songsToBeAddedSurveyRequest.FrequencyTypeDayOfMonth;
            frequencyRun.FrequencyTypeDayOfWeek = songsToBeAddedSurveyRequest.FrequencyTypeDayOfWeek;
            frequencyRun.FrequencyTypeMonthDayOfWeek = songsToBeAddedSurveyRequest.FrequencyTypeMonthDayOfWeek;
            frequencyRun.FrequencyTypeEverWeekNum = songsToBeAddedSurveyRequest.FrequencyTypeEverWeekNum;
            frequencyRun.FrequencyTypeWeek = songsToBeAddedSurveyRequest.FrequencyTypeWeek;
            frequencyRun.FrequencyTypeCreateNow = songsToBeAddedSurveyRequest.FrequencyTypeCreateNow;
            frequencyRun.FrequencyNextRunDate = songsToBeAddedSurveyRequest.FrequencyNextRunDate;
            frequencyRun.FrequencyLastRunDate = songsToBeAddedSurveyRequest.FrequencyLastRunDate;

            frequencyRun.ComputeNextRunDate();

            return frequencyRun;
        }
        public static FrequencyRun ComputeNextRunDate(CMM.ResearchAnalystReport researchAnalystReport)
        {
            CMM.FrequencyRun frequencyRun = new FrequencyRun();

            frequencyRun.FrequencyType = researchAnalystReport.FrequencyType;
            frequencyRun.FrequencyTypeSub = researchAnalystReport.FrequencyTypeSub;
            frequencyRun.FrequencyTypeDayOfMonth = researchAnalystReport.FrequencyTypeDayOfMonth;
            frequencyRun.FrequencyTypeDayOfWeek = researchAnalystReport.FrequencyTypeDayOfWeek;
            frequencyRun.FrequencyTypeMonthDayOfWeek = researchAnalystReport.FrequencyTypeMonthDayOfWeek;
            frequencyRun.FrequencyTypeEverWeekNum = researchAnalystReport.FrequencyTypeEverWeekNum;
            frequencyRun.FrequencyTypeWeek = researchAnalystReport.FrequencyTypeWeek;
            frequencyRun.FrequencyTypeCreateNow = researchAnalystReport.FrequencyTypeCreateNow;
            frequencyRun.FrequencyNextRunDate = researchAnalystReport.FrequencyNextRunDate;
            frequencyRun.FrequencyLastRunDate = researchAnalystReport.FrequencyLastRunDate;

            frequencyRun.ComputeNextRunDate();
            return frequencyRun;
        }

        

        public void ComputeNextRunDate()
        {
            

            switch (this.FrequencyType)
            {
                case FREQUENCY_TYPE_NONE:
                    #region
                    this.FrequencyNextRunDate = "";
                    break;
                    #endregion
                case FREQUENCY_TYPE_ONETIME:
                    #region
                    this.FrequencyNextRunDate = CMM.Functions.Today();

                    return;               
                    #endregion
                case FREQUENCY_TYPE_EVERY_WEEK:
                    #region
                    //we need a starting point
                    if (string.IsNullOrEmpty(this.FrequencyLastRunDate))
                    {
                        this.FrequencyLastRunDate = CMM.Functions.Today();
                    }
                    //what is
                    //get the day of the week
                    int dayofweek = CMM.Functions.GetDayOfWeekNumber(this.FrequencyLastRunDate);
                    switch (dayofweek)
                    {
                        case CMM.Globals.DAY_OF_WEEK_MONDAY://if it's monday\
                            #region
                            //see if there is a tuesday
                            if (CMM.Functions.cmm_findStringArray(this.FrequencyTypeDayOfWeek, "2"))
                            {
                                this.FrequencyNextRunDate = CMM.Functions.DateAdd(this.FrequencyLastRunDate, "d", 1);                               
                                return ;
                            }
                            //see if there is a wed
                            if (CMM.Functions.cmm_findStringArray(this.FrequencyTypeDayOfWeek, "3"))
                            {
                                this.FrequencyNextRunDate = CMM.Functions.DateAdd(this.FrequencyLastRunDate, "d", 2);
                              
                                return;
                            }
                            //see if there is a thur
                            if (CMM.Functions.cmm_findStringArray(this.FrequencyTypeDayOfWeek, "4"))
                            {
                                this.FrequencyNextRunDate = CMM.Functions.DateAdd(this.FrequencyLastRunDate, "d", 3);
                               
                                return;
                            }
                            //see if there is a fri
                            if (CMM.Functions.cmm_findStringArray(this.FrequencyTypeDayOfWeek, "5"))
                            {
                                this.FrequencyNextRunDate = CMM.Functions.DateAdd(this.FrequencyLastRunDate, "d", 4);
                               
                                return;
                            }
                            break;
                        #endregion
                        case CMM.Globals.DAY_OF_WEEK_TUESDAY://if it's tuedsay
                            #region                           
                            //see if there is a wed
                            if (CMM.Functions.cmm_findStringArray(this.FrequencyTypeDayOfWeek, "3"))
                            {
                                this.FrequencyNextRunDate = CMM.Functions.DateAdd(this.FrequencyLastRunDate, "d", 1);
                                return;
                            }
                            //see if there is a thur
                            if (CMM.Functions.cmm_findStringArray(this.FrequencyTypeDayOfWeek, "4"))
                            {
                                this.FrequencyNextRunDate = CMM.Functions.DateAdd(this.FrequencyLastRunDate, "d", 2);
                                return ;
                            }
                            //see if there is a fri
                            if (CMM.Functions.cmm_findStringArray(this.FrequencyTypeDayOfWeek, "5"))
                            {
                                this.FrequencyNextRunDate = CMM.Functions.DateAdd(this.FrequencyLastRunDate, "d", 3);
                                return ;
                            }
                            break;
                        #endregion
                        case CMM.Globals.DAY_OF_WEEK_WEDNESDAY://if it's wed
                            #region                                                      
                            //see if there is a thur
                            if (CMM.Functions.cmm_findStringArray(this.FrequencyTypeDayOfWeek, "4"))
                            {
                                this.FrequencyNextRunDate = CMM.Functions.DateAdd(this.FrequencyLastRunDate, "d", 1);
                                return ;
                            }
                            //see if there is a fri
                            if (CMM.Functions.cmm_findStringArray(this.FrequencyTypeDayOfWeek, "5"))
                            {
                                this.FrequencyNextRunDate = CMM.Functions.DateAdd(this.FrequencyLastRunDate, "d", 2);
                                return ;
                            }
                            break;
                        #endregion
                        case CMM.Globals.DAY_OF_WEEK_THURSDAY://if it's thur
                            #region                                                                                
                            //see if there is a fri
                            if (CMM.Functions.cmm_findStringArray(this.FrequencyTypeDayOfWeek, "5"))
                            {
                                this.FrequencyNextRunDate = CMM.Functions.DateAdd(this.FrequencyLastRunDate, "d", 1);
                                return ;
                            }
                            break;
                        #endregion
                        case CMM.Globals.DAY_OF_WEEK_FRIDAY: //if it's frid
                            this.FrequencyLastRunDate = CMM.Functions.DateAdd(this.FrequencyLastRunDate, "d", 0);//add twodays to get to the next wek
                            this.FrequencyLastRunDate = CMM.Functions.cmm_mondaysDate(this.FrequencyLastRunDate);
                            break;
                        case CMM.Globals.DAY_OF_WEEK_SATURDAY: //saturd
                            this.FrequencyLastRunDate = CMM.Functions.DateAdd(this.FrequencyLastRunDate, "d", -1);//add twodays to get to the next wek
                            this.FrequencyLastRunDate = CMM.Functions.cmm_mondaysDate(this.FrequencyLastRunDate);
                            break;
                        default:    //sunday
                            this.FrequencyLastRunDate = CMM.Functions.DateAdd(this.FrequencyLastRunDate, "d", -2);//add twodays to get to the next wek
                            this.FrequencyLastRunDate = CMM.Functions.cmm_mondaysDate(this.FrequencyLastRunDate);
                            break;
                    }
                    //if we get this far there was no more during the current week
                    //let's get the monday date
                    this.FrequencyLastRunDate = CMM.Functions.cmm_mondaysDate(this.FrequencyLastRunDate);

                    //let's add number of weeks
                    this.FrequencyLastRunDate = CMM.Functions.DateAdd(this.FrequencyLastRunDate, "w", this.FrequencyTypeEverWeekNum);

                    //now look for each day of the week and find the next one
                    #region
                    //see if there is a monday
                    if (CMM.Functions.cmm_findStringArray(this.FrequencyTypeDayOfWeek, "1"))
                    {
                        this.FrequencyNextRunDate = this.FrequencyLastRunDate;
                        return;
                    }
                    //see if there is a tuesday
                    if (CMM.Functions.cmm_findStringArray(this.FrequencyTypeDayOfWeek, "2"))
                    {
                        this.FrequencyNextRunDate = CMM.Functions.DateAdd(this.FrequencyLastRunDate, "d", 1);
                        return;
                    }
                    //see if there is a wed
                    if (CMM.Functions.cmm_findStringArray(this.FrequencyTypeDayOfWeek, "3"))
                    {
                        this.FrequencyNextRunDate = CMM.Functions.DateAdd(this.FrequencyLastRunDate, "d", 2);
                        return;
                    }
                    //see if there is a thur
                    if (CMM.Functions.cmm_findStringArray(this.FrequencyTypeDayOfWeek, "4"))
                    {
                        this.FrequencyNextRunDate = CMM.Functions.DateAdd(this.FrequencyLastRunDate, "d", 3);
                        return;
                    }
                    //see if there is a fri
                    if (CMM.Functions.cmm_findStringArray(this.FrequencyTypeDayOfWeek, "5"))
                    {
                        this.FrequencyNextRunDate = CMM.Functions.DateAdd(this.FrequencyLastRunDate, "d", 4);
                        return;
                    }
                    #endregion
                    break;
                #endregion
                case FREQUENCY_TYPE_EVERY_MONTH:
                    //we need a starting point
                    if (string.IsNullOrEmpty(this.FrequencyLastRunDate))
                    {
                        this.FrequencyLastRunDate = CMM.Functions.Yesterday();
                    }
                    #region
                    switch (this.FrequencyTypeSub)
                    {
                        case 1: //specific days
                            #region
                            //ge the day of the month whenn report last ru
                 
                            //get today
                            string todaysDate = Functions.Today();

                            bool foundDate = false;
                            for (int dayCounter = 0; dayCounter <= 32; dayCounter++)
                            {
                                if (foundDate)
                                {
                                    break;
                                }
                                //find the next day in the calendar
                                string checkDate = Functions.cmm_date(Functions.DateAdd(todaysDate, "d", dayCounter++));

                                if (checkDate != Functions.cmm_date(this.FrequencyLastRunDate))
                                {


                                    //get the day of the month
                                    int dayOfMonth = Functions.GetDayOfMonth(checkDate);

                                    //see if it matches on off the days
                                    string[] dayOfMonthArray = Functions.Split(this.FrequencyTypeDayOfMonth);

                                    for (int requestCounter = 0; requestCounter < dayOfMonthArray.Length; requestCounter++)
                                    {
                                        int requestDayOfMonth = Functions.cmm_cint(dayOfMonthArray[requestCounter]);
                                        if (requestDayOfMonth > 0)
                                        {
                                            if (dayOfMonth == requestDayOfMonth)
                                            {
                                                this.FrequencyNextRunDate = checkDate;
                                                foundDate = true;
                                                break;
                                            }
                                        }
                                    }
                                }
                            }


                            if (CMM.Functions.cmm_findStringArray(this.FrequencyTypeDayOfMonth, "99"))
                            {
                                string lastDayOfMonth = Functions.cmm_lastDayOfMonth(todaysDate);

                                string lastRunDate = Functions.cmm_date(this.FrequencyLastRunDate);

                                //if they are the same, then we nee to move ot the next month
                                if (lastDayOfMonth == lastRunDate)
                                {
                                    lastRunDate = Functions.DateAdd(lastRunDate, "d", 1);
                                    lastDayOfMonth = Functions.cmm_lastDayOfMonth(lastRunDate);
                                }
                                else
                                {


                                    if (foundDate)
                                    {
                                        int currentMonth = Functions.GetMonthNumber(todaysDate);
                                        int runMonth = Functions.GetMonthNumber(this.FrequencyNextRunDate);
                                        if (currentMonth != runMonth)
                                        {
                                            this.FrequencyNextRunDate = lastDayOfMonth;
                                        }
                                    }
                                    else
                                    {
                                        this.FrequencyNextRunDate = lastDayOfMonth;
                                    }
                                }
                                return;

                            }
                            #endregion
                            break;
                        case 2://every/week
                            #region
                            int weekNum = Functions.WeekOfMonth(this.FrequencyLastRunDate);
                            int dayofweek2 = CMM.Functions.GetDayOfWeekNumber(this.FrequencyLastRunDate);
                            switch (dayofweek2)
                            {
                                case 1://if it's monday\
                                    #region
                                    //see if there is a tuesday
                                    if (CMM.Functions.cmm_findStringArray(this.FrequencyTypeMonthDayOfWeek, "2"))
                                    {
                                        this.FrequencyNextRunDate = CMM.Functions.DateAdd(this.FrequencyLastRunDate, "d", 1);
                                        return;
                                    }
                                    //see if there is a wed
                                    if (CMM.Functions.cmm_findStringArray(this.FrequencyTypeMonthDayOfWeek, "3"))
                                    {
                                        this.FrequencyNextRunDate = CMM.Functions.DateAdd(this.FrequencyLastRunDate, "d", 2);
                                        return;
                                    }
                                    //see if there is a thur
                                    if (CMM.Functions.cmm_findStringArray(this.FrequencyTypeMonthDayOfWeek, "4"))
                                    {
                                        this.FrequencyNextRunDate = CMM.Functions.DateAdd(this.FrequencyLastRunDate, "d", 3);
                                        return;
                                    }
                                    //see if there is a fri
                                    if (CMM.Functions.cmm_findStringArray(this.FrequencyTypeMonthDayOfWeek, "5"))
                                    {
                                        this.FrequencyNextRunDate = CMM.Functions.DateAdd(this.FrequencyLastRunDate, "d", 4);
                                        return;
                                    }
                                    break;
                                #endregion
                                case 2://if it's tuedsay
                                    #region                           
                                    //see if there is a wed
                                    if (CMM.Functions.cmm_findStringArray(this.FrequencyTypeMonthDayOfWeek, "3"))
                                    {
                                        this.FrequencyNextRunDate = CMM.Functions.DateAdd(this.FrequencyLastRunDate, "d", 1);
                                        return;

                                    }
                                    //see if there is a thur
                                    if (CMM.Functions.cmm_findStringArray(this.FrequencyTypeMonthDayOfWeek, "4"))
                                    {
                                        this.FrequencyNextRunDate = CMM.Functions.DateAdd(this.FrequencyLastRunDate, "d", 2);
                                        return;

                                    }
                                    //see if there is a fri
                                    if (CMM.Functions.cmm_findStringArray(this.FrequencyTypeMonthDayOfWeek, "5"))
                                    {
                                        this.FrequencyNextRunDate = CMM.Functions.DateAdd(this.FrequencyLastRunDate, "d", 3);
                                        return;

                                    }
                                    break;
                                #endregion
                                case 3://if it's wed
                                    #region                                                      
                                    //see if there is a thur
                                    if (CMM.Functions.cmm_findStringArray(this.FrequencyTypeMonthDayOfWeek, "4"))
                                    {
                                        this.FrequencyNextRunDate = CMM.Functions.DateAdd(this.FrequencyLastRunDate, "d", 1);
                                        return;

                                    }
                                    //see if there is a fri
                                    if (CMM.Functions.cmm_findStringArray(this.FrequencyTypeMonthDayOfWeek, "5"))
                                    {
                                        this.FrequencyNextRunDate = CMM.Functions.DateAdd(this.FrequencyLastRunDate, "d", 2);
                                        return;

                                    }
                                    break;
                                #endregion
                                case 4://if it's thur
                                    #region                                                                                
                                    //see if there is a fri
                                    if (CMM.Functions.cmm_findStringArray(this.FrequencyTypeMonthDayOfWeek, "5"))
                                    {
                                        this.FrequencyNextRunDate = CMM.Functions.DateAdd(this.FrequencyLastRunDate, "d", 1);
                                        return;
                                    }
                                    break;
                                #endregion
                                default: //fri/sat/sund - add three days and then get mondays date
                                    #region
                                    this.FrequencyLastRunDate = CMM.Functions.DateAdd(this.FrequencyLastRunDate, "d", 3);
                                    this.FrequencyLastRunDate = CMM.Functions.cmm_mondaysDate(this.FrequencyLastRunDate);
                                    #endregion
                                    break;

                            }

                            this.FrequencyLastRunDate = CMM.Functions.cmm_mondaysDate(this.FrequencyLastRunDate);
                            weekNum++;
                            for (int weekCounter = weekNum; weekCounter <= 5; weekCounter++)
                            {

                                if (Functions.cmm_findStringArray(this.FrequencyTypeWeek, weekCounter.ToString()))
                                {
                                    #region
                                    //see if there is a monnday
                                    if (CMM.Functions.cmm_findStringArray(this.FrequencyTypeMonthDayOfWeek, "1"))
                                    {
                                        this.FrequencyNextRunDate = this.FrequencyLastRunDate;
                                        return;
                                    }
                                    //see if there is a tuesday
                                    if (CMM.Functions.cmm_findStringArray(this.FrequencyTypeMonthDayOfWeek, "2"))
                                    {
                                        this.FrequencyNextRunDate = CMM.Functions.DateAdd(this.FrequencyLastRunDate, "d", 1);
                                        return;
                                    }
                                    //see if there is a wed
                                    if (CMM.Functions.cmm_findStringArray(this.FrequencyTypeMonthDayOfWeek, "3"))
                                    {
                                        this.FrequencyNextRunDate = CMM.Functions.DateAdd(this.FrequencyLastRunDate, "d", 2);
                                        return;
                                    }
                                    //see if there is a thur
                                    if (CMM.Functions.cmm_findStringArray(this.FrequencyTypeMonthDayOfWeek, "4"))
                                    {
                                        this.FrequencyNextRunDate = CMM.Functions.DateAdd(this.FrequencyLastRunDate, "d", 3);
                                        return ;
                                    }
                                    //see if there is a fri
                                    if (CMM.Functions.cmm_findStringArray(this.FrequencyTypeMonthDayOfWeek, "5"))
                                    {
                                        this.FrequencyNextRunDate = CMM.Functions.DateAdd(this.FrequencyLastRunDate, "d", 4);
                                        return;
                                    }
                                    break;
                                    #endregion
                                }
                                this.FrequencyLastRunDate = Functions.DateAdd(this.FrequencyLastRunDate, "week", 1);
                            }

                            for (int weekCounter = 1; weekCounter < weekNum; weekCounter++)
                            {

                                if (Functions.cmm_findStringArray(this.FrequencyTypeWeek, weekCounter.ToString()))
                                {
                                    #region
                                    //see if there is a monnday
                                    if (CMM.Functions.cmm_findStringArray(this.FrequencyTypeMonthDayOfWeek, "1"))
                                    {
                                        this.FrequencyNextRunDate = this.FrequencyLastRunDate;
                                        return;
                                    }
                                    //see if there is a tuesday
                                    if (CMM.Functions.cmm_findStringArray(this.FrequencyTypeMonthDayOfWeek, "2"))
                                    {
                                        this.FrequencyNextRunDate = CMM.Functions.DateAdd(this.FrequencyLastRunDate, "d", 1);
                                        return;
                                    }
                                    //see if there is a wed
                                    if (CMM.Functions.cmm_findStringArray(this.FrequencyTypeMonthDayOfWeek, "3"))
                                    {
                                        this.FrequencyNextRunDate = CMM.Functions.DateAdd(this.FrequencyLastRunDate, "d", 2);
                                        return;
                                    }
                                    //see if there is a thur
                                    if (CMM.Functions.cmm_findStringArray(this.FrequencyTypeMonthDayOfWeek, "4"))
                                    {
                                        this.FrequencyNextRunDate = CMM.Functions.DateAdd(this.FrequencyLastRunDate, "d", 3);
                                        return;
                                    }
                                    //see if there is a fri
                                    if (CMM.Functions.cmm_findStringArray(this.FrequencyTypeMonthDayOfWeek, "5"))
                                    {
                                        this.FrequencyNextRunDate = CMM.Functions.DateAdd(this.FrequencyLastRunDate, "d", 4);
                                        return;
                                    }
                                    break;
                                    #endregion
                                }
                                this.FrequencyLastRunDate = Functions.DateAdd(this.FrequencyLastRunDate, "week", 1);
                            }
                            #endregion
                            break;
                    }
                    break;
                #endregion
                case FREQUENCY_TYPE_NOW:
                    #region
                    this.FrequencyNextRunDate = Functions.Today();
                    #endregion
                    break;
                case FREQUENCY_TYPE_NEW_TAA:
                    this.FrequencyNextRunDate = "";
                    this.FrequencyMessages = "Next TAA Data Process";
                    break;
            }

            return;
        }

    }
}
