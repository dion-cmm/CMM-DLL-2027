

namespace CMM
{
    public class TallyEstimateDefintionDisplayType
    {
        public const int TALLY_ESTIMATE_DEFINITION_DISPLAY_TYPE_OPTIONS = 7;

        public const int TALLY_ESTIMATE_DEFINITION_DISPLAY_DEFAULT = 0;
        public const int TALLY_ESTIMATE_DEFINITION_DISPLAY_1_DECIMAL = 1;
        public const int TALLY_ESTIMATE_DEFINITION_DISPLAY_2_DECIMAL = 2;
        public const int TALLY_ESTIMATE_DEFINITION_DISPLAY_COMMA = 3;
        public const int TALLY_ESTIMATE_DEFINITION_DISPLAY_NO_COMMA = 4;
        public const int TALLY_ESTIMATE_DEFINITION_DISPLAY_RANK = 5;
        public const int TALLY_ESTIMATE_DEFINITION_DISPLAY_TIME = 6;


        public int TallyEstimateDefintionDisplayTypeID = 0;
        public string TallyEstimateDefintionDisplayTypeName = "";

        public TallyEstimateDefintionDisplayType()
        {

        }

        public TallyEstimateDefintionDisplayType(int tallyEstimateDefintionDisplayTypeID)
        {
            this.TallyEstimateDefintionDisplayTypeID = tallyEstimateDefintionDisplayTypeID;
            this.TallyEstimateDefintionDisplayTypeName = GetTypeName(this.TallyEstimateDefintionDisplayTypeID);
        }

