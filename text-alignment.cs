

namespace CMM
{
    public class TextAlignment
    {
        public const int TEXT_ALIGNMENT_TOTAL_OPTIONS = 3;

        public const int TEXT_ALIGNMENT_LEFT = 1;
        public const int TEXT_ALIGNMENT_CENTER = 2;
        public const int TEXT_ALIGNMENT_RIGHT = 3;

        public int AlignmentID = 0;
        public string AlignmentName = "";

        public TextAlignment()
        {

        }
        public TextAlignment(int textAlignmentID)
        {
            this.AlignmentID = textAlignmentID;
            this.AlignmentName = GetTextAlignmentName(textAlignmentID);
        }

        public static CMM.TextAlignment[] List()
        {
            CMM.TextAlignment[] theList = new CMM.TextAlignment[TEXT_ALIGNMENT_TOTAL_OPTIONS];

            for (int counter = 0; counter < theList.Length; counter++)
            {
                int alignmentID = counter + 1;
                theList[counter] = new CMM.TextAlignment();
                theList[counter].AlignmentID = alignmentID;
                theList[counter].AlignmentName = GetTextAlignmentName(alignmentID);
            }

            return theList;

        }
        public static DropDownData[] DropDownList()
        {

            CMM.TextAlignment[] theList = CMM.TextAlignment.List();

            DropDownData[] dropDownList = new CMM.DropDownData[theList.Length];


            for (int counter = 0; counter < theList.Length; counter++)
            {
                dropDownList[counter] = new CMM.DropDownData();
                dropDownList[counter].DropDownValue = theList[counter].AlignmentID.ToString();
                dropDownList[counter].DropDownDescription = theList[counter].AlignmentName;
            }

            return dropDownList;

        }
        public static string GetTextAlignmentName(int alignmentID)
        {
            switch (alignmentID)
            {
                
                case TEXT_ALIGNMENT_LEFT:
                    return "Left";
                case TEXT_ALIGNMENT_CENTER:
                    return "Center";
                case TEXT_ALIGNMENT_RIGHT:
                    return "Right";
                             
            }

            return "N/A";
        }
    }
}
