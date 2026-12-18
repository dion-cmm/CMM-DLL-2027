
namespace CMM
{
    public class StationStatusTypes
    {
        public const int STATION_STATUS_TYPE_TOTAL_OPTIONS = 6;

        public const int STATION_STATUS_TYPE_NONE = 0;
        public const int STATION_STATUS_TYPE_IHEARTMEDIA_CUSTOM = 1;
        public const int STAtION_STATUS_TYPE_FORMAT_CENTER = 2;
        public const int STATION_STATUS_TYPE_LOCAL = 3;
        public const int STATION_STATUS_TYPE_LOCAL_ALL_MUSIC = 4;
        public const int STATION_STATUS_TYPE_LOCAL_ALL_SPOKEN_WORD = 5;

        public int StationStatusTypeID = 0;
         public string StationStatusTypeName = "";

        public StationStatusTypes()
        {

        }
        public static StationStatusTypes[] List()
        {
            StationStatusTypes[] theList = new StationStatusTypes[STATION_STATUS_TYPE_TOTAL_OPTIONS];

            theList[0] = new StationStatusTypes();
            theList[0].StationStatusTypeID = STATION_STATUS_TYPE_NONE;
            theList[0].StationStatusTypeName = GetStationStatusTypeName(theList[0].StationStatusTypeID);
            
            theList[1] = new StationStatusTypes();
            theList[1].StationStatusTypeID = STATION_STATUS_TYPE_IHEARTMEDIA_CUSTOM;
            theList[1].StationStatusTypeName = GetStationStatusTypeName(theList[1].StationStatusTypeID);

            theList[2] = new StationStatusTypes();
            theList[2].StationStatusTypeID = STAtION_STATUS_TYPE_FORMAT_CENTER;
            theList[2].StationStatusTypeName = GetStationStatusTypeName(theList[2].StationStatusTypeID);

            theList[3] = new StationStatusTypes();
            theList[3].StationStatusTypeID = STATION_STATUS_TYPE_LOCAL;
            theList[3].StationStatusTypeName = GetStationStatusTypeName(theList[3].StationStatusTypeID);

            theList[4] = new StationStatusTypes();
            theList[4].StationStatusTypeID = STATION_STATUS_TYPE_LOCAL_ALL_MUSIC;
            theList[4].StationStatusTypeName = GetStationStatusTypeName(theList[4].StationStatusTypeID);
        
            theList[5] = new StationStatusTypes();
            theList[5].StationStatusTypeID = STATION_STATUS_TYPE_LOCAL_ALL_SPOKEN_WORD;
            theList[5].StationStatusTypeName = GetStationStatusTypeName(theList[5].StationStatusTypeID);
            return theList;

        }
        public static DropDownData[] DropDownList()
        {

            StationStatusTypes[] theList = StationStatusTypes.List();

            DropDownData[] dropDownList = new CMM.DropDownData[theList.Length];


            for (int counter = 0; counter < theList.Length; counter++)
            {
                dropDownList[counter] = new CMM.DropDownData();
                dropDownList[counter].DropDownValue = theList[counter].StationStatusTypeID.ToString();
                dropDownList[counter].DropDownDescription = theList[counter].StationStatusTypeName;
            }

            return dropDownList;

        }
        public static string GetStationStatusTypeName(int stationStatusTypeID)
        {
            switch (stationStatusTypeID)
            {
                case STATION_STATUS_TYPE_NONE:
                    return "None";
                case STATION_STATUS_TYPE_IHEARTMEDIA_CUSTOM:
                    return "Custom";
                case STAtION_STATUS_TYPE_FORMAT_CENTER:
                    return "Format Center";
                case STATION_STATUS_TYPE_LOCAL:
                    return "Local";
                case CMM.StationStatusTypes.STATION_STATUS_TYPE_LOCAL_ALL_MUSIC:
                    return "Local - Music";
                case CMM.StationStatusTypes.STATION_STATUS_TYPE_LOCAL_ALL_SPOKEN_WORD:
                    return "Local - Spoken Word";
            }

            return "N/A";
        }
    }
}
