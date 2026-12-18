using GrapeCity.Documents.DX.Direct2D;
using System;
using System.Data;

namespace CMM
{
    
    public class DropDownData
    {
        #region
        public int DropDownListDataID = 0;
        public int DropDownListID = 0;
         public string DropDownValue = "";
         public string DropDownDescription = "";
         public string DropDownIDName = "";

        public Boolean HideItem = false;
        public int SortOrder = 0;
        public bool disable = false;
        public bool DefaultValue = false;

        public bool ValidRecord = false;

        #endregion

        #region
        public DropDownData()
        {

        }

        public static string FindRecord(DropDownData[] dropDownList, string searchOptions)
        {
            /* this function is used for the Add Spins to Excel on Connect */
            string[] searchArray = Functions.Split(searchOptions);

            for (int dropDownCounter = 0; dropDownCounter < dropDownList.Length; dropDownCounter++)
            {
                DropDownData dropDownData = dropDownList[dropDownCounter];

                for (int searchCounter = 0; searchCounter < searchArray.Length; searchCounter++)
                {
                    string searchText = CMM.Functions.LowerCase(searchArray[searchCounter]);
                    string dropDownText = CMM.Functions.LowerCase(dropDownData.DropDownDescription);

                    if ((searchText == dropDownData.DropDownValue) || (searchText == dropDownText))
                    {
                        return dropDownData.DropDownValue;
                    }
                }
            }
            return "";
        }

        public static DropDownData[] RemoveRecord(DropDownData[] dropDownList, string removeValue)
        {
            for (int counter=  0; counter < dropDownList.Length; counter++)
            {
                DropDownData record = dropDownList[counter];
                record.ValidRecord = true;

                if (record.DropDownValue == removeValue)
                {
                    record.ValidRecord = false;

                }
            }

            dropDownList = Array.FindAll(dropDownList, x => x.ValidRecord == true);


            return dropDownList;


        }
        #endregion


    }//DropDown Pages
}
