using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMM
{
    public class RatingsEmailAlertType
    {
        
        #region
        /*************************************************************************/
        public const int MasterTableID = 622;
        /*************************************************************************/

        public int RatingsEmailAlertTypeID = 0;
        public string RatingsEmailAlertTypeName = "";

        /*************************************************************************/
        public bool ValidRecord = false;

        #endregion

        #region
        public RatingsEmailAlertType(int ratingsEmailAlertTypeID)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            string localFunction = "RatingsEmailAlertType(int)";

            try
            {
                data.StoredProcedure = "RatingsEmailAlertType_Process";
                data.AddParam("@Type", "ratings-email-alert-type-information");
                data.AddParam("@RatingsEmailAlertTypeID", ratingsEmailAlertTypeID);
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
                log.AddNote("ratingsEmailAlertTypeID", ratingsEmailAlertTypeID);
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
        public RatingsEmailAlertType()
        {

        }
        #endregion

        #region
        public void LoadRecord(DataRow row, string function)
        {
            string localFunction = "RatingsEmailAlertType.LoadRecord(" + function + ")";

            try
            {
                this.RatingsEmailAlertTypeID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "RatingsEmailAlertTypeID", localFunction));
                this.RatingsEmailAlertTypeName = DatabaseConnect.DataRowField(row, "RatingsEmailAlertTypeName", localFunction);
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
            CMM.Data.UpdateField(RatingsEmailAlertType.MasterTableID, fieldName, this.RatingsEmailAlertTypeID, fieldValue, trackChanges);
        }
        public static string Update(int ratingsEmailAlertTypeName, string fieldName, object fieldValue, bool trackChanges = false)
        {
            RatingsEmailAlertType record = new RatingsEmailAlertType(ratingsEmailAlertTypeName);
            record.Update(fieldName, fieldValue, trackChanges);
            return CMM.JSON.jsonWrite(true, "success");
        }
        //++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++             
        
        #endregion

        #region
        public static RatingsEmailAlertType[] List()
        {
            string localFunction = "RatingsEmailAlertType.List()";
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            int rowCounter = 0;
            RatingsEmailAlertType[] list = null;

            try
            {

                data.StoredProcedure = "RatingsEmailAlertType_Process";
                data.AddParam("@Type", "ratings-email-alert-type-list");
                dt = data.GetData(true, localFunction);
                list = new RatingsEmailAlertType[dt.Rows.Count];
                foreach (DataRow row in dt.Rows)
                {
                    list[rowCounter] = new RatingsEmailAlertType();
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
        public static DropDownData[] DropDownList(RatingsEmailAlertType[] theList = null)
        {

            if (theList == null)
            {
                theList = RatingsEmailAlertType.List();
            }

            CMM.DropDownData[] dropDownList = new CMM.DropDownData[theList.Length];

            for (int counter = 0; counter < theList.Length; counter++)
            {
                dropDownList[counter] = new DropDownData();
                dropDownList[counter].DropDownValue = theList[counter].RatingsEmailAlertTypeID.ToString();
                dropDownList[counter].DropDownDescription = theList[counter].RatingsEmailAlertTypeName;
            }

            return dropDownList;

        }
        #endregion
    }
}
