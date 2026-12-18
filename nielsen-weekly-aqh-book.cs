using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;

namespace CMM
{
    /****************************************************************************************************/
    public class NielsenWeeklyAQHBook
    {
        /*************************************************************************/
        public const int MasterTableID = 523;
        /*************************************************************************/

        /*************************************************************************/
        public int NielsenWeeklyAQHBookID = 0;
        public string NielsenWeeklyAQHBookName = "";
        public string DateAdded = "";
        /*************************************************************************/

        /*************************************************************************/
        public NielsenWeeklyAQHBook()
        {
        }
        public NielsenWeeklyAQHBook(int nielsenWeeklyAQHBookID)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            string localFunction = "NielsenWeeklyAQHBook(int)";
            try
            {

                data.StoredProcedure = "NielsenWeeklyAQHBook_Process";
                data.AddParam("@Type", "nielsen-weekly-aqh-book-information");
                data.AddParam("@NielsenWeeklyAQHBookID", nielsenWeeklyAQHBookID);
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
            string localFunction = "NielsenWeeklyAQHBook.LoadRecord(" + function + ")";
            try
            {
                this.NielsenWeeklyAQHBookID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "NielsenWeeklyAQHBookID", localFunction));
                this.NielsenWeeklyAQHBookName = DatabaseConnect.DataRowField(row, "NielsenWeeklyAQHBookName", localFunction);
                this.DateAdded = DatabaseConnect.DataRowField(row, "DateAdded", localFunction);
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
            CMM.Data.UpdateField(NielsenWeeklyAQHBook.MasterTableID, fieldName, this.NielsenWeeklyAQHBookID, fieldValue);
        }
        public static void Update(int nielsenWeeklyAQHBookID, string fieldName, object fieldValue, bool trackChanges = false)
        {
            NielsenWeeklyAQHBook record = new NielsenWeeklyAQHBook(nielsenWeeklyAQHBookID);
            record.Update(fieldName, fieldValue, trackChanges);
        }
        public string Add()
        {
            DatabaseConnect data = new DatabaseConnect();

            try
            {
                data.StoredProcedure = "NielsenWeeklyAQHBook_Process";
                data.AddParam("@Type", "nielsen-weekly-aqh-book-add");
                data.AddParam("@NielsenWeeklyAQHBookName", this.NielsenWeeklyAQHBookName);
                this.NielsenWeeklyAQHBookID = data.NewID(true);
            }
            catch (Exception ex)
            {
                return CMM.JSON.jsonWrite(false, "There was a problem: " + ex.Message);
            }
            finally
            {
                data.Dispose();
            }

            return CMM.JSON.jsonWrite(true, this.NielsenWeeklyAQHBookID.ToString());
        }       
        /*************************************************************************/

        /*************************************************************************/       
        public static CMM.NielsenWeeklyAQHBook Find(NielsenWeeklyAQHBook[] bookList, string nielsenWeeklyAQHBookName)
        {
            CMM.NielsenWeeklyAQHBook market = new NielsenWeeklyAQHBook();
            market.NielsenWeeklyAQHBookName = "N/A";

            for (int bookCounter = 0; bookCounter < bookList.Length; bookCounter++)
            {
                CMM.NielsenWeeklyAQHBook weeklyBook = bookList[bookCounter];
                if (weeklyBook.NielsenWeeklyAQHBookName == nielsenWeeklyAQHBookName)
                {
                    return weeklyBook;
                }
            }
            return market;
        }
        public static NielsenWeeklyAQHBook[] List()
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            NielsenWeeklyAQHBook[] list = null;
            int counter = 0;
            string localFunction = "NielsenWeeklyAQHBook.List()";

            try
            {

                data.StoredProcedure = "NielsenWeeklyAQHBook_Process";
                data.AddParam("@Type", "nielsen-weekly-aqh-book-list");
                dt = data.GetData(true, localFunction);
                list = new NielsenWeeklyAQHBook[dt.Rows.Count];
                foreach (DataRow row in dt.Rows)
                {
                    list[counter] = new NielsenWeeklyAQHBook();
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
        /*************************************************************************/
    }

}
