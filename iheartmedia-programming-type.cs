using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMM
{
    public class IHeartMediaProgrammingType
    {

        public const int IHEARTMEDIA_PROGRAMMING_TYPE_NONE = 1;
        public const int IHEARTMEDIA_PROGRAMMING_TYPE_CUSTOM = 2;
        public const int IHEARTMEDIA_PROGRAMMING_TYPE_FORMAT_CENTER = 3;
        public const int IHEARTMEDIA_PROGRAMMING_TYPE_LOCAL = 4;
        public const int IHEARTMEDIA_PROGRAMMING_TYPE_LOCAL_ALL_MUSIC = 5;
        public const int IHEARTMEDIA_PROGRAMMING_TYPE_LOCAL_ALL_SPOKEN_WORD = 6;
        public const int IHEARTMEDIA_PROGRAMMING_TYPE_FORMAT_LOCAL_MUSIC = 7;
        #region
        /*************************************************************************/
        public const int MasterTableID = 563;
        /*************************************************************************/

        public int IHeartMediaProgrammingTypeID = 0;
        public int ShowOrder = 0;
        public string IHeartMediaProgrammingTypeName = "";
        public string DateAdded = "";
        public string AddedBy = "";

        /*************************************************************************/
        public bool ValidRecord = false;

        #endregion

        #region
        public IHeartMediaProgrammingType(int iHeartMediaProgrammingTypeID)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            string localFunction = "IHeartMediaProgrammingType(int)";

            try
            {
                data.StoredProcedure = "IHeartMediaProgrammingType_Process";
                data.AddParam("@Type", "iheartmedia-programming-type-information");
                data.AddParam("@IHeartMediaProgrammingTypeID", iHeartMediaProgrammingTypeID);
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
                log.AddNote("iHeartMediaProgrammingTypeID", iHeartMediaProgrammingTypeID);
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
        public IHeartMediaProgrammingType()
        {

        }
        #endregion

        #region
        public void LoadRecord(DataRow row, string function)
        {
            string localFunction = "IHeartMediaProgrammingType.LoadRecord(" + function + ")";

            try
            {
                this.IHeartMediaProgrammingTypeID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "IHeartMediaProgrammingTypeID", localFunction));
                this.ShowOrder = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "ShowOrder", localFunction));
                this.IHeartMediaProgrammingTypeName = DatabaseConnect.DataRowField(row, "IHeartMediaProgrammingTypeName", localFunction);
                this.DateAdded = DatabaseConnect.DataRowField(row, "DateAdded", localFunction);
                this.AddedBy = DatabaseConnect.DataRowField(row, "AddedBy", localFunction);
            }
            catch (Exception ex)
            {

                Log log = new Log(localFunction, Functions.WebsiteRootLocation());
                log.AddNote("Error", ex.Message);
                log.sendEmail = true;
                log.ErrorLog();

            }
        }
        //++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++             
        public void Update(string fieldName, object fieldValue, bool trackChanges = false)
        {
            CMM.Data.UpdateField(IHeartMediaProgrammingType.MasterTableID, fieldName, this.IHeartMediaProgrammingTypeID, fieldValue, trackChanges);
        }
        public static string Update(int iHeartMediaProgrammingTypeID, string fieldName, object fieldValue, bool trackChanges = false)
        {
            IHeartMediaProgrammingType record = new IHeartMediaProgrammingType(iHeartMediaProgrammingTypeID);
            record.Update(fieldName, fieldValue, trackChanges);
            return CMM.JSON.jsonWrite(true, "success");
        }
        //++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++             

        //++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++             
        public static void Remove(int iHeartMediaProgrammingTypeID)
        {
            IHeartMediaProgrammingType record = new IHeartMediaProgrammingType(iHeartMediaProgrammingTypeID);
            record.Remove();
        }
        public void Remove()
        {
            this.Update("DateRemoved", "getdate()");
            this.Update("RemovedBy", Functions.CurrentUser());
        }
        //++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++             
        public string Add()
        {
            string localFunction = "IHeartMediaProgrammingType.Add()";

            if (String.IsNullOrEmpty(this.IHeartMediaProgrammingTypeName))
            {
                return CMM.JSON.jsonWrite(false, "Please enter an  name");
            }

            DatabaseConnect data = new DatabaseConnect();
            try
            {

                data.StoredProcedure = "IHeartMediaProgrammingType_Process";
                data.AddParam("@Type", "iheartmedia-programming-type-add");
                data.AddParam("@IHeartMediaProgrammingTypeName", this.IHeartMediaProgrammingTypeName);
                data.AddParam("@UserName", Functions.CurrentUser());
                this.IHeartMediaProgrammingTypeID = data.NewID(true);
            }
            catch (Exception ex)
            {

                Log log = new Log(localFunction, Functions.WebsiteRootLocation());
                log.AddNote("Error", ex.Message);
                log.sendEmail = true;
                log.ErrorLog();

                return CMM.JSON.jsonWrite(false, "There was a problem: " + ex.Message);
            }
            finally
            {
                data.Dispose();
            }

            if (this.IHeartMediaProgrammingTypeID > 0)
            {
                return CMM.JSON.jsonWrite(true, this.IHeartMediaProgrammingTypeID.ToString());
            }
            else
            {
                return CMM.JSON.jsonWrite(false, "There was a problem adding the Programming Type");
            }


        }

        #endregion

        #region
        public static IHeartMediaProgrammingType[] List()
        {
            string localFunction = "IHeartMediaProgrammingType.List()";
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            int rowCounter = 0;
            IHeartMediaProgrammingType[] list = null;

            try
            {

                data.StoredProcedure = "IHeartMediaProgrammingType_Process";
                data.AddParam("@Type", "iheartmedia-programming-type-list");
                dt = data.GetData(true, localFunction);
                list = new IHeartMediaProgrammingType[dt.Rows.Count];
                foreach (DataRow row in dt.Rows)
                {
                    list[rowCounter] = new IHeartMediaProgrammingType();
                    list[rowCounter].LoadRecord(row, localFunction);
                    rowCounter++;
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
        public static DropDownData[] DropDownList(IHeartMediaProgrammingType[] theList = null)
        {

            if (theList == null)
            {
                theList = IHeartMediaProgrammingType.List();
            }

            CMM.DropDownData[] dropDownList = new CMM.DropDownData[theList.Length];

            for (int counter = 0; counter < theList.Length; counter++)
            {
                dropDownList[counter] = new DropDownData();
                dropDownList[counter].DropDownValue = theList[counter].IHeartMediaProgrammingTypeID.ToString();
                dropDownList[counter].DropDownDescription = theList[counter].IHeartMediaProgrammingTypeName;
            }

            return dropDownList;

        }
        #endregion
    }
}
