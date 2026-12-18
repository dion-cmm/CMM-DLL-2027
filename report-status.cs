

namespace CMM
{    
    public class ReportStatus
    {
        public const int REPORT_STATUS_TOTAL_OPTIONS = 9;

        public const int REPORT_STATUS_NONE = 0;
        public const int REPORT_STATUS_DOWNLOAD = 1;
        public const int REPORT_STATUS_WAITING_TO_BE_CREATED = 2;
        public const int REPORT_STATUS_BEING_CREATED = 3;
        public const int REPORT_STATUS_CONFIGURE_REPORT = 4;
        public const int REPORT_STATUS_WAITING_FOR_SPINS = 5;
        public const int REPORT_STATUS_FINISHED = 6;
        public const int REPORT_STATUS_WAITING_FOR_SECONDARY_PROCESS = 7;
        public const int REPORT_STATUS_ERROR = 9;
        public const int REPORT_STATUS_IN_QUEUE = 10;

        public int ReportStatusID = 0;
         public string ReportStatusName = "";

        public ReportStatus()
        {

        }

        public static ReportStatus[] List()
        {
            ReportStatus[] theList = new ReportStatus[REPORT_STATUS_TOTAL_OPTIONS];

            theList[0] = new ReportStatus();
            theList[0].ReportStatusID = REPORT_STATUS_NONE;
            theList[0].ReportStatusName = GetReportStatusName(theList[0].ReportStatusID);

            theList[1] = new ReportStatus();
            theList[1].ReportStatusID = REPORT_STATUS_DOWNLOAD;
            theList[1].ReportStatusName = GetReportStatusName(theList[1].ReportStatusID);

            theList[2] = new ReportStatus();
            theList[2].ReportStatusID = REPORT_STATUS_WAITING_TO_BE_CREATED;
            theList[2].ReportStatusName = GetReportStatusName(theList[2].ReportStatusID);

            theList[3] = new ReportStatus();
            theList[3].ReportStatusID = REPORT_STATUS_BEING_CREATED;
            theList[3].ReportStatusName = GetReportStatusName(theList[3].ReportStatusID);

            theList[4] = new ReportStatus();
            theList[4].ReportStatusID = REPORT_STATUS_CONFIGURE_REPORT;
            theList[4].ReportStatusName = GetReportStatusName(theList[4].ReportStatusID);

            theList[5] = new ReportStatus();
            theList[5].ReportStatusID = REPORT_STATUS_WAITING_FOR_SPINS;
            theList[5].ReportStatusName = GetReportStatusName(theList[5].ReportStatusID);

            theList[6] = new ReportStatus();
            theList[6].ReportStatusID = REPORT_STATUS_FINISHED;
            theList[6].ReportStatusName = GetReportStatusName(theList[6].ReportStatusID);

            theList[7] = new ReportStatus();
            theList[7].ReportStatusID = REPORT_STATUS_WAITING_FOR_SECONDARY_PROCESS;
            theList[7].ReportStatusName = GetReportStatusName(theList[7].ReportStatusID);

            theList[8] = new ReportStatus();
            theList[8].ReportStatusID = REPORT_STATUS_ERROR;
            theList[8].ReportStatusName = GetReportStatusName(theList[7].ReportStatusID);

            return theList;

        }
        public static DropDownData[] DropDownList()
        {

            ReportStatus[] theList = ReportStatus.List();

            DropDownData[] dropDownList = new CMM.DropDownData[theList.Length];


            for (int counter = 0; counter < theList.Length; counter++)
            {
                dropDownList[counter] = new CMM.DropDownData();
                dropDownList[counter].DropDownValue = theList[counter].ReportStatusID.ToString();
                dropDownList[counter].DropDownDescription = theList[counter].ReportStatusName;
            }

            return dropDownList;

        }
        public static string GetReportStatusName(int reportStatusID)
        {
            switch (reportStatusID)
            {
                case REPORT_STATUS_NONE:
                    return "None";
                case REPORT_STATUS_DOWNLOAD:
                    return "Ready for download";
                case REPORT_STATUS_WAITING_TO_BE_CREATED:
                    return "Waiting to be created";
                case REPORT_STATUS_BEING_CREATED:
                    return "Being created";
                case REPORT_STATUS_CONFIGURE_REPORT:
                    return "Report being configured";
                case REPORT_STATUS_WAITING_FOR_SPINS:
                    return "Waiting for spins process to run";
                case REPORT_STATUS_FINISHED:
                    return "Finished";
                case REPORT_STATUS_WAITING_FOR_SECONDARY_PROCESS:
                    return "Waiting for secondary process";
                case REPORT_STATUS_ERROR:
                    return "Error";
                case REPORT_STATUS_IN_QUEUE:
                    return "Being Created (In Queue)";
            }

            return "N/A";
        }
    }
}
