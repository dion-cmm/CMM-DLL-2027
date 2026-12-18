using System;
using System.Data;

namespace CMM
{
    public class PriorityLevel
    {

        /*************************************************************************/
        public const int MasterTableID = 331;
        /*************************************************************************/

        #region                
        /*************************************************************************/
        public int PriorityLevelID = 0;
         public string PriorityLevelName = "";
         public string PriorityLevelFullName = "";

        /*************************************************************************/

        /*************************************************************************/
        public PriorityLevel() { }
        public PriorityLevel(int piorityLevelID)
        {
            string localFunction = "PriorityLevel()";
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;

            try
            {

                data.StoredProcedure = "PriorityLevel_Process";
                data.AddParam("@Type", "priority-level-information");
                data.AddParam("@PriorityLevelID", piorityLevelID);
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
        public void LoadRecord(DataRow row, string function)
        {
            string localFunction = "PriorityLevel.LoadRecord(" + function + ")";

            try
            {
                this.PriorityLevelID = CMM.Functions.cmm_cint(DatabaseConnect.DataRowField(row, "PriorityLevelID", function));
                this.PriorityLevelName = DatabaseConnect.DataRowField(row, "PriorityLevelName", function);
                this.PriorityLevelFullName = PriorityLevelID + "-" + PriorityLevelName;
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
        public void Update(string fieldName, object fieldValue, bool trackChanges = true)
        {

            //get the table ID
      //      CMM.AdminField adminField = new AdminField(PriorityLevel.MasterTableID, fieldName);

            //update the data
            CMM.Data.UpdateField(PriorityLevel.MasterTableID, fieldName, this.PriorityLevelID, fieldValue);
        }
        public static string Update(int priorityLevelID, string fieldName, object fieldValue)
        {
            PriorityLevel priorityLevel = new PriorityLevel(priorityLevelID);
            priorityLevel.Update(fieldName, fieldValue);
            return CMM.JSON.jsonWrite(true, "success");
        }
        /*************************************************************************/

        /*************************************************************************/
        public static PriorityLevel[] List()
        {
            string localFunction = "PriorityLevel.List()";
            int numRows = 0;
            int counter = 0;
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            PriorityLevel[] theList = new PriorityLevel[0];

            try
            {

                data.StoredProcedure = "PriorityLevel_Process";
                data.AddParam("@Type", "priority-level-list");
                dt = data.GetData(true, localFunction);
                numRows = dt.Rows.Count;
                theList = new PriorityLevel[numRows];
                foreach (DataRow row in dt.Rows)
                {
                    theList[counter] = new PriorityLevel();
                    theList[counter].LoadRecord(row, localFunction);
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

            return theList;

        }
        public static DropDownData[] DropDownList(PriorityLevel[] priorityLevelList = null)
        {
            if (priorityLevelList == null)
            {
                priorityLevelList = PriorityLevel.List();
            }
            int rowCounter = 0;
            DropDownData[] dropDownList = new DropDownData[priorityLevelList.Length + 1];

            dropDownList[rowCounter] = new DropDownData();
            dropDownList[rowCounter].DropDownValue = "";
            dropDownList[rowCounter].DropDownDescription = "-- Select Priority Level --";
            rowCounter++;

            for (int counter = 0; counter < priorityLevelList.Length; counter++)
            {
                PriorityLevel priorityLevel = priorityLevelList[counter];

                dropDownList[rowCounter] = new DropDownData();
                dropDownList[rowCounter].DropDownValue = priorityLevel.PriorityLevelID.ToString();
                dropDownList[rowCounter].DropDownDescription = priorityLevel.PriorityLevelName.ToString();
                rowCounter++;
            }

            return dropDownList;

        }
        /*************************************************************************/
        #endregion
    }
}
