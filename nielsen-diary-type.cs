using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;

namespace CMM
{
    /****************************************************************************************************/
    public class NielsenPPMDiaryType
    {
        /*************************************************************************/
        public const int NIELSEN_DIARY_TYPE_PPM = 3;
        
        //2BOOKS
        public const int NIELSEN_DIARY_TYPE_2A = 4;
        public const int NIELSEN_DIARY_TYPE_2S = 5;

        //4BOOKS
        public const int NIELSEN_DIARY_TYPE_4S = 6;
        public const int NIELSEN_DIARY_TYPE_12S = 7;

        /*************************************************************************/

        /*************************************************************************/
        public const int MasterTableID = 516;
        /*************************************************************************/

        /*************************************************************************/
        public int NielsenPPMDiaryTypeID = 0;
        public string NielsenPPMDiaryTypeName = "";
        public int ShowOrder = 0;

        public string DateAdded = "";
        public string AddedBy = "";
        public string DateRemoved = "";
        public string RemovedBy = "";

        /*************************************************************************/

        /*************************************************************************/
        public NielsenPPMDiaryType()
        {
        }
        public NielsenPPMDiaryType(int nielsenPPMDiaryTypeID)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            string localFunction = "NielsenPPMDiaryType(int)";
            try
            {

                data.StoredProcedure = "NielsenPPMDiaryType_Process";
                data.AddParam("@Type", "nielsen-ppm-diary-type-information");
                data.AddParam("@NielsenPPMDiaryTypeID", nielsenPPMDiaryTypeID);
                dt = data.GetData(true, localFunction);
                foreach (DataRow row in dt.Rows)
                {
                    this.LoadRecord(row, localFunction);
                    break;
                }
            }
            catch (Exception ex)
            {
                Log log = new Log(localFunction, Functions.WebsiteRootLocation());
                log.AddNote("Error", ex.Message);
                log.sendEmail = true;
                log.ErrorLog();

            }
            finally
            {
                dt.Dispose();
                data.Dispose();
            }
        }
        private void LoadRecord(DataRow row, string function)
        {
            string localFunction = "NielsenPPMDiaryType.LoadRecord(" + function + ")";
            try
            {
                this.NielsenPPMDiaryTypeID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "NielsenPPMDiaryTypeID", localFunction));
                this.NielsenPPMDiaryTypeName = DatabaseConnect.DataRowField(row, "NielsenPPMDiaryTypeName", localFunction);
                this.DateAdded = DatabaseConnect.DataRowField(row, "DateAdded", localFunction);
                this.AddedBy = DatabaseConnect.DataRowField(row, "AddedBy", localFunction);
                this.ShowOrder = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "ShowOrder", localFunction));
            }
            catch (Exception ex)
            {
                Log log = new Log(localFunction, Functions.WebsiteRootLocation());
                log.AddNote("Error", ex.Message);
                log.sendEmail = true;
                log.ErrorLog();

            }
        }
        /*************************************************************************/

        /*************************************************************************/
        public void Update(string fieldName, object fieldValue, bool trackChanges = false)
        {
            CMM.Data.UpdateField(NielsenPPMDiaryType.MasterTableID, fieldName, this.NielsenPPMDiaryTypeID, fieldValue);
        }
        public static void Update(int NielsenPPMDiaryTypeID, string fieldName, object fieldValue, bool trackChanges = false)
        {
            NielsenPPMDiaryType NNielsenPPMDiaryType = new NielsenPPMDiaryType(NielsenPPMDiaryTypeID);
            NNielsenPPMDiaryType.Update(fieldName, fieldValue, trackChanges);
        }
        public string Add()
        {
            DatabaseConnect data = new DatabaseConnect();

            try
            {
                data.StoredProcedure = "NielsenPPMDiaryType_Process";
                data.AddParam("@Type", "nielsen-ppm-diary-type-add");
                data.AddParam("@NielsenPPMDiaryTypeName", this.NielsenPPMDiaryTypeName);
                data.AddParam("@UserName", Functions.CurrentUser());
                this.NielsenPPMDiaryTypeID = data.NewID(true);
            }
            catch (Exception ex)
            {
                return CMM.JSON.jsonWrite(false, "There was a problem: " + ex.Message);
            }
            finally
            {
                data.Dispose();
            }

            return CMM.JSON.jsonWrite(true, this.NielsenPPMDiaryTypeID.ToString());
        }
        public string Remove()
        {
            this.Update("DateRemoved", "getdate()");
            this.Update("RemovedBy", Functions.CurrentUser());
            return CMM.JSON.jsonWrite(true, this.NielsenPPMDiaryTypeID.ToString());
        }
        public static string Remove(int NielsenPPMDiaryTypeID)
        {
            NielsenPPMDiaryType NielsenPPMDiaryType = new NielsenPPMDiaryType(NielsenPPMDiaryTypeID);
            return NielsenPPMDiaryType.Remove();
        }
        /*************************************************************************/

        /*************************************************************************/
   
        public static CMM.NielsenPPMDiaryType Find(NielsenPPMDiaryType[] diaryTypeList, int NielsenPPMDiaryTypeID)
        {
            CMM.NielsenPPMDiaryType diaryType = new NielsenPPMDiaryType();
            diaryType.NielsenPPMDiaryTypeName = "N/A";

            for (int marketCounter = 0; marketCounter < diaryTypeList.Length; marketCounter++)
            {
                CMM.NielsenPPMDiaryType checkDiaryType = diaryTypeList[marketCounter];
                if (checkDiaryType.NielsenPPMDiaryTypeID == NielsenPPMDiaryTypeID)
                {
                    return checkDiaryType;
                }
            }
            return diaryType;
        }

        public static NielsenPPMDiaryType[] List()
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            NielsenPPMDiaryType[] list = null;
            int counter = 0;
            string localFunction = "NielsenPPMDiaryType.List()";

            try
            {

                data.StoredProcedure = "NielsenPPMDiaryType_Process";
                data.AddParam("@Type", "nielsen-ppm-diary-type-list");
                dt = data.GetData(true, localFunction);
                list = new NielsenPPMDiaryType[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    list[counter] = new NielsenPPMDiaryType();
                    list[counter].LoadRecord(row, localFunction);
                    counter++;
                }
            }
            catch (Exception ex)
            {
                Log log = new Log(localFunction, Functions.WebsiteRootLocation());
                log.AddNote("Error", ex.Message);
                log.sendEmail = true;
                log.ErrorLog();

            }
            finally
            {
                dt.Dispose();
                data.Dispose();
            }

            return list;
        }

        public static DropDownData[] DropDownList(NielsenPPMDiaryType[] list = null, string headerText = "")
        {
            DropDownData[] dropDownList = null;
            int recordCounter = 0;
            if (list == null)
            {
                list = NielsenPPMDiaryType.List();
            }

            if (!string.IsNullOrEmpty(headerText))
            {
                dropDownList = new DropDownData[list.Length + 1];
                dropDownList[recordCounter] = new DropDownData();
                dropDownList[recordCounter].DropDownValue = "0";
                dropDownList[recordCounter].DropDownDescription = headerText;
                recordCounter++;
            }
            else
            {
                dropDownList = new DropDownData[list.Length];
            }

            for (int counter = 0; counter < list.Length; counter++)
            {
                NielsenPPMDiaryType NielsenPPMDiaryType = list[counter];
                dropDownList[recordCounter] = new DropDownData();
                dropDownList[recordCounter].DropDownValue = NielsenPPMDiaryType.NielsenPPMDiaryTypeID.ToString();
                dropDownList[recordCounter].DropDownDescription = NielsenPPMDiaryType.NielsenPPMDiaryTypeName;
                recordCounter++;
            }

            return dropDownList;

        }
       
        /*************************************************************************/

        public static string GetBookMonthName(int nielsenPPMDiaryTypeID, int monthNumber, bool userShortName)
        {
            string bookMonthName = "";

            switch (nielsenPPMDiaryTypeID)
            {
                case CMM.NielsenPPMDiaryType.NIELSEN_DIARY_TYPE_PPM:
                    #region
                    if (userShortName)
                    {
                        bookMonthName = Functions.GetMonthNameAbbreviation(monthNumber);
                    }
                    else
                    {
                        bookMonthName = Functions.GetMonthName(monthNumber);
                    }
                    #endregion
                    break;
                case CMM.NielsenPPMDiaryType.NIELSEN_DIARY_TYPE_12S:
                    #region
                    switch (monthNumber)
                    {
                        case 1:
                            bookMonthName = "Winter (Jan)";

                            break;
                        case 2:
                            bookMonthName = "Winter (Feb)";
                            break;
                        case 3:
                            bookMonthName = "Winter (Q1)";
                            break;
                        case 4:
                            bookMonthName = "Spring (Apr)";
                            break;
                        case 5:
                            bookMonthName = "Spring (May)";
                            break;
                        case 6:
                            bookMonthName = "Spring (Q2)";
                            break;
                        case 7:
                            bookMonthName = "Summer (Jul)";
                            break;
                        case 8:
                            bookMonthName = "Summer (Aug)";
                            break;
                        case 9:
                            bookMonthName = "Summer (Q3)";
                            break;
                        case 10:
                            bookMonthName = "Fall (Oct)";
                            break;
                        case 11:
                            bookMonthName = "Fall (Nov)";
                            break;
                        case 12:
                            bookMonthName = "Fall (Q4)";

                            break;
                        default:
                            bookMonthName = "N/A";
                            break;
                    }
                    #endregion
                    break;
                
                case CMM.NielsenPPMDiaryType.NIELSEN_DIARY_TYPE_2S:
                    switch (monthNumber)
                    {
                        case 6:
                            bookMonthName = "Spring (Q2)";
                            break;
                        case 12:
                            bookMonthName = "Fall (Q4)";
                            break;
                        default:
                            bookMonthName = "N/A";
                            break;
                    }
                    break;
                case CMM.NielsenPPMDiaryType.NIELSEN_DIARY_TYPE_2A:
                    switch (monthNumber)
                    {
                        case 6:
                            bookMonthName = "Spring (Q2)";
                            break;
                        case 12:
                            bookMonthName = "Fall (Q4)";
                            break;
                        default:
                            bookMonthName = "N/A";
                            break;
                    }
                    break;
                case CMM.NielsenPPMDiaryType.NIELSEN_DIARY_TYPE_4S:
                    switch (monthNumber)
                    {
                        case 1:
                            bookMonthName = "Winter (Jan)";

                            break;
                        case 2:
                            bookMonthName = "Winter (Feb)";
                            break;
                        case 3:
                            bookMonthName = "Winter (Q1)";
                            break;
                        case 4:
                            bookMonthName = "Spring (Apr)";
                            break;
                        case 5:
                            bookMonthName = "Spring (May)";
                            break;
                        case 6:
                            bookMonthName = "Spring (Q2)";
                            break;
                        case 7:
                            bookMonthName = "Summer (Jul)";
                            break;
                        case 8:
                            bookMonthName = "Summer (Aug)";
                            break;
                        case 9:
                            bookMonthName = "Summer (Q3)";
                            break;
                        case 10:
                            bookMonthName = "Fall (Oct)";
                            break;
                        case 11:
                            bookMonthName = "Fall (Nov)";
                            break;
                        case 12:
                            bookMonthName = "Fall (Q4)";

                            break;
                        default:
                            bookMonthName = "N/A";
                            break;
                    }
                    break;
                default:
                    bookMonthName = Functions.GetMonthName(monthNumber);
                    break;
            }

            return bookMonthName;
        }
    }

}