        public static CMM.TallyEstimateDefintionDisplayType[] List()
        {
            CMM.TallyEstimateDefintionDisplayType[] theList = new CMM.TallyEstimateDefintionDisplayType[TALLY_ESTIMATE_DEFINITION_DISPLAY_TYPE_OPTIONS];

            theList[TALLY_ESTIMATE_DEFINITION_DISPLAY_DEFAULT] = new CMM.TallyEstimateDefintionDisplayType();
            theList[TALLY_ESTIMATE_DEFINITION_DISPLAY_DEFAULT].TallyEstimateDefintionDisplayTypeID = TALLY_ESTIMATE_DEFINITION_DISPLAY_DEFAULT;
            theList[TALLY_ESTIMATE_DEFINITION_DISPLAY_DEFAULT].TallyEstimateDefintionDisplayTypeName = GetTypeName(theList[TALLY_ESTIMATE_DEFINITION_DISPLAY_DEFAULT].TallyEstimateDefintionDisplayTypeID);

            theList[TALLY_ESTIMATE_DEFINITION_DISPLAY_1_DECIMAL] = new CMM.TallyEstimateDefintionDisplayType();
            theList[TALLY_ESTIMATE_DEFINITION_DISPLAY_1_DECIMAL].TallyEstimateDefintionDisplayTypeID = TALLY_ESTIMATE_DEFINITION_DISPLAY_1_DECIMAL;
            theList[TALLY_ESTIMATE_DEFINITION_DISPLAY_1_DECIMAL].TallyEstimateDefintionDisplayTypeName = GetTypeName(theList[TALLY_ESTIMATE_DEFINITION_DISPLAY_1_DECIMAL].TallyEstimateDefintionDisplayTypeID);

            theList[TALLY_ESTIMATE_DEFINITION_DISPLAY_2_DECIMAL] = new CMM.TallyEstimateDefintionDisplayType();
            theList[TALLY_ESTIMATE_DEFINITION_DISPLAY_2_DECIMAL].TallyEstimateDefintionDisplayTypeID = TALLY_ESTIMATE_DEFINITION_DISPLAY_2_DECIMAL;
            theList[TALLY_ESTIMATE_DEFINITION_DISPLAY_2_DECIMAL].TallyEstimateDefintionDisplayTypeName = GetTypeName(theList[TALLY_ESTIMATE_DEFINITION_DISPLAY_2_DECIMAL].TallyEstimateDefintionDisplayTypeID);

            theList[TALLY_ESTIMATE_DEFINITION_DISPLAY_COMMA] = new CMM.TallyEstimateDefintionDisplayType();
            theList[TALLY_ESTIMATE_DEFINITION_DISPLAY_COMMA].TallyEstimateDefintionDisplayTypeID = TALLY_ESTIMATE_DEFINITION_DISPLAY_COMMA;
            theList[TALLY_ESTIMATE_DEFINITION_DISPLAY_COMMA].TallyEstimateDefintionDisplayTypeName = GetTypeName(theList[TALLY_ESTIMATE_DEFINITION_DISPLAY_COMMA].TallyEstimateDefintionDisplayTypeID);

            theList[TALLY_ESTIMATE_DEFINITION_DISPLAY_NO_COMMA] = new CMM.TallyEstimateDefintionDisplayType();
            theList[TALLY_ESTIMATE_DEFINITION_DISPLAY_NO_COMMA].TallyEstimateDefintionDisplayTypeID = TALLY_ESTIMATE_DEFINITION_DISPLAY_NO_COMMA;
            theList[TALLY_ESTIMATE_DEFINITION_DISPLAY_NO_COMMA].TallyEstimateDefintionDisplayTypeName = GetTypeName(theList[TALLY_ESTIMATE_DEFINITION_DISPLAY_NO_COMMA].TallyEstimateDefintionDisplayTypeID);


            theList[TALLY_ESTIMATE_DEFINITION_DISPLAY_RANK] = new CMM.TallyEstimateDefintionDisplayType();
            theList[TALLY_ESTIMATE_DEFINITION_DISPLAY_RANK].TallyEstimateDefintionDisplayTypeID = TALLY_ESTIMATE_DEFINITION_DISPLAY_RANK;
            theList[TALLY_ESTIMATE_DEFINITION_DISPLAY_RANK].TallyEstimateDefintionDisplayTypeName = GetTypeName(theList[TALLY_ESTIMATE_DEFINITION_DISPLAY_RANK].TallyEstimateDefintionDisplayTypeID);

            theList[TALLY_ESTIMATE_DEFINITION_DISPLAY_TIME] = new CMM.TallyEstimateDefintionDisplayType();
            theList[TALLY_ESTIMATE_DEFINITION_DISPLAY_TIME].TallyEstimateDefintionDisplayTypeID = TALLY_ESTIMATE_DEFINITION_DISPLAY_TIME;
            theList[TALLY_ESTIMATE_DEFINITION_DISPLAY_TIME].TallyEstimateDefintionDisplayTypeName = GetTypeName(theList[TALLY_ESTIMATE_DEFINITION_DISPLAY_TIME].TallyEstimateDefintionDisplayTypeID);


            return theList;

        }
        public static DropDownData[] DropDownList()
        {

            CMM.TallyEstimateDefintionDisplayType[] theList = CMM.TallyEstimateDefintionDisplayType.List();

            DropDownData[] dropDownList = new CMM.DropDownData[theList.Length];


            for (int counter = 0; counter < theList.Length; counter++)
            {
                dropDownList[counter] = new CMM.DropDownData();
                dropDownList[counter].DropDownValue = theList[counter].TallyEstimateDefintionDisplayTypeID.ToString();
                dropDownList[counter].DropDownDescription = theList[counter].TallyEstimateDefintionDisplayTypeName;
            }

            return dropDownList;

        }
        public static string GetTypeName(int tallyEstimateDefintionDisplayTypeID)
        {
            switch (tallyEstimateDefintionDisplayTypeID)
            {
                case TALLY_ESTIMATE_DEFINITION_DISPLAY_DEFAULT:
                    return "Standard (Default)";
                case TALLY_ESTIMATE_DEFINITION_DISPLAY_1_DECIMAL:
                    return "1 Decimal: ex 1.7";
                case TALLY_ESTIMATE_DEFINITION_DISPLAY_2_DECIMAL:
                    return "2 Decimals: ex 1.70";
                case TALLY_ESTIMATE_DEFINITION_DISPLAY_COMMA:
                    return "Comma: ex 10,000";
                case TALLY_ESTIMATE_DEFINITION_DISPLAY_NO_COMMA:
                    return "No Comma: ex 10000";
                case TALLY_ESTIMATE_DEFINITION_DISPLAY_RANK:
                    return "Rank";
                case TALLY_ESTIMATE_DEFINITION_DISPLAY_TIME:
                    return "Time (ex. 1:30)";                              
            }

            return "N/A";
        }

        public static string ExcelType(int tallyEstimateDefintionDisplayTypeID)
        {
            switch (tallyEstimateDefintionDisplayTypeID)
            {
                case TALLY_ESTIMATE_DEFINITION_DISPLAY_DEFAULT:
                    return "";
                case TALLY_ESTIMATE_DEFINITION_DISPLAY_1_DECIMAL:
                    return "one-decimal";
                case TALLY_ESTIMATE_DEFINITION_DISPLAY_2_DECIMAL:
                    return "two-decimal";
                case TALLY_ESTIMATE_DEFINITION_DISPLAY_COMMA:
                    return "number-comma";
                case TALLY_ESTIMATE_DEFINITION_DISPLAY_NO_COMMA:
                    return "number-no-comma";
                case TALLY_ESTIMATE_DEFINITION_DISPLAY_RANK:
                    return "rank";
                case TALLY_ESTIMATE_DEFINITION_DISPLAY_TIME:
                    return "tally-time";
                default:
                    return "number-no-comma";
            }
        }
    }
}
