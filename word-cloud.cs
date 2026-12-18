using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Drawing;
using WordCloudSharp;
using static CMM.ResearchAnalystReport;
using System.Drawing.Imaging;

namespace CMM
{
    public class WordCloud
    {

        //dion_delete - remove WordCloudTags tabls
        #region
        /*************************************************************************/
        private int MasterTableID = 259;
        /*************************************************************************/

        /*************************************************************************/
        public int WordCloudID = 0;
        public int WordCloudProjectQuestionID = 0;
        public string Word = "";
        public bool ValidWord = false;

        //dion_delete public string DisplayWord = "";
        //dion_delete_  public bool IgnoreWord = false;
        //dion_delete public int SentimentValue = 0;
        //dion_Delete public int DayPart = 0;

        public int DataID = 0;
        public int UserSurveyID = 0;

       //dion_delete public int SurveyPostID = 0;
        public int WordCloudProjectQuestionDataID = 0;
        public int WordCloudOptionID = 0;

        //computed fielld
        public double Percentage = 0;
        public int GroupNumber = 0;

        //7.9.21
        public int NumRecords = 0;

        public UserSurveyData UserSurveyData = new UserSurveyData();
        #endregion
        /*************************************************************************/

        /*************************************************************************/
        #region
        public WordCloud() { }
        public WordCloud(int wordCloudID)
        {
            string localFunction = "WordCloud()";
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;

           
            try
            {

                data.StoredProcedure = "WorldCloud_Process";
                data.AddParam("@Type", "word-cloud-information");
                data.AddParam("@WordCloudID", wordCloudID);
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
        public WordCloud(string word, int projectID)
        {
            string localFunction = "WordCloud()";
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;

            try
            {

                data.StoredProcedure = "WorldCloud_Process";
                data.AddParam("@Type", "word-cloud-information-by-work");
                data.AddParam("@Word", word);
                data.AddParam("@ProjectID", projectID);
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
        public void LoadRecord(DataRow row, string function, bool groupCount = false)
        {
            string localFunction = "WordCloud.LoadRecord(" + function + ")";
            try
            {
                if (!groupCount)
                {
                    this.WordCloudID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "WordCloudID", localFunction));
                    this.WordCloudProjectQuestionID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "WordCloudProjectQuestionID", localFunction));
                    this.WordCloudOptionID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "WordCloudOptionID", localFunction));
                    this.UserSurveyID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "UserSurveyID", localFunction));
                    this.DataID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "DataID", localFunction));
                    this.WordCloudProjectQuestionDataID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "WordCloudProjectQuestionDataID", localFunction));

                    this.Word = DatabaseConnect.DataRowField(row, "Word", localFunction);
                    this.ValidWord = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "ValidWord", localFunction));

                    //dion delete
                    //this.DisplayWord = DatabaseConnect.DataRowField(row, "DisplayWord", localFunction);
                    //if (string.IsNullOrEmpty(this.DisplayWord))
                    //                    {
                    //                      this.DisplayWord = this.Word;
                    //                }
                }
                else
                {
                    this.Word = DatabaseConnect.DataRowField(row, "Word", localFunction);
                  //  this.DisplayWord = DatabaseConnect.DataRowField(row, "DisplayWord", localFunction);
                    this.NumRecords = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "NumRecords", localFunction));
