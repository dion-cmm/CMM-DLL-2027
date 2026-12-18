using System;
using System.Data;
namespace CMM
{
  
    public class WordList
    {

        #region
        private int MasterTableID = 539;
        

        public int WordListID = 0;
         public string WordListName = "";

        //for processing
        public bool MakeGlobal = false;

        public WordList() { }
        public WordList(int wordListID)
        {
            string localFunction = "WordList()";
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;

            try
            {
               
                data.StoredProcedure = "WordList_Process";
                data.AddParam("@Type", "word-list-information");
                data.AddParam("@WordListID", wordListID);
                dt = data.GetData(true, localFunction);

                foreach (DataRow row in dt.Rows)
                {
                    this.LoadRecord(row);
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
        public void LoadRecord(DataRow row)
        {
            try
            {
                this.WordListID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "WordListID"));                
                this.WordListName = DatabaseConnect.DataRowField(row, "WordListName");
            }
            catch (Exception ex)
            {
                Log log = new Log("VerbatimExclude.LoadRecord", Functions.WebsiteRootLocation());
                log.AddNote("Error", ex.Message);
                log.sendEmail = true;
                log.ErrorLog();
                
            }
        }
        public static WordList[] List()
        {
            string localFunction = "WordList.List()";
            int numRows = 0;
            int counter = 0;
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            WordList[] theList = new WordList[0];

            try
            {
               
                data.StoredProcedure = "WordList_Process";
                data.AddParam("@Type", "word-list-list");
                dt = data.GetData(true, localFunction);
                numRows = dt.Rows.Count;
                theList = new WordList[numRows];
                foreach (DataRow row in dt.Rows)
                {
                    theList[counter] = new WordList();
                    theList[counter].LoadRecord(row);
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
        public void Update(string fieldName, object fieldValue, bool trackChanges = false)
        {
            CMM.Data.UpdateField(this.MasterTableID, fieldName, this.WordListID, fieldValue, trackChanges);
        }
        public static string Update(int wordListID, string fieldName, object fieldValue, bool trackChanges = false)
        { 
            WordList word = new WordList(wordListID);
            word.Update(fieldName, fieldValue, trackChanges);
            return CMM.JSON.jsonWrite(true, "success");
        }


        public static JSONMessage Validate(string verbatimText, int language = 1)
        {
            JSONMessage jsonMessage = new JSONMessage();

            WordList[] wordList = WordList.List();

            string[] verbatimArray = Functions.Split(verbatimText, " ");

            for (int verbatimCount = 0; verbatimCount < verbatimArray.Length; verbatimCount++)
            {
                string verbatimWord = Functions.LowerCase(verbatimArray[verbatimCount]);

                for (int wordCounter = 0; wordCounter < wordList.Length; wordCounter++)
                {
                    WordList word = wordList[wordCounter];

                    if (word.WordListName == verbatimWord)
                    {
                        jsonMessage.success = true;
                        jsonMessage.message = "Valid";
                        return jsonMessage;
                    }
                }
            }


            jsonMessage.success = false;
            jsonMessage.message = Messages.GetMessage(73, language);

            return jsonMessage;
        }

        #endregion
    }
}