//                    if (string.IsNullOrEmpty(this.DisplayWord))
  //                  {
    //                    this.DisplayWord = this.Word;
      //              }
                }
            }
            catch (Exception ex)
            {
                Log log = new Log(function, Functions.WebsiteRootLocation());
                log.AddNote("Error", ex.Message);
                log.sendEmail = true;
                log.ErrorLog();
                
            }
        }
        #endregion
        /*************************************************************************/

        /*************************************************************************/
        #region
        public void Update(string fieldName, object fieldValue, bool trackChanges = false)
        {
            CMM.Data.UpdateField(this.MasterTableID, fieldName, this.WordCloudID, fieldValue, trackChanges);
        }
        public static string Update(int wordCloudID, string fieldName, object fieldValue, bool trackChanges = false)
        {
            WordCloud wordCloud = new WordCloud(wordCloudID);
            wordCloud.Update(fieldName, fieldValue, trackChanges);
            return CMM.JSON.jsonWrite(true, "success");
        }
        public static void UpdateFormField(int wordCloudID, string fieldName)
        {
            string updateFieldName = fieldName + wordCloudID;

            bool fieldValue = CMM.Functions.FormDataBool(updateFieldName);

            CMM.WordCloud.Update(wordCloudID, fieldName, fieldValue);


        }
        public string Add()
        {
            string localFunction = "WordCloudExclude.Add()";

            DatabaseConnect data = new DatabaseConnect();
            try
            {

                data.StoredProcedure = "WorldCloud_Process";
                data.AddParam("@Type", "word-cloud-add");
                data.AddParam("@WordCloudProjectQuestionID", this.WordCloudProjectQuestionID);
                data.AddParam("@Word", this.Word);
                data.AddParam("@DataID", this.DataID);
                data.AddParam("@UserSurveyID", this.UserSurveyID);
                data.AddParam("@WordCloudProjectQuestionDataID", this.WordCloudProjectQuestionDataID);
                this.WordCloudID = data.NewID(true);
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
                data.Dispose();
            }

            if (this.WordCloudID > 0)
            {
                return CMM.JSON.jsonWrite(true, this.WordCloudID.ToString());
            }
            else
            {
                return CMM.JSON.jsonWrite(false, "Couldn't add the word");

            }


        }
        #endregion
        /*************************************************************************/

        /*************************************************************************/
        /* DELETE * /
        /*************************************************************************/
        #region
        public static void DION_DELET_IgnoreDataWord(int wordCloudOptionID, int wordCloudID, bool ingoreValue)
        {
            WordCloud wordCloud = new WordCloud(wordCloudID);
            wordCloud.Update("IgnoreWord", Functions.CBoolToNumber(ingoreValue));


        }
        public static void DION_DELETE_IgnoreGlobally(int wordCloudOptionID)
        {
            //get reference to the option
            WordCloudOption wordCloudOption = new WordCloudOption(wordCloudOptionID);
            wordCloudOption.Update("IgnoreWord", 1);

            //let's see if we can find the word
            WordCloudOption findWordCloudOption = WordCloudOption.FindGlobalWord(wordCloudOption.DisplayWord);
            if (findWordCloudOption.WordCloudOptionID == 0)
            {
                //if we didn't find it, let' add it
                findWordCloudOption.Word = wordCloudOption.DisplayWord;
                findWordCloudOption.WordCloudProjectQuestionID = 0;
                // findWordCloudOption.Add();
            }

            //this will update the gloabl to Ingor
            findWordCloudOption.Update("IgnoreWord", 1);

        }
        public static void DION_DELETE_UpdateDisplayWordGlobally(int wordCloudOptionID, string displayWord)
        {
            //get reference to the option
            WordCloudOption wordCloudOption = new WordCloudOption(wordCloudOptionID);

            //let's see if we can find the word
            WordCloudOption findWordCloudOption = WordCloudOption.FindGlobalWord(wordCloudOption.DisplayWord);
            if (findWordCloudOption.WordCloudOptionID == 0)
            {
                //if we didn't find it, let' add it
                findWordCloudOption.Word = wordCloudOption.DisplayWord;
                findWordCloudOption.WordCloudProjectQuestionID = 0;
                //findWordCloudOption.Add();
            }

            //this will update the gloabl to Ingor
            findWordCloudOption.Update("DisplayWord", displayWord);

        }
        public static void DION_DELETEgnoreByProject(int wordCloudOptionID, bool checkedValue)
        {
            //get reference to the option
            WordCloudOption wordCloudOption = new WordCloudOption(wordCloudOptionID);
            wordCloudOption.Update("IgnoreWord", checkedValue);
        }

        #endregion

        /*************************************************************************/
        #region
        public static WordCloud[] List(int wordCloudProjectQuestionID)
        {
            string localFunction = "WordCloud.List(wordCloudProjectQuestionID)";
            int numRows = 0;
            int counter = 0;
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            WordCloud[] theList = new WordCloud[0];

            try
            {

                data.StoredProcedure = "WorldCloud_Process";
                data.AddParam("@Type", "word-cloud-list");
                data.AddParam("@WordCloudProjectQuestionID", wordCloudProjectQuestionID);
                dt = data.GetData(true, localFunction);
                numRows = dt.Rows.Count;
                theList = new WordCloud[numRows];
                foreach (DataRow row in dt.Rows)
                {
                    theList[counter] = new WordCloud();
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
        public static WordCloud[] ListByGroup(int wordCloudProjectQuestionID)
        {
            string localFunction = "WordCloud.ListByGroup(wordCloudProjectQuestionID)";
            int numRows = 0;
            int counter = 0;
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            WordCloud[] theList = new WordCloud[0];

            try
            {

                data.StoredProcedure = "WorldCloud_Process";
                data.AddParam("@Type", "word-cloud-list-group");
                data.AddParam("@WordCloudProjectQuestionID", wordCloudProjectQuestionID);
                dt = data.GetData(true, localFunction);
                numRows = dt.Rows.Count;
                theList = new WordCloud[numRows];
                foreach (DataRow row in dt.Rows)
                {
                    theList[counter] = new WordCloud();
                    theList[counter].LoadRecord(row, localFunction,true);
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
        public static WordCloud[] ListByWordCloudOption(int wordCloudOptionID)
        {
            string localFunction = "WordCloud.ListByWordCloudOption(wordCloudOptionID)";
            int numRows = 0;
            int counter = 0;
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            WordCloud[] theList = new WordCloud[0];

            try
            {

                data.StoredProcedure = "WorldCloud_Process";
                data.AddParam("@Type", "word-cloud-list-by-word-cloud-option");
                data.AddParam("@wordCloudOptionID", wordCloudOptionID);
                dt = data.GetData(true, localFunction);
                numRows = dt.Rows.Count;
                theList = new WordCloud[numRows];
                foreach (DataRow row in dt.Rows)
                {
                    theList[counter] = new WordCloud();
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

        public static WordCloud[] ListByContext(int wordCloudProjectQuestionID, int wordCloudOptionID)
        {
            string localFunction = "WordCloud.List(wordCloudProjectQuestionID)";
            int numRows = 0;
            int counter = 0;
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            WordCloud[] theList = new WordCloud[0];

            try
            {

                data.StoredProcedure = "WorldCloud_Process";
                data.AddParam("@Type", "word-cloud-get-word-phrase");
                data.AddParam("@WordCloudProjectQuestionID", wordCloudProjectQuestionID);
                data.AddParam("@WordCloudOptionID", wordCloudOptionID);
                dt = data.GetData(true, localFunction);
                numRows = dt.Rows.Count;
                theList = new WordCloud[numRows];
                foreach (DataRow row in dt.Rows)
                {
                    theList[counter] = new WordCloud();
                    theList[counter].LoadRecord(row, localFunction);
                    theList[counter].UserSurveyData.LoadRecord(row, localFunction);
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
        public static string HighlightWord(string verbatim, string findWord)
        {
            string newResult = "";

            string styleResult = "<span class='word-cloud-found-word'>" + findWord + "</span>";

            newResult = Functions.ReplaceString(verbatim, findWord, styleResult, StringComparison.OrdinalIgnoreCase);

            return newResult;
        }
        public static WordCloudOption[] GenerateImageResults(CMM.WordCloudProjectQuestion wordCloudProjectQuestions)
        {
            int wordCloudProjectQuestionID = wordCloudProjectQuestions.WordCloudProjectQuestionID;
            WordCloudOption[] wordCloudOptionList = CMM.WordCloudOption.GetResults(wordCloudProjectQuestionID, null, true, true, false, true, false,"",0,0);
            WordCloud[] wordCloudList = WordCloud.List(wordCloudProjectQuestionID);

            wordCloudOptionList = Array.FindAll(wordCloudOptionList, x => x.ShowImage == true);

           // wordCloudOptionList = CalculateGroups(wordCloudOptionList);

            //assign randoman number
            for (int counter = 0; counter < wordCloudOptionList.Length; counter++)
            {
                WordCloudOption wordCloudOption = wordCloudOptionList[counter];
                //create a random number
                wordCloudOption.RandomNumber = Functions.RandomNumber(400000, wordCloudOption.WordCloudOptionID);

                wordCloudOption.FontColorType = CMM.WordCloudOption.CreateRandomTopicNumber(wordCloudProjectQuestions, wordCloudOption.RandomNumber);
                wordCloudOption.FontColor = CMM.WordCloudOption.WordCloudGetFontColor(wordCloudProjectQuestions, wordCloudOption.FontColorType);

            }

            Array.Sort(wordCloudOptionList, delegate (WordCloudOption x, WordCloudOption y) { return x.RandomNumber.CompareTo(y.RandomNumber); });

            //now set the color

            return wordCloudOptionList;
        }
        public static WordCloudOption[] DION_DELETE_CalculateGroups(WordCloudOption[] wordCloudOptionList)
        {
            //create a list
            List<int> list = new List<int>();

            //loop through each word and apply the number            
            for (int counter = 0; counter < wordCloudOptionList.Length; counter++)
            {
                CMM.WordCloudOption wordCloudOption = wordCloudOptionList[counter];
                list.Add(wordCloudOption.NumDisplayWordHits);
            }

            //this will dupe out the list
            list = list.Distinct().ToList();
            list.Sort();

            int groupCounter = -1;

            foreach (int value in list)
            {
                groupCounter++;

                for (int wordCount = 0; wordCount < wordCloudOptionList.Length; wordCount++)
                {
                    WordCloudOption wordCloudOption = wordCloudOptionList[wordCount];
                    if (wordCloudOption.NumDisplayWordHits == value)
                    {
                       // wordCloudOption.GroupNumber = groupCounter;
                    }
                }
            }

            return wordCloudOptionList;

        }
        public static WordCloudOption[] SortByCount(WordCloudOption[] wordCloudOptionList)
        {
           CMM.WordCloudOption[] filteredList = wordCloudOptionList.OrderByDescending(t => t.NumDisplayWordHits).ToArray();
            return filteredList;
        }
        #endregion
        /*************************************************************************/

        /*************************************************************************/
        #region
        public static WordCloud FindCurrentWord(string checkWord, WordCloud[] wordCloudList)
        {
            WordCloud foundWordCloud = new WordCloud();

            for (int counter = 0; counter < wordCloudList.Length; counter++)
            {
                WordCloud checkWordCloud = wordCloudList[counter];
                if (checkWordCloud.Word == checkWord)
                {
                    return checkWordCloud;
                }
            }

            return foundWordCloud;
        }
        public static WordCloudOption FindCurrentExcludeWord(string checkWord, WordCloudOption[] wordExcludeCloudList)
        {
            WordCloudOption foundWordExcludeCloud = new WordCloudOption();

            for (int counter = 0; counter < wordExcludeCloudList.Length; counter++)
            {
                WordCloudOption checkExcludeWordCloud = wordExcludeCloudList[counter];
                if (checkExcludeWordCloud.Word == checkWord)
                {
                    return checkExcludeWordCloud;
                }
            }

            return foundWordExcludeCloud;
        }
        public static string ClearOutEndingPunctiation(string checkWord)
        {
            string punctiationList = ". , ; | \\ / ?";
            string[] arrayList = Functions.Split(punctiationList, " ");

            try
            {
                if (checkWord.Length > 0)
                {
                    for (int counter = 0; counter < arrayList.Length; counter++)
                    {
                        string checkChar = arrayList[counter];
                        string lastChar = Functions.cmm_right(checkWord, 1);
                        if (lastChar == checkChar)
                        {
                            checkWord = Functions.cmm_left(checkWord, checkWord.Length - 1);
                            break;
                        }
                    }

                }
            }

            catch (Exception)
            {
                return checkWord;
            }

            return checkWord;

        }
        #endregion
        /*************************************************************************/

        /*************************************************************************/
        public static void UpdateDisplayWord(int wordCloudOptionID, string displayWord, bool tagGlobally)
        {
            //get reference to the option
            WordCloudOption wordCloudOption = new WordCloudOption(wordCloudOptionID);
            wordCloudOption.Update("DisplayWord", displayWord);

            if (tagGlobally)
            {
              //  UpdateDisplayWordGlobally(wordCloudOptionID, displayWord);
            }
        }

        public static void UpdateValidWordSetings()
        {
            string[] wordCloudIDList = Functions.Split(Functions.FormData("WordCloudID"));
            int wordCloudProjectQuestionID = CMM.Functions.FormDataNumber("WordCloudProjectQuestionID");

            for (int counter = 0; counter < wordCloudIDList.Length; counter++)
            {
                int wordCloudID = Functions.cmm_cint(wordCloudIDList[counter]);

                if (wordCloudID > 0)
                {
                    bool validWord = Functions.FormDataBool("WordCloudID_" + wordCloudID);
                    WordCloud.Update(wordCloudID, "ValidWord", validWord, false);

                }
            }

            //now update the counts
            UdpateWordCloudOptionHits(wordCloudProjectQuestionID);

        }
        public static void UdpateWordCloudOptionHits(int wordCloudProjectQuestionID)
        {
            string localFunction = "WordCloud.List(wordCloudProjectQuestionID)";
            DatabaseConnect data = new DatabaseConnect();

            try
            {

                data.StoredProcedure = "WorldCloud_Process";
                data.AddParam("@Type", "word-cloud-option-update-counts");
                data.AddParam("@WordCloudProjectQuestionID", wordCloudProjectQuestionID);
                data.Execute();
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
                data.Dispose();
            }
        }
        /*************************************************************************/

    }

    /*************************************************************************/
    /*************************************************************************/
   
    /*************************************************************************/
    /*************************************************************************/
    public class WordCloudOption
    {
        #region
        /*************************************************************************/
        private int MasterTableID = 221;
        /*************************************************************************/

        /*************************************************************************/
        public int WordCloudOptionID = 0;
        public int WordCloudProjectQuestionID = 0;
        public string Word = "";
         public string DisplayWord = "";
      //dion_Delete  public bool IgnoreWord = false;
        public bool ShowImage = false;
        //dion_delete public int SentimentValue = 0;
       //dion_Delete public bool IsAPhrase = false;
        //dion_Delete  public int DayPart = 0;
        public bool HideWord = false;

        public int NumHits = 0;
        public int NumIgnoreHits = 0;

        public int NumDisplayWordHits = 0;
        public double PercentageHits = 0;

        public string DateAdded = "";
        public string AddedBy = "";

        //used for processing
        //dion_delete public int GroupNumber = 0;
        public int RandomNumber = 0;
        public int FontSize = 0;
        public int FontColorType = 1;
        public string FontColor = "";
        public int ApproxWidth = 0;

        //for filtering
        public bool ValidRecord = false;
        #endregion
        /*************************************************************************/

        /*************************************************************************/
        #region
        public WordCloudOption() { }
        public WordCloudOption(int wordCloudOptionID)
        {
            string localFunction = "WordCloudOption()";
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;

            try
            {

                data.StoredProcedure = "WorldCloud_Process";
                data.AddParam("@Type", "word-cloud-option-information");
                data.AddParam("@WordCloudOptionID", wordCloudOptionID);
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
            string localFunction = "WordCloudOption.LoadRecord()";
            try
            {
                this.WordCloudOptionID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "WordCloudOptionID", localFunction));
                this.WordCloudProjectQuestionID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "WordCloudProjectQuestionID", localFunction));
                this.DisplayWord = DatabaseConnect.DataRowField(row, "DisplayWord", localFunction);
                this.Word = DatabaseConnect.DataRowField(row, "Word", localFunction);
                this.ShowImage = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "ShowImage", localFunction));
                this.HideWord = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "HideWord", localFunction));
                // this.IsAPhrase = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "IsAPhrase", localFunction));
                this.NumHits = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "NumHits", localFunction));
                this.NumIgnoreHits = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "NumIgnoreHits", localFunction));

                this.DateAdded = DatabaseConnect.DataRowField(row, "DateAdded", localFunction);
                this.AddedBy = DatabaseConnect.DataRowField(row, "AddedBy", localFunction);
                
            }
            catch (Exception ex)
            {
                Log log = new Log("WordCloudExclude.LoadRecord", Functions.WebsiteRootLocation());
                log.AddNote("Error", ex.Message);
                log.sendEmail = true;
                log.ErrorLog();
                
            }
        }
        #endregion
        /*************************************************************************/

        /*************************************************************************/
        #region
        public void Update(string fieldName, object fieldValue, bool trackChanges = false)
        {
            CMM.Data.UpdateField(this.MasterTableID, fieldName, this.WordCloudOptionID, fieldValue, trackChanges);
        }
        public static string Update(int wordCloudOptionID, string fieldName, object fieldValue, bool trackChanges = false)
        {
            WordCloudOption word = new WordCloudOption(wordCloudOptionID);
            word.Update(fieldName, fieldValue, trackChanges);
            return CMM.JSON.jsonWrite(true, "success");
        }
        public string Add1()
        {
            string localFunction = "WordCloudExclude.Add()";
            DatabaseConnect data = new DatabaseConnect();


            if (string.IsNullOrEmpty(this.Word))
            {
                return CMM.JSON.jsonWrite(false, "Please enter a Word");
            }

            try
            {

                data.StoredProcedure = "WorldCloud_Process";
                data.AddParam("@Type", "word-cloud-option-add");
                data.AddParam("@WordCloudProjectQuestionID", this.WordCloudProjectQuestionID);
                data.AddParam("@Word", this.Word);
                this.WordCloudOptionID = data.NewID(true);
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
                data.Dispose();
            }

            if (this.WordCloudOptionID > 0)
            {

                return CMM.JSON.jsonWrite(true, this.WordCloudOptionID.ToString());
            }
            else
            {
                return CMM.JSON.jsonWrite(false, "Couldn't add the word");

            }


        }
         public string Remove()
        {
            this.Update("DateRemoved", "getdate()");
            this.Update("RemovedBy", Functions.CurrentUser());

            return CMM.JSON.jsonWrite(true, "success");
        }
        #endregion
        /*************************************************************************/

        /*************************************************************************/
        #region
        public static WordCloudOption[] List(int wordCloudProjectQuestionID)
        {
            string localFunction = "WordCloudExclude.List()";
            int numRows = 0;
            int counter = 0;
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            WordCloudOption[] theList = new WordCloudOption[0];

            try
            {

                data.StoredProcedure = "WorldCloud_Process";
                data.AddParam("@Type", "word-cloud-option-list");
                data.AddParam("@wordCloudProjectQuestionID", wordCloudProjectQuestionID);
                dt = data.GetData(true, localFunction);
                numRows = dt.Rows.Count;
                theList = new WordCloudOption[numRows];
                foreach (DataRow row in dt.Rows)
                {
                    theList[counter] = new WordCloudOption();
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
        public static int GetNumHiddenWords(WordCloudOption[] wordCloudOptionList)
        {
            WordCloudOption[]  filteredList = Array.FindAll(wordCloudOptionList, x => x.HideWord == true);

            return filteredList.Length;
        }
        public static int GetNumNonHiddenWords(WordCloudOption[] wordCloudOptionList)
        {
            WordCloudOption[] filteredList = Array.FindAll(wordCloudOptionList, x => x.HideWord == false);

            return filteredList.Length;
        }
        public static int GetNumShowInImageWords(WordCloudOption[] wordCloudOptionList)
        {
            WordCloudOption[] filteredList = Array.FindAll(wordCloudOptionList, x => x.ShowImage == true);

            return filteredList.Length;
        }
        public static int GetNumDontShowInImageWords(WordCloudOption[] wordCloudOptionList)
        {
            WordCloudOption[] filteredList = Array.FindAll(wordCloudOptionList, x => x.ShowImage == false);

            return filteredList.Length;
        }

        public static WordCloudOption[] GetResults(int wordCloudProjectQuestionID, WordCloudOption[] wordCloudOptionList = null, bool debugStatus = false, bool filterShowInImageYes = true, bool filterShowInImageNo = true, bool showNonHiddenWords= true, bool showHiddenWords = true, string searchWord = "", int minNumHits = 0, int showTopHits = 0)
        {
            /****************************************************************/
            //if we are NOT debugging, then get some form values
            /****************************************************************/
            #region
            if (!debugStatus)
            {
                filterShowInImageYes = Functions.FormDataBool("WordCloudProjectQuestionFilterShowInImageYes");
                filterShowInImageNo = Functions.FormDataBool("WordCloudProjectQuestionFilterShowInImageNo");
                searchWord = Functions.LowerCase(Functions.FormData("WordSearch"));
                minNumHits = Functions.FormDataNumber("ShowMinHits");
                showTopHits = Functions.FormDataNumber("ShowTopHits");
                showHiddenWords = Functions.FormDataBool("ShowHiddenWords");
                showNonHiddenWords = Functions.FormDataBool("ShowNonHiddenWords");
            }
            #endregion


            /****************************************************************/
            //get the word option list with the number of word hits
            /****************************************************************/
            if (wordCloudOptionList == null)
            {
               wordCloudOptionList = WordCloudOption.List(wordCloudProjectQuestionID);
            }

            /**************************************************************/
            //set all the filters to FALSE
            /**************************************************************/
            #region
            for (int counter = 0; counter < wordCloudOptionList.Length; counter++)
            {
                WordCloudOption wordCloudOption = wordCloudOptionList[counter];
                wordCloudOption.ValidRecord = false;
            }
            #endregion

            /**************************************************************/
            //Compute # Hits
            /**************************************************************/
            wordCloudOptionList = WordCloudOption.ComputeDisplayWordHits(wordCloudOptionList);


            /**************************************************************/
            //let's filter out if we have a word search
            /**************************************************************/
            #region
            if (!string.IsNullOrEmpty(searchWord))
            {
                for (int counter = 0; counter < wordCloudOptionList.Length; counter++)
                {
                    WordCloudOption wordCloudOption = wordCloudOptionList[counter];
                    wordCloudOption.ValidRecord = false;

                    int findDisplayWord = 0;
                    int findWord = 0;


                    findDisplayWord = Functions.FindStringLocation(0, Functions.LowerCase(wordCloudOption.DisplayWord), searchWord);
                    findWord = Functions.FindStringLocation(0, Functions.LowerCase(wordCloudOption.Word), searchWord);

                    if ((findDisplayWord >= 0) || (findWord >= 0))
                    {
                        wordCloudOption.ValidRecord = true;
                    }
                }
                wordCloudOptionList = Array.FindAll(wordCloudOptionList, x => x.ValidRecord == true);
            }
            #endregion

            /**************************************************************/
            //let's filter out the records based on view Image
            /**************************************************************/
            #region                      
            for (int counter = 0; counter < wordCloudOptionList.Length; counter++)
            {
                WordCloudOption wordCloudOption = wordCloudOptionList[counter];
                wordCloudOption.ValidRecord = false;
            }

            //filter out the show in image options
            for (int counter = 0; counter < wordCloudOptionList.Length; counter++)
            {
                WordCloudOption wordCloudOption = wordCloudOptionList[counter];

                if ((filterShowInImageYes) && (wordCloudOption.ShowImage))
                {
                    wordCloudOption.ValidRecord = true;
                }
                if ((filterShowInImageNo) && (!wordCloudOption.ShowImage))
                {
                    wordCloudOption.ValidRecord = true;
                }
            }
            wordCloudOptionList = Array.FindAll(wordCloudOptionList, x => x.ValidRecord == true);
            #endregion

            /**************************************************************/
            //let's filter out the records based on hidden/non-hidden
            /**************************************************************/
            #region                      
            for (int counter = 0; counter < wordCloudOptionList.Length; counter++)
            {
                WordCloudOption wordCloudOption = wordCloudOptionList[counter];
                wordCloudOption.ValidRecord = false;
            }
           
            for (int counter = 0; counter < wordCloudOptionList.Length; counter++)
            {
                WordCloudOption wordCloudOption = wordCloudOptionList[counter];

                if ((showHiddenWords) && (wordCloudOption.HideWord))
                {
                    wordCloudOption.ValidRecord = true;
                }
                if ((showNonHiddenWords) && (!wordCloudOption.HideWord))
                {
                    wordCloudOption.ValidRecord = true;
                }
            }
            wordCloudOptionList = Array.FindAll(wordCloudOptionList, x => x.ValidRecord == true);
            #endregion



            /**************************************************************/
            //let's do some filtering            
            /**************************************************************/
            #region
            if (minNumHits > 1)
            {
                for (int counter = 0; counter < wordCloudOptionList.Length; counter++)
                {
                    WordCloudOption wordCloudOption = wordCloudOptionList[counter];
                    wordCloudOption.ValidRecord = false;

                    if (wordCloudOption.NumDisplayWordHits >= minNumHits)
                    {
                        wordCloudOption.ValidRecord = true;
                    }
                }
                wordCloudOptionList = Array.FindAll(wordCloudOptionList, x => x.ValidRecord == true);
            }
            //sort to get the highest hits first
            Array.Sort(wordCloudOptionList, delegate (WordCloudOption x, WordCloudOption y) { return x.NumDisplayWordHits.CompareTo(y.NumDisplayWordHits); });
            Array.Reverse(wordCloudOptionList);

            if (showTopHits > 0)
            {
                int mostRecentNumHits = 0;
                int topHitCounter = 0;
                for (int counter = 0; counter < wordCloudOptionList.Length; counter++)
                {
                    WordCloudOption wordCloudOption = wordCloudOptionList[counter];
                    wordCloudOption.ValidRecord = false;

                    topHitCounter++;

                    if (topHitCounter <= showTopHits)
                    {
                        wordCloudOption.ValidRecord = true;
                        mostRecentNumHits = wordCloudOption.NumDisplayWordHits;
                    }

                    //or if it's the same number as the max
                    if (wordCloudOption.NumDisplayWordHits == mostRecentNumHits)
                    {
                        wordCloudOption.ValidRecord = true;

                    }
                }
                wordCloudOptionList = Array.FindAll(wordCloudOptionList, x => x.ValidRecord == true);
            }
            #endregion


            /**************************************************************/
            //let's compute percentages 
            /**************************************************************/
            #region
            int totalHits = 0;

            //let's compute the total number offhits
            for (int counter = 0; counter < wordCloudOptionList.Length; counter++)
            {
                CMM.WordCloudOption wordCloudOption = wordCloudOptionList[counter];
                totalHits += wordCloudOption.NumDisplayWordHits;
            }

            //let's compute the total number offhits
            for (int counter = 0; counter < wordCloudOptionList.Length; counter++)
            {
                CMM.WordCloudOption wordCloudOption = wordCloudOptionList[counter];
               
                double percentageHits = Functions.cmm_divide(wordCloudOption.NumDisplayWordHits, totalHits); 
                wordCloudOption.PercentageHits = percentageHits;
            }

            #endregion


            return wordCloudOptionList;
        }
        public static WordCloudOption[] ComputeDisplayWordHits(WordCloudOption[] wordCloudOptionList)
        {
            //now we are going to loop through all the records
            for (int wordCloudOptionCounter = 0; wordCloudOptionCounter < wordCloudOptionList.Length; wordCloudOptionCounter++)
            {
                WordCloudOption wordCloudOption = wordCloudOptionList[wordCloudOptionCounter];

                string displayWord = Functions.LowerCase(wordCloudOption.DisplayWord);

                //we are going to loop through it again, so we can add up all the words that are have the same "DisplayWord"
                for (int counter2 =0; counter2 < wordCloudOptionList.Length; counter2++)
                {
                    WordCloudOption wordCloudOption2 = wordCloudOptionList[counter2];

                    string displayWord2 = Functions.LowerCase(wordCloudOption2.DisplayWord);

                    if (displayWord == displayWord2)
                    {
                        wordCloudOption.NumDisplayWordHits+= wordCloudOption2.NumHits;
                    }

                }

            }

            return wordCloudOptionList;

        }
        public static int GetTotalFontSize(WordCloudOption[] optionList)
        {
            int totalSize = 0;

            for (int counter = 0; counter < optionList.Length; counter++)
            {
                CMM.WordCloudOption cloudOption =  optionList[counter];
                totalSize += cloudOption.ApproxWidth;
            }
            return totalSize;
        }

        public static int GetMaxWidth(WordCloudOption[] optionList)
        {
            int maxSize = 0;

            for (int counter = 0; counter < optionList.Length; counter++)
            {
                CMM.WordCloudOption cloudOption = optionList[counter];
               if (cloudOption.ApproxWidth>maxSize)
                {
                    maxSize = cloudOption.ApproxWidth;
                }
            }
            return maxSize;
        }
        public static int GetImageWidth(WordCloudOption[] optionList, CMM.WordCloudProjectQuestion wordCloudProjectQuestion)
        {
            int maxSize = GetMaxWidth(optionList);
            int totalFontSize = GetTotalFontSize(optionList);
            int numRows = wordCloudProjectQuestion.NumRows;

            int averageSize = Functions.cmm_cint(totalFontSize / numRows);
            if (maxSize > averageSize)
            {
                averageSize = maxSize + 50;
            }

            return averageSize;

        }

        public static WordCloudOption FindGlobalWord(string findWord)
        {
            WordCloudOption wordCloudOption = new WordCloudOption();
            string localFunction = "WordCloudOption()";
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;

            try
            {

                data.StoredProcedure = "WorldCloud_Process";
                data.AddParam("@Type", "word-cloud-option-global-find-by-word");
                data.AddParam("@FindWord", findWord);
                dt = data.GetData(true, localFunction);

                foreach (DataRow row in dt.Rows)
                {
                    wordCloudOption.LoadRecord(row);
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

            return wordCloudOption;
        }


        public static WordCloudOption[] SimilarWordList(int wordCloudOptionID)
        {
            string localFunction = "WordCloudOption.SimilarWordList()";
            int numRows = 0;
            int counter = 0;
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            WordCloudOption[] theList = new WordCloudOption[0];

            try
            {

                data.StoredProcedure = "WorldCloud_Process";
                data.AddParam("@Type", "word-cloud-option-similar-words");
                data.AddParam("@WordCloudOptionID", wordCloudOptionID);
                dt = data.GetData(true, localFunction);
                numRows = dt.Rows.Count;
                theList = new WordCloudOption[numRows];
                foreach (DataRow row in dt.Rows)
                {
                    theList[counter] = new WordCloudOption();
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

        public static int GetNumHits(int wordCloudOptionID)
        {
            CMM.WordCloudOption wordCloudOption = new WordCloudOption(wordCloudOptionID);

            return wordCloudOption.NumHits;
        }
        #endregion
        /*************************************************************************/

        /*************************************************************************/
        #region
        public static int CreateRandomTopicNumber(WordCloudProjectQuestion wordCloudProjectQuestion, int seedValue)
        {
            int[] randomOptions = new int[6];

            //initialize
            for (int counter = 0; counter < randomOptions.Length; counter++)
            {
                randomOptions[counter] = new int();
                randomOptions[counter] = 0;
            }

            if (wordCloudProjectQuestion.UseTopicColor1)
            {
                randomOptions[1] = 1;
            }
            if (wordCloudProjectQuestion.UseTopicColor2)
            {
                randomOptions[2] = 2;
            }
            if (wordCloudProjectQuestion.UseTopicColor3)
            {
                randomOptions[3] = 3;
            }
            if (wordCloudProjectQuestion.UseTopicColor4)
            {
                randomOptions[4] = 4;
            }
            if (wordCloudProjectQuestion.UseTopicColor5)
            {
                randomOptions[5] = 5;
            }

            randomOptions = Array.FindAll(randomOptions, x => x > 0);

            int numOptions = randomOptions.Length;
            int randomNumber = Functions.RandomNumber(numOptions, seedValue);

            randomNumber--;

            int topicNumber = randomOptions[randomNumber];
            return topicNumber;
        }



        public static int GetApproxWidth(string charValue, int fontSize)
        {
            double percentValue = 0;
            switch (charValue)
            {
                case "a":
                case "c":
                case "e":
                case "z":
                    percentValue = .446;
                    break;
                case "f":
                case "r":
                case "s":
                    percentValue = .336;
                        break;
                case "t":
                case "l":
                case "j":
                case "i":
                    percentValue = .28;
                        break;
                case "h":
                case "g":
                case "d":
                case "b":
                case "k":
                case "n":
                case "o":
                case "p":
                case "q":
                case "u":
                case "v":
                case "x":
                case "y":          
                    percentValue = .52;
                    break;
                case "m":
                    percentValue = .78;
                    break;
                case "w":
                    percentValue = .72;
                    break;
                case " ":
                    percentValue = .25;
                    break;
            }

            double calculatedPercent = fontSize * percentValue;

            return Functions.cmm_cint(calculatedPercent);
        }
        public void GetApproxWidth()
        {

            int totalWidth = 0;
            for (int charCounter = 0; charCounter < this.DisplayWord.Length; charCounter++)
            {
                string individualCharacter = this.DisplayWord[charCounter].ToString() ;
                int charWidth = GetApproxWidth(individualCharacter, this.FontSize);
                totalWidth += charWidth;
            }

            this.ApproxWidth = totalWidth;
        }
        public static WordCloudOption[] GetImageClassList(CMM.WordCloudProjectQuestion wordCloudProjectQuestion, CMM.WordCloudOption[] wordCloudOptionList)
        {
          //  int numberOfOptions = 0;

            int minFontSize = wordCloudProjectQuestion.FontSizeMin;
            int maxFontSize = wordCloudProjectQuestion.FontSizeMax;
            int fontRange = maxFontSize - minFontSize;

            int lowestHit = -1;
            double lowestPercentage = 0;
            double highestPercentage = 0;

            int highestHit = -1;
            for (int counter = 0; counter < wordCloudOptionList.Length; counter++)
            {
                WordCloudOption wordCloudOption = wordCloudOptionList[counter];
                

                if ((lowestHit == -1) || (wordCloudOption.NumDisplayWordHits < lowestHit))
                {
                    lowestHit = wordCloudOption.NumDisplayWordHits;
                    lowestPercentage = wordCloudOption.PercentageHits;
                }

                if ((highestHit == -1) || (wordCloudOption.NumDisplayWordHits > highestHit))
                {
                    highestHit = wordCloudOption.NumDisplayWordHits;
                    highestPercentage = wordCloudOption.PercentageHits;
                }

            }

            //now that we have the largest and the smallest, compute the multiple
            double fontMultiple = Functions.cmm_divide(highestHit, lowestHit);

            double computerMaxFontSize = fontMultiple * minFontSize;

            double perctageRange = (highestPercentage - lowestPercentage) * 100;
            double perPercentValue = Functions.cmm_divide(fontRange, perctageRange);
            if (computerMaxFontSize > maxFontSize)
            {
                perPercentValue = Functions.cmm_divide(fontRange, perctageRange);
            }



            for (int wordCounter = 0; wordCounter < wordCloudOptionList.Length; wordCounter++)
            {
                WordCloudOption wordCloudOption = wordCloudOptionList[wordCounter];

                double adjustPercentage = (wordCloudOption.PercentageHits * 100) - (lowestPercentage * 100);
                double adjustedFontSize = adjustPercentage * perPercentValue;
                adjustedFontSize += minFontSize;
                wordCloudOption.FontSize = Functions.cmm_cint(adjustedFontSize);

                wordCloudOption.GetApproxWidth();
            }

            return wordCloudOptionList;
        }

        public string WordCloudImageClass(WordCloudProjectQuestion wordCloudProjectQuestion)
        {
            string idName = "word-cloud-image-" + this.WordCloudOptionID;
            string fontColor = "";


            switch (this.FontColorType)
            {
                case 0:
                    fontColor = "#FFFFFF";
                    break;
                case 1:
                    fontColor = wordCloudProjectQuestion.TopicColor1;
                    break;
                case 2:
                    fontColor = wordCloudProjectQuestion.TopicColor2;
                    break;
                case 3:
                    fontColor = wordCloudProjectQuestion.TopicColor3;
                    break;
                case 4:
                    fontColor = wordCloudProjectQuestion.TopicColor4;
                    break;
                case 5:
                    fontColor = wordCloudProjectQuestion.TopicColor5;
                    break;

            }
            string wordSpan = "<span style=\"color: " + fontColor + "; font-size: " + this.FontSize + "px; z-index:1000;\"  class=\"word-class-draggable " + idName + "\" id=\"" + idName + "\">" + this.DisplayWord + "</span>&nbsp;";

            
            return wordSpan;

        }
        public static string WordCloudGetFontColor(WordCloudProjectQuestion wordCloudProjectQuestion, int fontColorType)
        {
            string fontColor = "";


            switch (fontColorType)
            {
                case 0:
                    fontColor = "#FFFFFF";
                    break;
                case 1:
                    fontColor = wordCloudProjectQuestion.TopicColor1;
                    break;
                case 2:
                    fontColor = wordCloudProjectQuestion.TopicColor2;
                    break;
                case 3:
                    fontColor = wordCloudProjectQuestion.TopicColor3;
                    break;
                case 4:
                    fontColor = wordCloudProjectQuestion.TopicColor4;
                    break;
                case 5:
                    fontColor = wordCloudProjectQuestion.TopicColor5;
                    break;

            }

            return fontColor;
        }
        public static string WriteImageClass(CMM.WordCloudOption[] wordCloudOptionList)
        {

            string imageClassStyle = "";

            imageClassStyle = "<style>" + System.Environment.NewLine;

            for (int counter = 0; counter < wordCloudOptionList.Length; counter++)
            {
                WordCloudOption wordCloudOption = wordCloudOptionList[counter];

                string imageID = "word-cloud-image-" + wordCloudOption.WordCloudOptionID;
                imageClassStyle += "." + imageID + System.Environment.NewLine;
                imageClassStyle += "{" + System.Environment.NewLine;
             //   imageClassStyle += "    font-size: " + wordCloudOption.FontSize + "px;";
                imageClassStyle += "    cursor: pointer;";
                imageClassStyle += "}" + System.Environment.NewLine;
            }


            imageClassStyle += "</style>" + System.Environment.NewLine;

            return imageClassStyle;


        }
        /*************************************************************************/

        #endregion
    }

    /*************************************************************************/
    /*************************************************************************/
    public class WordCloudClean
    {
        #region
        /*************************************************************************/
        private int MasterTableID = 419;
        /*************************************************************************/

        /*************************************************************************/
        public int WordCloudCleanID = 0;
        public string CleanWord = "";
        public string CleanWordReplace = "";
        public string DateAdded = "";
        public string AddedBy = "";
        public string DateRemoved = "";
        public string RemovedBy = "";
        #endregion
        /*************************************************************************/

        /*************************************************************************/
        #region
        public WordCloudClean() { }
        public WordCloudClean(int wordCloudCleanID)
        {
            string localFunction = "WordCloudClean()";
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;

            try
            {

                data.StoredProcedure = "WorldCloud_Process";
                data.AddParam("@Type", "word-cloud-clean-information");
                data.AddParam("@WordCloudCleanID", wordCloudCleanID);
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
            string localFunction = "WordCloudClean.LoadRecord(" + function + ")";
            try
            {
                this.WordCloudCleanID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "WordCloudCleanID", localFunction));
                this.CleanWord = DatabaseConnect.DataRowField(row, "CleanWord", localFunction);
                this.CleanWordReplace = DatabaseConnect.DataRowField(row, "CleanWordReplace", localFunction);
                this.DateAdded = DatabaseConnect.DataRowField(row, "DateAdded", localFunction);
                this.AddedBy = DatabaseConnect.DataRowField(row, "AddedBy", localFunction);
                this.DateRemoved = DatabaseConnect.DataRowField(row, "DateRemoved", localFunction);
                this.RemovedBy = DatabaseConnect.DataRowField(row, "RemovedBy", localFunction);
            }
            catch (Exception ex)
            {
                Log log = new Log("WordCloudExclude.LoadRecord", Functions.WebsiteRootLocation());
                log.AddNote("Error", ex.Message);
                log.sendEmail = true;
                log.ErrorLog();
                
            }
        }
        #endregion
        /*************************************************************************/

        /*************************************************************************/
        #region
        public void Update(string fieldName, object fieldValue, bool trackChanges = false)
        {
            CMM.Data.UpdateField(this.MasterTableID, fieldName, this.WordCloudCleanID, fieldValue, trackChanges);
        }
        public static string Update(int wordCloudCleanID, string fieldName, object fieldValue, bool trackChanges = false)
        {
            WordCloudClean wordCloudClean = new WordCloudClean(wordCloudCleanID);
            wordCloudClean.Update(fieldName, fieldValue, trackChanges);
            return CMM.JSON.jsonWrite(true, "success");
        }
        public string Add()
        {
            string localFunction = "WordCloudClean.Add()";
            DatabaseConnect data = new DatabaseConnect();


            if (string.IsNullOrEmpty(this.CleanWord))
            {
                return CMM.JSON.jsonWrite(false, "Please enter a Word");
            }

            try
            {

                data.StoredProcedure = "WorldCloud_Process";
                data.AddParam("@Type", "word-cloud-clean-add");
                data.AddParam("@CleanWord", this.CleanWord);
                data.AddParam("@CleanWordReplace", this.CleanWordReplace);
                data.AddParam("@UserName", CMM.Functions.CurrentUser());
                this.WordCloudCleanID = data.NewID(true);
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
                data.Dispose();
            }

            if (this.WordCloudCleanID > 0)
            {
                return CMM.JSON.jsonWrite(true, this.WordCloudCleanID.ToString());
            }
            else
            {
                return CMM.JSON.jsonWrite(false, "Couldn't add the word");

            }


        }
         public string Remove()
        {
            if (string.IsNullOrEmpty(this.DateRemoved))
            {
                this.Update("DateRemoved", "getdate()");
                this.Update("RemovedBy", Functions.CurrentUser());
            }
            return CMM.JSON.jsonWrite(true, "success");
        }
        #endregion
        /*************************************************************************/

        /*************************************************************************/
        public static WordCloudClean[] List()
        {
            string localFunction = "WordCloudClean.List()";
            int numRows = 0;
            int counter = 0;
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            WordCloudClean[] theList = new WordCloudClean[0];

            try
            {

                data.StoredProcedure = "WorldCloud_Process";
                data.AddParam("@Type", "word-cloud-clean-list");
                dt = data.GetData(true, localFunction);
                numRows = dt.Rows.Count;
                theList = new WordCloudClean[numRows];
                foreach (DataRow row in dt.Rows)
                {
                    theList[counter] = new WordCloudClean();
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
        /*************************************************************************/

        /*************************************************************************/
        public static string CleanWordProcess(WordCloudClean[] wordCloudCleanList, string initialWord)
        {
            for (int wordCounter = 0; wordCounter < wordCloudCleanList.Length; wordCounter++)
            {
                WordCloudClean cleanWord = wordCloudCleanList[wordCounter];

                initialWord = Functions.cmm_replace(initialWord, cleanWord.CleanWord, cleanWord.CleanWordReplace);
                initialWord = Functions.cmm_replace(initialWord, Functions.UpperCase(cleanWord.CleanWord), cleanWord.CleanWordReplace);
                initialWord = Functions.cmm_replace(initialWord, Functions.LowerCase(cleanWord.CleanWord), cleanWord.CleanWordReplace);

            }

            return initialWord;
        }
        /*************************************************************************/

    }

    /*************************************************************************/
    /*************************************************************************/
    public class WordCloudProject
    {
        /*************************************************************************/
        private int MasterTableID = 417;
        /*************************************************************************/

        /*************************************************************************/
        public int WordCloudProjectID = 0;
        public string WordCloudProjectName = "";
        public int ProjectID = 0;
         public string DateAdded = "";
        public string AddedBy = "";
         public string DateRemoved = "";
         public string RemovedBy = "";
        /*************************************************************************/

        /*************************************************************************/
        public WordCloudProject() { }
        public WordCloudProject(int wordCloudProjectID)
        {
            string localFunction = "WordCloudProject()";
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;

            try
            {

                data.StoredProcedure = "WorldCloud_Process";
                data.AddParam("@Type", "word-cloud-project-information");
                data.AddParam("@WordCloudProjectID", wordCloudProjectID);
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
        public static WordCloudProject FindWordCloudProjectByProject(int projectID)
        {
            string localFunction = "WordCloudProject.FindWordCloudProjectByProject()";
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            WordCloudProject wordCloudProject = new WordCloudProject();

            try
            {
                data.StoredProcedure = "WorldCloud_Process";
                data.AddParam("@Type", "word-cloud-project-find-from-project-id");
                data.AddParam("@ProjectID", projectID);
                dt = data.GetData(true, localFunction);
                foreach (DataRow row in dt.Rows)
                {
                    wordCloudProject.LoadRecord(row, localFunction);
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

            return wordCloudProject;
        }
        public void LoadRecord(DataRow row, string function)
        {
            string localFunction = "WordCloudProject.LoadRecord(" + function + ")";

            try
            {
                this.WordCloudProjectID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "WordCloudProjectID", localFunction));
                this.ProjectID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "ProjectID", localFunction));
                this.WordCloudProjectName = DatabaseConnect.DataRowField(row, "WordCloudProjectName", localFunction);
                this.DateAdded = DatabaseConnect.DataRowField(row, "DateAdded", localFunction);
                this.AddedBy = DatabaseConnect.DataRowField(row, "AddedBy", localFunction);
                this.DateRemoved = DatabaseConnect.DataRowField(row, "DateRemoved", localFunction);
                this.RemovedBy = DatabaseConnect.DataRowField(row, "RemovedBy", localFunction);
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
            CMM.Data.UpdateField(this.MasterTableID, fieldName, this.WordCloudProjectID, fieldValue, trackChanges);
        }
        public static string Update(int wordCloudProjectID, string fieldName, object fieldValue, bool trackChanges = false)
        {
            WordCloudProject wordCloudProject = new WordCloudProject(wordCloudProjectID);
            wordCloudProject.Update(fieldName, fieldValue, trackChanges);
            return CMM.JSON.jsonWrite(true, "success");
        }
        public string Add()
        {
            string localFunction = "WordCloudProject.Add()";

            DatabaseConnect data = new DatabaseConnect();

            try
            {

                data.StoredProcedure = "WorldCloud_Process";
                data.AddParam("@Type", "word-cloud-project-add");
                data.AddParam("@ProjectID", this.ProjectID);
                data.AddParam("@WordCloudProjectName", this.WordCloudProjectName);
                data.AddParam("@UserName", Functions.CurrentUser());
                this.WordCloudProjectID = data.NewID(true);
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
                data.Dispose();
            }

            if (this.WordCloudProjectID > 0)
            {
                return CMM.JSON.jsonWrite(true, this.WordCloudProjectID.ToString());
            }
            else
            {
                return CMM.JSON.jsonWrite(false, "Couldn't add the project");

            }

        }
         public string Remove()
        {
            if (string.IsNullOrEmpty(this.DateRemoved))
            {
                this.Update("DateRemoved", "getdate()");
                this.Update("RemovedBy", Functions.CurrentUser());
            }
            return CMM.JSON.jsonWrite(true, "success");
        }
        /*************************************************************************/

        /*************************************************************************/
        public static WordCloudProject[] List()
        {
            string localFunction = "WordCloudProject.List()";
            int numRows = 0;
            int counter = 0;
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            WordCloudProject[] theList = new WordCloudProject[0];

            try
            {

                data.StoredProcedure = "WorldCloud_Process";
                data.AddParam("@Type", "word-cloud-project-list");
                dt = data.GetData(true, localFunction);
                numRows = dt.Rows.Count;
                theList = new WordCloudProject[numRows];
                foreach (DataRow row in dt.Rows)
                {
                    theList[counter] = new WordCloudProject();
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
        /*************************************************************************/

    }

    /*************************************************************************/
    /*************************************************************************/
    public class WordCloudProjectQuestion
    {
        /*************************************************************************/
        public const int MasterTableID = 418;
        /*************************************************************************/

        /*************************************************************************/
        public int WordCloudProjectQuestionID = 0;
        public int WordCloudProjectID = 0;
        public int SurveyQuestionID = 0;
        public string QuestionLabel = "";
        public string LastProcessedDate = "";
        public string LastProcessedBy = "";
       //dion_delete public int DayPart = 0;

        //image view settings
        public int FontSizeMin = 0;
        public int FontSizeMax = 0;
        public string FontFamily = "";
      //dion_delete  public string FontColor = "";
        public int NumRows = 0;
        //dion_delete  public string PositiveFontColor = "";
        //dion_delete  public string NeutralFontColor = "";
        //dion_delete public string NegativeFontColor = "";

       //dion_delete public int GridSize = 0;
        public string BackgroundColor = "";
        public int BorderRadius = 0;
        public string BorderColor = "";
        public int BorderStyle = 0;
        public bool ProjectConverted = false;


        public bool UseTopicColor1 = false;
         public string TopicColor1 = "";
        public bool UseTopicColor2 = false;
         public string TopicColor2 = "";
        public bool UseTopicColor3 = false;
         public string TopicColor3 = "";
        public bool UseTopicColor4 = false;
         public string TopicColor4 = "";
        public bool UseTopicColor5 = false;
         public string TopicColor5 = "";

      //dion_Delete  public bool HasDayParts = false;

         public string DateAdded = "";
        public string AddedBy = "";
         public string DateRemoved = "";
         public string RemovedBy = "";

        //non-db - for adding from the form
        public int AddQuestionType = 0;
         public string SurveyQuestionList = "";
        /*************************************************************************/

        /*************************************************************************/
        public WordCloudProjectQuestion() { }
        public WordCloudProjectQuestion(int wordCloudProjectQuestionID)
        {
            string localFunction = "WordCloudProjectQuestion()";
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;

            try
            {

                data.StoredProcedure = "WorldCloud_Process";
                data.AddParam("@Type", "word-cloud-project-question-information");
                data.AddParam("@WordCloudProjectQuestionID", wordCloudProjectQuestionID);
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
            string localFunction = "WordCloudProjectQuestion.LoadRecord(" + function + ")";

            try
            {
                this.WordCloudProjectQuestionID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "WordCloudProjectQuestionID", localFunction));
                this.WordCloudProjectID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "WordCloudProjectID", localFunction));
                this.SurveyQuestionID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "SurveyQuestionID", localFunction));
                this.QuestionLabel = DatabaseConnect.DataRowField(row, "QuestionLabel", localFunction);
                this.LastProcessedBy = DatabaseConnect.DataRowField(row, "LastProcessedBy", localFunction);
                this.LastProcessedDate = DatabaseConnect.DataRowField(row, "LastProcessedDate", localFunction);

                this.FontSizeMin = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "FontSizeMin", localFunction));
                this.FontSizeMax = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "FontSizeMax", localFunction));
                this.NumRows = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "NumRows", localFunction));

                this.FontFamily = DatabaseConnect.DataRowField(row, "FontFamily", localFunction);
                this.BackgroundColor = DatabaseConnect.DataRowField(row, "BackgroundColor", localFunction);
                this.BorderColor = DatabaseConnect.DataRowField(row, "BorderColor", localFunction);
                this.BorderRadius = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "BorderRadius", localFunction));
                this.BorderStyle = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "BorderStyle", localFunction));

                this.TopicColor1 = DatabaseConnect.DataRowField(row, "TopicColor1", localFunction);
                this.UseTopicColor1 = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "UseTopicColor1", localFunction));
                this.TopicColor2 = DatabaseConnect.DataRowField(row, "TopicColor2", localFunction);
                this.UseTopicColor2 = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "UseTopicColor2", localFunction));
                this.TopicColor3 = DatabaseConnect.DataRowField(row, "TopicColor3", localFunction);
                this.UseTopicColor3 = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "UseTopicColor3", localFunction));
                this.TopicColor4 = DatabaseConnect.DataRowField(row, "TopicColor4", localFunction);
                this.UseTopicColor4 = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "UseTopicColor4", localFunction));
                this.TopicColor5 = DatabaseConnect.DataRowField(row, "TopicColor5", localFunction);
                this.UseTopicColor5 = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "UseTopicColor5", localFunction));

                this.ProjectConverted = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "ProjectConverted", localFunction));

                this.DateAdded = DatabaseConnect.DataRowField(row, "DateAdded", localFunction);
                this.AddedBy = DatabaseConnect.DataRowField(row, "AddedBy", localFunction);
                this.DateRemoved = DatabaseConnect.DataRowField(row, "DateRemoved", localFunction);
                this.RemovedBy = DatabaseConnect.DataRowField(row, "RemovedBy", localFunction);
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
            CMM.Data.UpdateField(WordCloudProjectQuestion.MasterTableID, fieldName, this.WordCloudProjectQuestionID, fieldValue, trackChanges);
        }
        public static string Update(int wordCloudProjectQuestionID, string fieldName, object fieldValue, bool trackChanges = false)
        {
            WordCloudProjectQuestion wordCloudProjectQuestion = new WordCloudProjectQuestion(wordCloudProjectQuestionID);
            wordCloudProjectQuestion.Update(fieldName, fieldValue, trackChanges);
            return CMM.JSON.jsonWrite(true, "success");
        }
        public string Add()
        {
            string localFunction = "WordCloudProjectQuestion.Add()";

            DatabaseConnect data = new DatabaseConnect();

            try
            {

                data.StoredProcedure = "WorldCloud_Process";
                data.AddParam("@Type", "word-cloud-project-question-add");
                data.AddParam("@WordCloudProjectID", this.WordCloudProjectID);
                data.AddParam("@UserName", Functions.CurrentUser());
                this.WordCloudProjectQuestionID = data.NewID(true);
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
                data.Dispose();
            }

            if (this.WordCloudProjectQuestionID > 0)
            {
                if (this.SurveyQuestionID > 0)
                {
                    this.Update("SurveyQuestionID", this.SurveyQuestionID);
                }

                this.Update("QuestionLabel", this.QuestionLabel);

                return CMM.JSON.jsonWrite(true, this.WordCloudProjectQuestionID.ToString());

            }
            else
            {
                return CMM.JSON.jsonWrite(false, "Couldn't add the question");

            }



        }
        public string AddFromForm()
        {
            switch (this.AddQuestionType)
            {
                case 1: //SurveyQuestion
                    string[] surveyQuestionArray = Functions.Split(this.SurveyQuestionList);
                    string finalResult = "";

                    for (int surveyQuestionCounter = 0; surveyQuestionCounter < surveyQuestionArray.Length; surveyQuestionCounter++)
                    {
                        int surveyQuestionID = CMM.Functions.cmm_cint(surveyQuestionArray[surveyQuestionCounter]);
                        if (surveyQuestionID > 0)
                        {
                            CMM.SurveyQuestion surveyQuestion = new SurveyQuestion(surveyQuestionID);
                            WordCloudProjectQuestion addWordCloudProjectQuestion = new WordCloudProjectQuestion();
                            addWordCloudProjectQuestion.WordCloudProjectID = this.WordCloudProjectID;
                            addWordCloudProjectQuestion.SurveyQuestionID = surveyQuestion.SurveyQuestionID;
                            addWordCloudProjectQuestion.QuestionLabel = surveyQuestion.StoreQuestion;
                            finalResult = addWordCloudProjectQuestion.Add();
                        }
                    }
                    return finalResult;
                default:
                    return this.Add();
            }


        }
         public string Remove()
        {
            if (string.IsNullOrEmpty(this.DateRemoved))
            {
                this.Update("DateRemoved", "getdate()");
                this.Update("RemovedBy", Functions.CurrentUser());
            }

            //and remove all the data
            ResetQuestionData(this.WordCloudProjectQuestionID);

            return CMM.JSON.jsonWrite(true, "success");
        }
        /*************************************************************************/

        /*************************************************************************/
        public static WordCloudProjectQuestion[] List(int wordCloudProjectID)
        {
            string localFunction = "WordCloudProjectQuestion.List()";
            int numRows = 0;
            int counter = 0;
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            WordCloudProjectQuestion[] theList = new WordCloudProjectQuestion[0];

            try
            {

                data.StoredProcedure = "WorldCloud_Process";
                data.AddParam("@Type", "word-cloud-project-question-list");
                data.AddParam("@WordCloudProjectID", wordCloudProjectID);
                dt = data.GetData(true, localFunction);
                numRows = dt.Rows.Count;
                theList = new WordCloudProjectQuestion[numRows];
                foreach (DataRow row in dt.Rows)
                {
                    theList[counter] = new WordCloudProjectQuestion();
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
        public static SurveyQuestion[] FilterOutSurveyQuestionList(int wordCloudProjectID, int projectID)
        {
            //get the word cloud projet list
            WordCloudProjectQuestion[] wordCloudProjectQuestionList = WordCloudProjectQuestion.List(wordCloudProjectID);

            SurveyQuestion[] surveyQuestionList = Project.LoadQuestions(projectID);

            for (int surveyQuestionCounter = 0; surveyQuestionCounter < surveyQuestionList.Length; surveyQuestionCounter++)
            {
                CMM.SurveyQuestion surveyQuestion = surveyQuestionList[surveyQuestionCounter];
                CMM.SurveyQuestionType surveyQuestionType = new SurveyQuestionType(surveyQuestion.SurveyQuestionTypeID);
                surveyQuestion.ValidRecord = false;

                if (surveyQuestionType.ShowVerbatimOptions)
                {
                    surveyQuestion.ValidRecord = true;
                }

                if ((surveyQuestion.ResponseListSearchType == CMM.ResponseListSearchType.RESPONSE_LIST_SEARCH_TYPE_SEARCH_PARTIAL_WORD) || (surveyQuestion.ResponseListSearchType == CMM.ResponseListSearchType.RESPONSE_LIST_SEARCH_TYPE_SEARCH_WHOLE_WORD))
                {
                    surveyQuestion.ValidRecord = true;
                }

                for (int wordCloudCounter = 0; wordCloudCounter < wordCloudProjectQuestionList.Length; wordCloudCounter++)
                {
                    WordCloudProjectQuestion wordCloudProjectQuestion = wordCloudProjectQuestionList[wordCloudCounter];
                    if (surveyQuestion.SurveyQuestionID == wordCloudProjectQuestion.SurveyQuestionID)
                    {
                        surveyQuestion.ValidRecord = false;
                        break;
                    }
                }
            }

            surveyQuestionList = Array.FindAll(surveyQuestionList, x => x.ValidRecord == true);

            return surveyQuestionList;
        }
        /*************************************************************************/

        public static DropDownData[] GetTopicDropDownLlist(WordCloudProjectQuestion projectQuestion)
        {
            int numOptions = 0;

            if (projectQuestion.UseTopicColor1)
            {
                numOptions++;
            }
            if (projectQuestion.UseTopicColor2)
            {
                numOptions++;
            }
            if (projectQuestion.UseTopicColor3)
            {
                numOptions++;
            }
            if (projectQuestion.UseTopicColor4)
            {
                numOptions++;
            }
            if (projectQuestion.UseTopicColor5)
            {
                numOptions++;
            }

            DropDownData[] topicList = new DropDownData[numOptions];
            int counter = -1;

            if (projectQuestion.UseTopicColor1)
            {
                counter++;
                topicList[counter] = new DropDownData();
                topicList[counter].DropDownValue = projectQuestion.TopicColor1;
                topicList[counter].DropDownDescription = "Color 1";

            }
            if (projectQuestion.UseTopicColor2)
            {
                counter++;
                topicList[counter] = new DropDownData();
                topicList[counter].DropDownValue = projectQuestion.TopicColor2;
                topicList[counter].DropDownDescription = "Color 2";

            }
            if (projectQuestion.UseTopicColor3)
            {
                counter++;
                topicList[counter] = new DropDownData();
                topicList[counter].DropDownValue = projectQuestion.TopicColor3;
                topicList[counter].DropDownDescription = "Color 3";

            }
            if (projectQuestion.UseTopicColor4)
            {
                counter++;
                topicList[counter] = new DropDownData();
                topicList[counter].DropDownValue = projectQuestion.TopicColor4;
                topicList[counter].DropDownDescription = "Color 4";

            }
            if (projectQuestion.UseTopicColor5)
            {
                counter++;
                topicList[counter] = new DropDownData();
                topicList[counter].DropDownValue = projectQuestion.TopicColor5;
                topicList[counter].DropDownDescription = "Color 5";
            }

            return topicList;
        }
        /*************************************************************************/
        public void ConvertOldProject()
        {
            if (this.ProjectConverted)
            {
                return;
            }

            string localFunction = "ConvertOldProject()";
            DatabaseConnect data = new DatabaseConnect();

            try
            {

                data.StoredProcedure = "WorldCloud_Process";
                data.AddParam("@Type", "word-cloud-option-convert-old-project");
                data.AddParam("@WordCloudProjectQuestionID", this.WordCloudProjectQuestionID);
                data.Execute();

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
                data.Dispose();
            }

        }
        
        public static void ResetQuestionData(int wordCloudProjectQuestionID)
        {
            string localFunction = "ResetQuestionData.List()";
            DatabaseConnect data = new DatabaseConnect();

            try
            {

                data.StoredProcedure = "WorldCloud_Process";
                data.AddParam("@Type", "word-cloud-project-question-reset-data");
                data.AddParam("@WordCloudProjectQuestionID", wordCloudProjectQuestionID);
                data.Execute();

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
                data.Dispose();
            }

        }
        public static void TagFinalProcess(int wordCloudProjectQuestionID)
        {
            string localFunction = "TagFinalProcess.List()";
            DatabaseConnect data = new DatabaseConnect();

            try
            {

                data.StoredProcedure = "WorldCloud_Process";
                data.AddParam("@Type", "word-cloud-option-add-final-process");
                data.AddParam("@WordCloudProjectQuestionID", wordCloudProjectQuestionID);
                data.Execute();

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
                data.Dispose();
            }

        }
        /*************************************************************************/
        public static string ProcessQuestion(int wordCloudProjectQuestionID, int processType, bool sendEmail, bool ignoreNumbers, bool processUseSurveyPosts, string wordCloudSurveyRoomIDList)
        {

            CMM.SurveyQuestion surveyQuestion = new SurveyQuestion();
            bool isSearchVervbatim = false;
            CMM.Project project = new Project();


            //depending on the process we want to run
            #region
            switch (processType)
            {
                case 0: //new posts
                    break;
                case 1: //Start Over
                    ResetQuestionData(wordCloudProjectQuestionID);
                    break;
                case 2: //clean up
                    ResetQuestionData(wordCloudProjectQuestionID);
                    return JSON.jsonWrite(true, "process done");

            }
            #endregion

            //get all the survey data
            CMM.WordCloudProjectQuestion wordCloudProjectQuestion = new WordCloudProjectQuestion(wordCloudProjectQuestionID);
            CMM.WordCloudProject wordCloudProject = new WordCloudProject(wordCloudProjectQuestion.WordCloudProjectID);
            CMM.WordCloudClean[] wordCloudCleanList = WordCloudClean.List();

            //get a list of all the current words for this for this question
            CMM.WordCloud[] wordCloudList = CMM.WordCloud.List(wordCloudProjectQuestionID);

            if (wordCloudProjectQuestion.SurveyQuestionID > 0)
            {
                surveyQuestion = new SurveyQuestion(wordCloudProjectQuestion.SurveyQuestionID);

                if ((surveyQuestion.ResponseListSearchType == CMM.ResponseListSearchType.RESPONSE_LIST_SEARCH_TYPE_SEARCH_PARTIAL_WORD) || (surveyQuestion.ResponseListSearchType == CMM.ResponseListSearchType.RESPONSE_LIST_SEARCH_TYPE_SEARCH_WHOLE_WORD))
                {
                    isSearchVervbatim = true;
                }
            }

            //if we have a project load all the data
            if (wordCloudProject.ProjectID > 0)
            {
                project = new Project(wordCloudProject.ProjectID);

                #region
                //only get completed data
                project.LoadSurveyData("survey-all-data-data-analysis-completes");

                //filter out data that is only for that question
                project.UserData = Array.FindAll(project.UserData, x => x.SurveyQuestionID == wordCloudProjectQuestion.SurveyQuestionID);

                //loop through all the records
                for (int userDataCounter = 0; userDataCounter < project.UserData.Length; userDataCounter++)
                {
                    //get the record
                    UserSurveyData userSurveyData = project.UserData[userDataCounter];
                    bool addRecord = true;

                    //let's see if it already exists in the data by checkign the users DataID
                    #region
                    for (int wordCloudCounter = 0; wordCloudCounter < wordCloudList.Length; wordCloudCounter++)
                    {
                        //if we have found it, then move on
                        CMM.WordCloud wordCloud = wordCloudList[wordCloudCounter];
                        if (wordCloud.DataID == userSurveyData.DataID)
                        {
                            addRecord = false;
                            break;
                        }
                    }
                    #endregion

                    //if we want to go ahead and add the record
                    #region
                    if (addRecord)
                    {
                        //lowercase the user anser
                        string userAnswer = Functions.LowerCase(userSurveyData.Answer);

                        //if it's a search box
                        if (isSearchVervbatim)
                        {
                        //    userAnswer = Functions.LowerCase(userSurveyData.Answer2);
                        }


                        //create a LIST to store
                        List<string> uniqueWordList = new List<string>();


                        string[] listOfWords = null;

                        if (isSearchVervbatim)
                        {
                            listOfWords = Functions.Split(userAnswer, ";");
                        }
                        else
                        {
                            listOfWords = Functions.Split(userAnswer, " ");
                        }


                        //loop through all the words and add to teh list
                        for (int listWordCounter = 0; listWordCounter < listOfWords.Length; listWordCounter++)
                        {
                            string currentWord = Functions.cmm_cstr(listOfWords[listWordCounter]);
                            currentWord = WordCloudClean.CleanWordProcess(wordCloudCleanList, currentWord);
                            currentWord = Functions.LowerCase(currentWord);

                            if (!string.IsNullOrEmpty(currentWord))
                            {
                                uniqueWordList.Add(currentWord);
                            }
                        }

                        //get a list of unique words and then convert to an array
                        uniqueWordList = uniqueWordList.Distinct().ToList();
                       string[] finalUniqueWordList = uniqueWordList.ToArray();

                        //loop through all the words in the array and add to Project Word List
                        if (1 == 2)
                        {

                            for (int uniqueWordListCounter = 0; uniqueWordListCounter < finalUniqueWordList.Length; uniqueWordListCounter++)
                            {
                                string finalWord = finalUniqueWordList[uniqueWordListCounter];
                                bool addFinalWord = true;


                                //
                                if (ignoreNumbers)
                                {
                                    bool isNumeric = Functions.cmm_isNumeric(finalWord);
                                    if (isNumeric)
                                    {
                                        addFinalWord = false;
                                    }
                                }

                                //if we want to officially add it
                                if (addFinalWord)
                                {
                                    WordCloud addWordCloud = new WordCloud();
                                    addWordCloud.Word = finalWord;
                                    addWordCloud.WordCloudProjectQuestionID = wordCloudProjectQuestionID;
                                    addWordCloud.DataID = userSurveyData.DataID;
                                    addWordCloud.UserSurveyID = userSurveyData.UserSurveyID;
                                    addWordCloud.Add();


                                }
                            }
                        }

                        for (int wordCounter = 0; wordCounter < listOfWords.Length; wordCounter++)
                        {
                            string finalWord = listOfWords[wordCounter];
                            bool addFinalWord = true;


                            //
                            if (ignoreNumbers)
                            {
                                bool isNumeric = Functions.cmm_isNumeric(finalWord);
                                if (isNumeric)
                                {
                                    addFinalWord = false;
                                }
                            }

                            //if we want to officially add it
                            if (addFinalWord)
                            {
                                WordCloud addWordCloud = new WordCloud();
                                addWordCloud.Word = finalWord;
                                addWordCloud.WordCloudProjectQuestionID = wordCloudProjectQuestionID;
                                addWordCloud.DataID = userSurveyData.DataID;
                                addWordCloud.UserSurveyID = userSurveyData.UserSurveyID;
                                addWordCloud.Add();


                            }
                        }

                    }
                    #endregion
                }
                #endregion

            }


            //do the final process
            ProcessQuestionFinalProcess(wordCloudProjectQuestionID);


            //update the stats that is is completed
            wordCloudProjectQuestion.Update("LastProcessedDate", "getdate()");
            wordCloudProjectQuestion.Update("LastProcessedBy", Functions.CurrentUser());


            //send email when process is done (if requested)
            #region
            if (sendEmail)
            {
                int personnelID = Functions.IntranetUserID();
                CMM.Personnel personnel = new Personnel(personnelID);
                CMM.Email email = new Email(CMM.Email.INTRANET, 173);
                email.Subject = CMM.Functions.cmm_replace(email.Subject, "[QUESTION]", wordCloudProjectQuestion.QuestionLabel);
                email.Message = CMM.Functions.cmm_replace(email.Message, "[QUESTION]", wordCloudProjectQuestion.QuestionLabel);
                email.To = personnel.Email;
                email.Send();
            }

            #endregion

            return JSON.jsonWrite(true, "process done");

        }
        public static void ProcessQuestionFinalProcess(int wordCloudProjectQuestionID)
        {
            //now that we have loaded all the records, let's reload them
            CMM.WordCloud[] wordCloudList = WordCloud.List(wordCloudProjectQuestionID);
            CMM.WordCloudOption[] wordCloudOptionProjectList = WordCloudOption.List(wordCloudProjectQuestionID);


            TagFinalProcess(wordCloudProjectQuestionID);
            
        }
        

        /*************************************************************************/

    }

    /*************************************************************************/
    /*************************************************************************/
    public class WordCloudProjectQuestionData
    {
        /*************************************************************************/
        private int MasterTableID = 423;
        /*************************************************************************/

        /*************************************************************************/
        public int WordCloudProjectQuestionDataID = 0;
        public int WordCloudProjectQuestionID = 0;
         public string TranscriptDateTime = "";
         public string TranscriptText = "";
        //dion_delete public int DayPart = 0;
        /*************************************************************************/

        /*************************************************************************/
        public WordCloudProjectQuestionData() { }
        public WordCloudProjectQuestionData(int WordCloudProjectQuestionDataID)
        {
            string localFunction = "WordCloudProjectQuestionData()";
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;

            try
            {

                data.StoredProcedure = "WorldCloud_Process";
                data.AddParam("@Type", "word-cloud-project-question-data-information");
                data.AddParam("@WordCloudProjectQuestionDataID", WordCloudProjectQuestionDataID);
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
            string localFunction = "WordCloudTags.LoadRecord(" + function + ")";
            try
            {
                this.WordCloudProjectQuestionDataID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "WordCloudProjectQuestionDataID", localFunction));
                this.WordCloudProjectQuestionID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "WordCloudProjectQuestionID", localFunction));
                this.TranscriptDateTime = DatabaseConnect.DataRowField(row, "TranscriptDateTime", localFunction);
                this.TranscriptText = DatabaseConnect.DataRowField(row, "TranscriptText", localFunction);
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
            CMM.Data.UpdateField(this.MasterTableID, fieldName, this.WordCloudProjectQuestionDataID, fieldValue, trackChanges);
        }
        public static string Update(int wordCloudProjectQuestionDataID, string fieldName, object fieldValue, bool trackChanges = false)
        {
            WordCloudProjectQuestionData wordCloudProjectQuestionData = new WordCloudProjectQuestionData(wordCloudProjectQuestionDataID);
            wordCloudProjectQuestionData.Update(fieldName, fieldValue, trackChanges);
            return CMM.JSON.jsonWrite(true, "success");
        }
        public string Add()
        {
            string localFunction = "WordCloudProjectQuestionData.Add()";
            DatabaseConnect data = new DatabaseConnect();

            try
            {

                data.StoredProcedure = "WorldCloud_Process";
                data.AddParam("@Type", "word-cloud-project-question-data-add");
                data.AddParam("@WordCloudProjectQuestionID", this.WordCloudProjectQuestionID);
                data.AddParam("@TranscriptText", this.TranscriptText);
                this.WordCloudProjectQuestionDataID = data.NewID(true);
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
                data.Dispose();
            }

            if (this.WordCloudProjectQuestionDataID > 0)
            {
                return CMM.JSON.jsonWrite(true, this.WordCloudProjectQuestionDataID.ToString());
            }
            else
            {
                return CMM.JSON.jsonWrite(false, "Couldn't add the word");

            }


        }
        /*************************************************************************/

        /*************************************************************************/
        public static WordCloudProjectQuestionData[] List()
        {
            string localFunction = "WordCloudProjectQuestionData.List()";
            int numRows = 0;
            int counter = 0;
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            WordCloudProjectQuestionData[] theList = new WordCloudProjectQuestionData[0];

            try
            {

                data.StoredProcedure = "WorldCloud_Process";
                data.AddParam("@Type", "word-cloud-project-question-data-list");
                dt = data.GetData(true, localFunction);
                numRows = dt.Rows.Count;
                theList = new WordCloudProjectQuestionData[numRows];
                foreach (DataRow row in dt.Rows)
                {
                    theList[counter] = new WordCloudProjectQuestionData();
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
        /*************************************************************************/

        /*************************************************************************/
        public static string UploadPath()
        {

            string path = Globals.TemporaryProcessingPath();

            path += "WordCloud\\";
            Functions.DirectoryCreate(path);

            return path;

        }
        public static string UploadFile()
        {
            int iUploadedCnt = 0;
            int wordCloudProjectQuestionID = CMM.Functions.cmm_cint(CMM.Functions.FormData("WordCloudProjectQuestionID"));
            bool sendEmail = CMM.Functions.FormDataBool("SendEmail");

            string folderName = "";
            folderName = wordCloudProjectQuestionID + "_" + Functions.DateTimeStamp(true);

            // DEFINE THE PATH WHERE WE WANT TO SAVE THE FILES.
            string filePath = UploadPath();

            filePath += folderName;
            Functions.RemoveDirectory(filePath, true);
            Functions.DirectoryCreate(filePath);

            string fullFilePath = "";

            System.Web.HttpFileCollection hfc = System.Web.HttpContext.Current.Request.Files;

            // CHECK THE FILE COUNT.
            for (int iCnt = 0; iCnt <= hfc.Count - 1; iCnt++)
            {
                System.Web.HttpPostedFile hpf = hfc[iCnt];

                if (hpf.ContentLength > 0)
                {
                    string fileName = Path.GetFileName(hpf.FileName);
                    fullFilePath = filePath + "\\" + fileName;

                    // CHECK IF THE SELECTED FILE(S) ALREADY EXISTS IN FOLDER. (AVOID DUPLICATE)
                    if (!File.Exists(fullFilePath))
                    {
                        // SAVE THE FILES IN THE FOLDER.
                        hpf.SaveAs(fullFilePath);
                        iUploadedCnt = iUploadedCnt + 1;
                        break;
                    }
                }
            }

            // RETURN A MESSAGE.
            if (iUploadedCnt > 0)
            {
                UploadFileProcess(wordCloudProjectQuestionID, fullFilePath, sendEmail);
                return CMM.JSON.jsonWrite(true, "");
            }
            else
            {
                return CMM.JSON.jsonWrite(false, "Upload Failed");
            }
        }

        public static string UploadFileProcess(int wordCloudProjectQuestionID, string fullFilePath, bool sendEmail)
        {
            System.IO.FileInfo fileInfo = new System.IO.FileInfo(fullFilePath);

            return UploadFileProcessExcel(wordCloudProjectQuestionID, fullFilePath, sendEmail);         
        }
      
        public static string UploadFileProcessExcel(int wordCloudProjectQuestionID, string fullFilePath, bool sendEmail)
        {
            //We need to clear out eveyrthing
            CMM.WordCloudProjectQuestion.ResetQuestionData(wordCloudProjectQuestionID);

            CMM.WordCloudClean[] wordCloudCleanList = WordCloudClean.List();
            CMM.WordCloudOption[] wordCloudOptionGlobalList = WordCloudOption.List(0);
            CMM.WordCloudProjectQuestion wordCloudProjectQuestion = new WordCloudProjectQuestion(wordCloudProjectQuestionID);
            //open up reference to GrapeCity WorkBook and get the worksheet we want to work
            //and some other information
            CMMExcel cmmExcel = new CMM.CMMExcel();
            cmmExcel.CMMWorkbook.Open(fileName: fullFilePath);
            cmmExcel.SetCurrentWorksheet(0);
            
            //let's get a list of all the columns, so we can see ho0w many columns there are
            CMM.CMMExcel.Columns[] columnList = CMM.CMMExcel.Columns.GetColumnList(fullFilePath, 0);

            //let's find the max column
            int verbatimTextColumn = 0;
            for (int columnCounter = 0; columnCounter < columnList.Length; columnCounter++)
            {
                CMM.CMMExcel.Columns excelColumn = columnList[columnCounter];
                switch (Functions.LowerCase(excelColumn.ColumnHeader))
                {
                    case "verbatim":
                        verbatimTextColumn = excelColumn.ColumnIndex;
                        break;
                }
            }

            //loop through each row (missing the header column
            int consecutiveRowsWithoutData = 0;
            for (int rowIndex = 1; rowIndex < cmmExcel.CMMCurrentWorksheet.Rows.Count; rowIndex++)
            {
                string rowData = cmmExcel.GetCellData(rowIndex, verbatimTextColumn);
                CMM.WordCloudProjectQuestionData wordCloudProjectQuestionData = new WordCloudProjectQuestionData();

                if (!string.IsNullOrEmpty(rowData))
                {
                    consecutiveRowsWithoutData = 0;
                    //split out the line using ","
                    string[] currentLineArray = CMM.Functions.Split(rowData, " ");

                    if (currentLineArray.Length > 0)
                    {
                        wordCloudProjectQuestionData.WordCloudProjectQuestionID = wordCloudProjectQuestionID;
                        wordCloudProjectQuestionData.TranscriptText = rowData;
                        wordCloudProjectQuestionData.Add();
                    }

                    for (int counter = 0; counter < currentLineArray.Length; counter++)
                    {
                        string currentField = Functions.cmm_cstr(currentLineArray[counter]);

                        string[] currentFieldArray = Functions.Split(currentField, " ");

                        //create a LIST to store
                        List<string> uniqueWordList = new List<string>();

                        for (int wordCounter = 0; wordCounter < currentFieldArray.Length; wordCounter++)
                        {
                            string currentWord = Functions.cmm_cstr(currentFieldArray[wordCounter]);
                            currentWord = WordCloudClean.CleanWordProcess(wordCloudCleanList, currentWord);
                            currentWord = Functions.LowerCase(currentWord);

                            if (!string.IsNullOrEmpty(currentWord))
                            {
                                uniqueWordList.Add(currentWord);
                            }
                        }

                        //get a list of unique words and then convert to an array
                        uniqueWordList = uniqueWordList.Distinct().ToList();
                        string[] finalUniqueWordList = uniqueWordList.ToArray();

                        //loop through all the words in the array and add to Project Word List
                        for (int uniqueWordListCounter = 0; uniqueWordListCounter < finalUniqueWordList.Length; uniqueWordListCounter++)
                        {
                            string finalWord = finalUniqueWordList[uniqueWordListCounter];
                            bool addFinalWord = true;


                            


                            //if we want to officially add it
                            if (addFinalWord)
                            {
                                WordCloud addWordCloud = new WordCloud();
                                addWordCloud.Word = finalWord;
                                addWordCloud.WordCloudProjectQuestionID = wordCloudProjectQuestionID;
                                addWordCloud.WordCloudProjectQuestionDataID = wordCloudProjectQuestionData.WordCloudProjectQuestionDataID;
                                addWordCloud.Add();
                            }
                        }
                    }
                }
                else
                {
                    consecutiveRowsWithoutData++;
                }



                if (consecutiveRowsWithoutData > 100)
                {
                    break;
                }
            }

            CMM.WordCloudProjectQuestion.ProcessQuestionFinalProcess(wordCloudProjectQuestionID);


            //update 
            wordCloudProjectQuestion.Update("LastProcessedBy", Functions.CurrentUser());
            wordCloudProjectQuestion.Update("LastProcessedDate", "getdate()");


            //send email when process is done (if requested)
            #region
            if (sendEmail)
            {
                int personnelID = Functions.IntranetUserID();
                CMM.Personnel personnel = new Personnel(personnelID);
                CMM.Email email = new Email(CMM.Email.INTRANET, 173);
                email.Subject = CMM.Functions.cmm_replace(email.Subject, "[QUESTION]", wordCloudProjectQuestion.QuestionLabel);
                email.Message = CMM.Functions.cmm_replace(email.Message, "[QUESTION]", wordCloudProjectQuestion.QuestionLabel);
                email.To = personnel.Email;
                email.Send();
            }

            #endregion
            return "";
        }
        /*************************************************************************/

    }

    /*************************************************************************/
    /*************************************************************************/
    public class WordCloudThirdParty
    {

        
        public static string BuildImage(int wordCloudProjectQuestionID)
        {
            CMM.WordCloudProjectQuestion wordCloudProjectQuestion = new WordCloudProjectQuestion(wordCloudProjectQuestionID);
            //get a group list of all words (each word only once)
            WordCloudOption[] wordCloudOptionList = wordCloudOptionList = CMM.WordCloud.GenerateImageResults(wordCloudProjectQuestion);

            wordCloudOptionList = CMM.WordCloud.SortByCount(wordCloudOptionList);
            WordCloudSharp.WordCloud wc = new WordCloudSharp.WordCloud(1024, 768, true, null, -1, 1, null, false, "Century Gothic");

            System.Drawing.Color color = System.Drawing.Color.Red;
            //color = null;
            bool useRank = true;
            int maxFontSize = -1;// 25; //-1
            int fontStep = 3;
            bool allowVertical = false;

            wc = new WordCloudSharp.WordCloud(900, 675, useRank, null, maxFontSize, fontStep, null, allowVertical, "Times New Roman");


            List<String> words = new List<string>();
            List<int> frequencies = new List<int>();

            for (int counter = 0; counter < wordCloudOptionList.Length; counter++)
            {
                WordCloudOption wordOption = wordCloudOptionList[counter];
                words.Add(wordOption.DisplayWord);
                frequencies.Add(wordOption.NumDisplayWordHits);
            }

            string fileLocation = Globals.ClientSaveAsPath();

            int userID = Functions.IntranetUserID();
            fileLocation += userID + "\\";
            Functions.DirectoryCreate(fileLocation);

            fileLocation += "word-cloud\\";
            Functions.DirectoryCreate(fileLocation);

            string fileName = "WordCloud_" + Functions.DateTimeStamp() + ".jpg";

            string saveAsFile = fileLocation + fileName;
            wc.Draw(words, frequencies).Save(saveAsFile);

            string webLocation = Globals.ClientSideFileDownloads() + userID + "\\word-cloud\\" + fileName;

            return webLocation;
        }

        public static void Build2()
        {
            // Install NuGet WordCloud 1.0.0.3
            // include using for WordCloud and System.Drawing.
            // The output JPG resolution is set here to 1024x768
            WordCloudSharp.WordCloud wc = new WordCloudSharp.WordCloud(1024, 768, true, null, -1, 1, null, false, "Century Gothic");

            System.Drawing.Color color = System.Drawing.Color.Red;
            bool useRank = false;
            int maxFontSize = -1;// 25; //-1
            int fontStep = 1;
            bool allowVertical = true;

            wc = new WordCloudSharp.WordCloud(1024, 768, useRank, color, maxFontSize, fontStep, null, allowVertical, "Times New Roman");

            // TODO: submit text to Azure Cognitive Services (Text Analytics) to exract key phrases and words. Below is a smaple of these words
            List<String> words = new List<string> {
                "Holiday", "Hotel Balfour", "Torrevieja", "disappointment", "letter",
                "compensation", "brochure", "complaints", "representative", "resort",
                "matter", "return home", "response", "problems", "distress", "result"};

            // TODO: write a mehtod to find the occurances/frequency of every key phrase in the text, Below is a sample of these frequencies
            List<int> frequencies = new List<int> { 4, 2, 2, 2, 2, 2, 2, 1, 1, 1, 1, 1, 1, 1, 1, 1 };

            string fileLocation = Globals.TemporaryProcessingPath();
            string saveAsFile = fileLocation + "WordCloud_" + Functions.DateTimeStamp() + ".jpg";
            wc.Draw(words, frequencies).Save(saveAsFile);
        }
    }

    /*************************************************************************/
    /*************************************************************************/
    public class WordCloudExcel
    {

        public static string BuildInputBox(int wordCloudProjectQuestionID)
        {
            //get a group list of all words (each word only once)
            CMM.WordCloudProjectQuestion wordCloudProjectQuestion = new WordCloudProjectQuestion(wordCloudProjectQuestionID);
            WordCloudOption[] wordCloudOptionList = wordCloudOptionList = CMM.WordCloud.GenerateImageResults(wordCloudProjectQuestion);

            wordCloudOptionList = CMM.WordCloud.SortByCount(wordCloudOptionList);

            string finalWordList = "";

            for (int counter = 0; counter < wordCloudOptionList.Length; counter++)
            {
                WordCloudOption wordCloudOption = wordCloudOptionList[counter];

                for (int wordCounter = 1; wordCounter <= wordCloudOption.NumDisplayWordHits; wordCounter++)
                {
                    finalWordList += wordCloudOption.DisplayWord + System.Environment.NewLine;
                }
            }

            

            return finalWordList;
        }

        public static string BuildInputBoxWithCounter(int wordCloudProjectQuestionID)
        {
            //get a group list of all words (each word only once)
            CMM.WordCloudProjectQuestion wordCloudProjectQuestion = new WordCloudProjectQuestion(wordCloudProjectQuestionID);
            WordCloudOption[] wordCloudOptionList = wordCloudOptionList = CMM.WordCloud.GenerateImageResults(wordCloudProjectQuestion);

            wordCloudOptionList = CMM.WordCloud.SortByCount(wordCloudOptionList);

            string finalWordList = "";

            for (int counter = 0; counter < wordCloudOptionList.Length; counter++)
            {
                WordCloudOption wordCloudOption = wordCloudOptionList[counter];

                finalWordList += wordCloudOption.DisplayWord + ";" + wordCloudOption.NumDisplayWordHits + System.Environment.NewLine;
            }



            return finalWordList;

        }


    }
}
