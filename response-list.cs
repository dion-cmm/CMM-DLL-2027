using CMM.TallyService;
using GrapeCity.Documents.DX.Direct3D11;
using System;
using System.Data;
using System.Runtime.Serialization;

namespace CMM
{
    [DataContract]
    public class ResponseList 
    {

        #region
        public const int MasterTableID = 50;
        
        [DataMember]
        public int SurveyQuestionResponseID = 0;
        [DataMember]
        public int SurveyQuestionID = 0;
        [DataMember]
        public int ShowOrder = 0;
        public string OptionValue = "";
         public string EnglishOptionText = "";
         public string SpanishOptionText = "";
        public string ImageFile = "";
        public Boolean NoneOption = false;
        public Boolean DoNotRotate = false;
        public int StationID = 0;
        public int NumParams = 0;
        public int Copy_SurveyQuestionResponseID = 0;
        public Boolean ExcludeIncludeShow = false;
        public Boolean OtherOption = false;
        public int TempShowOrder = 0;
         public string DateAdded = null;
        public string AddedBy = "";
        public Double WeightValue = 0;
        public int ProcessType = 0;
         public string PDFText = "";
        public int MarketID = 0; //this is for Multi Markets
        public int OptionMarketID = 0;
        public int OptionStationID = 0;
        public int OptionCountyID = 0;
        public string Keywords = "";

        //non db fields
        public bool ShowResponse = false;
         public string DELETE_StationKeyWords1 = "";
        public bool Answered = false;
        public bool Param_FilterOption = false;
       
        //for survey display
        public string WriteText = "";
         public string MatrixWriteText = "";
        public int DuplicateCount = 0;
         public string StationCalls = "";    //this is used for the QuarterlyPull

        public int ValidationErrors = 0;
        public string ValidationNotes = "";

        //for copying
        public bool FilterShow = true;

        //for RDG - Database fields
        public bool RDGDontChoose = false;
        public int RDGMaxCompletes = 0;
        public int RDGNumCompletes = 0;
        public int RDGPercentageChoose = 0;
        public int RDGMaxAttempts = 0;
        public int RDGNumAttempts = 0;
        public bool RDG_Picked = false;

        //for dataAnlyzer
        public bool FilterRecord = false;
        public int FilteredRecords = 0;
        public int TotalRecords = 0;
        public int ActualSample = 0;
        public int CombinedSample = 0;

        //for charts
        public bool ChartShowOption = false;
         public string ChartAlternateText = "";
         public string ChartOptionColor = "";
        public int ChartShowOrder = 0;
        public int ChartNumRecords = 0;   //this is not a DB field and is populated when building charts

        public int ChartPercentage = 0;   //this is not a DB field and is populated when building charts
        public int ChartMasterCombineGroup = 0;
        public int ChartChildCombineGroup = 0;
   
        //focus blog
        public string UserTagOption = "";

        /**************************************************************************/
        //for rendering 1.20.26
        /**************************************************************************/
        public CMM.FieldDataRendering FieldDataRendering = null;

        #endregion

        //****************************************************************************************************************
        //                                                    METHODS
        //****************************************************************************************************************
        #region

        public ResponseList() { }
        public ResponseList(int surveyQuestionResponseID)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;

            try
            {
               
                data.StoredProcedure = "SurveyResponseList_Process";
                data.AddParam("@Type", "responselist-information");
                data.AddParam("@SurveyQuestionResponseID", surveyQuestionResponseID);
                dt = data.GetData(true, "Function ResponseList.LoadData");

                foreach (DataRow row in dt.Rows)
                {
                    this.LoadRecord(row);
                    break;
                }
            }
            catch (Exception ex)
            {
                
                Log log = new Log("ResponseList.LoadData", Functions.WebsiteRootLocation());
                log.AddNote("surveyQuestionResponseID", surveyQuestionResponseID);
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
                this.SurveyQuestionResponseID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "SurveyQuestionResponseID"));
                this.SurveyQuestionID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "SurveyQuestionID"));
                this.ShowOrder = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "ShowOrder"));
                this.OptionValue = DatabaseConnect.DataRowField(row, "OptionValue");
                this.EnglishOptionText = DatabaseConnect.DataRowField(row, "EnglishOptionText");
                this.SpanishOptionText = DatabaseConnect.DataRowField(row, "SpanishOptionText");
                this.ImageFile = DatabaseConnect.DataRowField(row, "ImageFile");
                this.NoneOption = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "NoneOption"));
                this.DoNotRotate = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "DoNotRotate"));
                this.StationID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "StationID"));
                this.ExcludeIncludeShow = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "ExcludeIncludeShow"));
                this.OtherOption = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "OtherOption"));
                this.WeightValue = Functions.cmm_csng(DatabaseConnect.DataRowField(row, "WeightValue"));
                this.ProcessType = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "ProcessType"));
                this.Param_FilterOption = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "Param_FilterOption"));
                this.Copy_SurveyQuestionResponseID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "Copy_SurveyQuestionResponseID"));
                this.PDFText = DatabaseConnect.DataRowField(row, "PDFText");
                this.Keywords =DatabaseConnect.DataRowField(row, "Keywords");

                this.RDGMaxCompletes = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "RDGMaxCompletes"));
                this.RDGNumCompletes = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "RDGNumCompletes"));
                this.RDGPercentageChoose = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "RDGPercentageChoose"));
                this.RDGMaxAttempts = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "RDGMaxAttempts"));
                this.RDGNumAttempts = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "RDGNumAttempts"));
                this.RDGDontChoose = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "RDGDontChoose"));
                this.ActualSample =  Functions.cmm_cint(DatabaseConnect.DataRowField(row, "ActualSample"));
                this.MarketID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "MarketID"));
                this.OptionCountyID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "OptionCountyID"));
                this.OptionStationID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "OptionStationID"));
                this.OptionMarketID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "OptionMarketID"));

                this.ShowResponse = true;

                //added 6.5.16
                this.ChartShowOption = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "ChartShowOption"));
                this.ChartAlternateText = DatabaseConnect.DataRowField(row, "ChartAlternateText");
                this.ChartOptionColor = DatabaseConnect.DataRowField(row, "ChartOptionColor");
                this.ChartShowOrder = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "ChartShowOrder"));
                this.ChartMasterCombineGroup = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "ChartMasterCombineGroup"));
                this.ChartChildCombineGroup = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "ChartChildCombineGroup"));
                this.UserTagOption = DatabaseConnect.DataRowField(row, "UserTagOption");


            }
            catch (Exception ex)
            {
                Log log = new Log("ResponseList.LoadRecord", Functions.WebsiteRootLocation());
                log.AddNote("Error", ex.Message);
                log.sendEmail = true;
                log.ErrorLog();
                
            }
        }

        public static void Remove(int surveyQuestionResponseID, int surveyQuestionID)
        {
            DatabaseConnect data = new DatabaseConnect();
            try
            {
               
                data.StoredProcedure = "SurveyResponseList_Process";
                data.AddParam("@Type", "responselist-remove");
                data.AddParam("@SurveyQuestionResponseID", surveyQuestionResponseID);
                data.AddParam("@SurveyQuestionID", surveyQuestionID);
                data.Execute(true);
            }
            catch (Exception ex)
            {
                
                Log log = new Log("ResponseList.Remove", Functions.WebsiteRootLocation());
                log.AddNote("Error", ex.Message);
                log.sendEmail = true;
                log.ErrorLog();
                
            }
            finally
            {
                data.Dispose();
            }
        }



        //***************************************************************
        // Get The Rendered Data
        //***************************************************************
        #region
        public string RenderField(string fieldName)
        {
            //***************************************************************
            // If the FieldDataRendering class isn't loaded then load values
            //***************************************************************
            if (this.FieldDataRendering == null)
            {
                this.FieldDataRendering = new FieldDataRendering();
            }

            //***************************************************************
            // let's get the field name, if it's numeric, then that's the ID
            //***************************************************************
            int fieldID = Functions.cmm_cint(fieldName);
            if (fieldID == 0)
            {
                fieldID = AdminField.GetFieldID(CMM.ResponseList.MasterTableID, fieldName, this.FieldDataRendering.AdminFieldList);
            }

            //***************************************************************
            // Let's render the data
            //***************************************************************
            string renderValue = RenderField(fieldID);

            return renderValue;
        }
        public string RenderField(int fieldID, string fieldName = "")
        {
            //***************************************************************
            // If the FieldDataRendering class isn't loaded then load values
            //***************************************************************
            if (this.FieldDataRendering == null)
            {
                this.FieldDataRendering = new FieldDataRendering();
            }

            //***************************************************************
            // Get the rendered value
            //***************************************************************
            string fieldValue = CMM.AdminField.GetRenderFieldValueDION(this, this.FieldDataRendering, this.SurveyQuestionResponseID, fieldID);

            //***************************************************************
            // Return the value
            //***************************************************************
            return fieldValue;
        }
        #endregion
        //***************************************************************
        //***************************************************************

        /***************************************************************************/
        public static string GetNextOptionValueBySurveyMarket(int surveyQuestionID, ResponseList[] responseList = null, int surveyMarketID = 0)
        {
            SurveyMarket surveyMarket = new SurveyMarket(surveyMarketID);
            return GetNextOptionValue(surveyQuestionID, responseList, surveyMarket.MarketID);
            
        }
        public static string GetNextOptionValue(int surveyQuestionID, ResponseList[] responseList = null, int marketID = 0)
        {
            int maxOptionValue = 0;
            string optionValue = "";
            if (responseList == null)
            {
                SurveyQuestion surveyQuestion = new CMM.SurveyQuestion(surveyQuestionID);
                surveyQuestion.GetResponseList(marketID);
                responseList = surveyQuestion.ResponseList;
            }

            for (int counter = 0; counter < responseList.Length; counter++)
            {
                optionValue = responseList[counter].OptionValue;
                int optionValueNumeric = CMM.Functions.cmm_cint(optionValue);
                if (optionValueNumeric > 0)
                {
                    if (optionValueNumeric > maxOptionValue)
                    {
                        maxOptionValue = optionValueNumeric;
                    }
                }

                if (optionValue == "")
                {
                    optionValue = "1";
                }
                else
                {
                    if (maxOptionValue > 0)
                    {
                        maxOptionValue++;
                        optionValue = CMM.Functions.cmm_leadingZeros(maxOptionValue, optionValue.Length);
                    }
                    else
                    {
                        optionValue = "";
                    }
                }
            }

            return optionValue;

        }
        /***************************************************************************/

        public static void RemoveAll(int surveyQuestionID, int marketID = 0)
        {
            DatabaseConnect data = new DatabaseConnect();
            try
            {
               
                data.StoredProcedure = "SurveyResponseList_Process";
                data.AddParam("@Type", "responselist-removeall");
                data.AddParam("@SurveyQuestionID", surveyQuestionID);
                data.AddParam("@MarketID", marketID);
                data.Execute(true);
            }
            catch (Exception ex)
            {
                
                Log log = new Log("ResponseList.Remove", Functions.WebsiteRootLocation());
                log.AddNote("Error", ex.Message);
                log.sendEmail = true;
                log.ErrorLog();
                
            }
            finally
            {
                data.Dispose();
            }
        }
        public static void UpdateShowOrder(string newOrder)
        {
            //this will bring in a string of IDs and we will split them into 
            //and array and then we will update the ORDER based on the order 
            //they come in
            string[] splitOrder = Functions.Split(newOrder, ",");
            int surveyQuestionReponseID = 0;
            int showOrder = 0;

            for (int counter = 0; counter < splitOrder.Length; counter++)
            {
                surveyQuestionReponseID = Functions.cmm_cint(splitOrder[counter]);
                if (surveyQuestionReponseID > 0)
                {
                    showOrder++;
                    ResponseList.Update(surveyQuestionReponseID, "ShowOrder", showOrder);

                }
            }

        }
        public static void Copy(int toSurveyQuestionID, int fromSurveyQuestionID, int marketID = 0)
        {
            DatabaseConnect data = new DatabaseConnect();
            try
            {
               
                data.StoredProcedure = "SurveyResponseList_Process";
                data.AddParam("@Type", "responselist-copy");
                data.AddParam("@SurveyQuestionID", toSurveyQuestionID);
                data.AddParam("@CopySurveyQuestionID", fromSurveyQuestionID);
                data.AddParam("@MarketID", marketID);
                data.AddParam("@AddedBy", Functions.CurrentUser());
                data.Execute(true);
            }
            catch (Exception ex)
            {
                
                Log log = new Log("ResponseList.Copy", Functions.WebsiteRootLocation());
                log.AddNote("Error", ex.Message);
                log.sendEmail = true;
                log.ErrorLog();
                
            }
            finally
            {
                data.Dispose();
            }
        }

        public static int CopyItem(int surveyQuestionResponseID, int fromSurveyID )
        {
            DatabaseConnect data = new DatabaseConnect();
            int newSurveyQuestionResponseID = 0;

            try
            {
               
                data.StoredProcedure = "SurveyResponseList_Process";
                data.AddParam("@Type", "responselist-copy-item");
                data.AddParam("@CopySurveyQuestionResponseID ", surveyQuestionResponseID);
                data.AddParam("@ProjectID ", fromSurveyID);
                data.AddParam("@AddedBy", Functions.CurrentUser());
                newSurveyQuestionResponseID = Functions.cmm_cint(data.NewID(true));
            }
            catch (Exception ex)
            {
                
                Log log = new Log("ResponseList.CopyItem", Functions.WebsiteRootLocation());
                log.AddNote("Error", ex.Message);
                log.sendEmail = true;
                log.ErrorLog();
                
            }
            finally
            {
                data.Dispose();
            }

            return newSurveyQuestionResponseID;
        }

        //*****************************************************
        //basic update/get/delete/add information
        //*****************************************************
        //++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++             
        public void Update(string fieldName, object fieldValue, bool trackChanges = false)
        {
            CMM.Data.UpdateField(CMM.ResponseList.MasterTableID, fieldName, this.SurveyQuestionResponseID, fieldValue, trackChanges);
        }
        public static void Update(int surveyQuestionResponseID, string fieldName, object fieldValue, bool trackChanges = false)
        {
            ResponseList responseList = new ResponseList(surveyQuestionResponseID);
            responseList.Update(fieldName, fieldValue, trackChanges);
        }
        //++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++             
       

        public static void CopyRoster()
        {

            int surveyQuestionID = Functions.cmm_cint(Functions.FormData("sqid"));
            string[] stationList = Functions.Split(Functions.FormData("StationID"));

            if (surveyQuestionID == 0)
            {
                return;
            }

            //ResponseList.RemoveAll(surveyQuestionID);

            for (int counter = 0; counter < stationList.Length; counter++)
            {
                //get the stationid to work with
                int stationID = Functions.cmm_cint(stationList[counter]);

                CMM.ResponseList newOption = new CMM.ResponseList();

                newOption.SurveyQuestionID = surveyQuestionID;
                newOption.StationID = stationID;
                newOption.EnglishOptionText = Functions.FormData("StationName" + stationID);
                newOption.OptionValue = Functions.FormData("OptionValue" + stationID);
                newOption.SpanishOptionText = "";
                newOption.ImageFile = "";
                newOption.NoneOption = false;
                newOption.DoNotRotate = false;
                newOption.ExcludeIncludeShow = false;
                newOption.WeightValue = 0;               
                newOption.Add();
            }

          
        }

        public static ResponseList[] ResponseListDuplicateCheck(ResponseList[] responseList)
        {
            
            if (responseList == null)
            {

                return responseList;

            }
            //initialize list
            for (int counter1 = 0; counter1 < responseList.Length; counter1++)
            {
                responseList[counter1].DuplicateCount = 0;
            }

            //loop through finding matches
            for (int counter1 = 0; counter1 < responseList.Length; counter1++)
            {
                for (int counter2 = 0; counter2 < responseList.Length; counter2++)
                {
                    if (responseList[counter1].SurveyQuestionResponseID != responseList[counter2].SurveyQuestionResponseID)
                    {
                        if (responseList[counter1].OptionValue == responseList[counter2].OptionValue)
                        {
                            responseList[counter1].DuplicateCount++;
                        }
                    }

                }
            }

            return responseList;


        }
       
        public void UpdateAllFields()
        {
            //this will update all the fields in the record

            //first let's get a copy of the record so we can compare answers and see what we
            //really need to update
            ResponseList copyResponseList = new ResponseList(this.SurveyQuestionResponseID);

            //see if OptionValue is diff
            if (copyResponseList.OptionValue != this.OptionValue)
            {
                ResponseList.Update(this.SurveyQuestionResponseID, "OptionValue", this.OptionValue);
            }

            //see if EnglishOptionText is diff
            if (copyResponseList.EnglishOptionText != this.EnglishOptionText)
            {
                ResponseList.Update(this.SurveyQuestionResponseID, "EnglishOptionText", this.EnglishOptionText);
            }

            //see if SpanishOptionText is diff
            if (copyResponseList.SpanishOptionText != this.SpanishOptionText)
            {
                ResponseList.Update(this.SurveyQuestionResponseID, "SpanishOptionText", this.SpanishOptionText);
            }

            //see if ImageFile is diff
            if (copyResponseList.ImageFile != this.ImageFile)
            {
                ResponseList.Update(this.SurveyQuestionResponseID, "ImageFile", this.ImageFile);
            }
            
            //see if NoneOption is diff
            if (copyResponseList.NoneOption != this.NoneOption)
            {
                ResponseList.Update(this.SurveyQuestionResponseID, "NoneOption", this.NoneOption);
            }

            //see if DoNotRotate is diff
            if (copyResponseList.DoNotRotate != this.DoNotRotate)
            {
                ResponseList.Update(this.SurveyQuestionResponseID, "DoNotRotate", this.DoNotRotate);
            }

            //see if StationID is diff
            if (copyResponseList.StationID != this.StationID)
            {
                ResponseList.Update(this.SurveyQuestionResponseID, "StationID", this.StationID);
            }
            

            //see if ExcludeIncludeShow is diff
            if (copyResponseList.ExcludeIncludeShow != this.ExcludeIncludeShow)
            {
                ResponseList.Update(this.SurveyQuestionResponseID, "ExcludeIncludeShow", this.ExcludeIncludeShow);
            }

            //see if OtherOption is diff
            if (copyResponseList.OtherOption != this.OtherOption)
            {
                ResponseList.Update(this.SurveyQuestionResponseID, "OtherOption", this.OtherOption);
            }
            

            //see if WeightValue is diff
            if (copyResponseList.WeightValue != this.WeightValue)
            {
                ResponseList.Update(this.SurveyQuestionResponseID, "WeightValue", this.WeightValue);
            }

            //see if Param_FilterOption is diff
            if (copyResponseList.Param_FilterOption != this.Param_FilterOption)
            {
                ResponseList.Update(this.SurveyQuestionResponseID, "Param_FilterOption", this.Param_FilterOption);
            }
            
           

            //see if  is diff
            if (copyResponseList.PDFText != this.PDFText)
            {
                ResponseList.Update(this.SurveyQuestionResponseID, "PDFText", this.PDFText);
            }

            //see if  is diff
            if (copyResponseList.Keywords != this.Keywords)
            {
                ResponseList.Update(this.SurveyQuestionResponseID, "Keywords", this.Keywords);
            }

            //see if  is diff
            if (copyResponseList.MarketID != this.MarketID)
            {
                ResponseList.Update(this.SurveyQuestionResponseID, "MarketID", this.MarketID);
            }

            //see if  is diff
            if (copyResponseList.OptionCountyID != this.OptionCountyID)
            {
                ResponseList.Update(this.SurveyQuestionResponseID, "OptionCountyID", this.OptionCountyID);
            }

            //see if  is diff
            if (copyResponseList.OptionMarketID != this.OptionMarketID)
            {
                ResponseList.Update(this.SurveyQuestionResponseID, "OptionMarketID", this.OptionMarketID);
            }

            //see if  is diff
            if (copyResponseList.OptionStationID != this.OptionStationID)
            {
                ResponseList.Update(this.SurveyQuestionResponseID, "OptionStationID", this.OptionStationID);
            }

            //see if  is diff
            if (copyResponseList.UserTagOption != this.UserTagOption)
            {
                ResponseList.Update(this.SurveyQuestionResponseID, "UserTagOption", this.UserTagOption);
            }

            //see if  is diff
            if (copyResponseList.ChartOptionColor != this.ChartOptionColor)
            {
                ResponseList.Update(this.SurveyQuestionResponseID, "ChartOptionColor", this.ChartOptionColor);
            }




        }

        public static void QuickUpdate()
        {
            //get list of sqrid
            string sqridList = Functions.FormData("sqrid");
            string[] arrList = Functions.Split(sqridList);

            //loop through all of them
            for (int counter = 0; counter < arrList.Length; counter++)
            {
                int surveyQuestionResponseListID = Functions.cmm_cint(arrList[counter]);

                if (surveyQuestionResponseListID > 0)
                {
                    //first let's get a copy of the record so we can compare answers and see what we
                    //really need to update
                    ResponseList updateResponseList = new ResponseList(surveyQuestionResponseListID);
                    string optionValue = Functions.FormData("sqrid_" + surveyQuestionResponseListID + "_OptionValue");
                    string englishText = Functions.FormData("sqrid_" + surveyQuestionResponseListID + "_EnglishOptionText");
                    string spanishText = Functions.FormData("sqrid_" + surveyQuestionResponseListID + "_SpanishOptionText");
                    Double weightValue = Functions.cmm_csng(Functions.FormData("sqrid_" + surveyQuestionResponseListID + "_WeightValue"));


                    //see if OptionValue is diff
                    if (updateResponseList.OptionValue != optionValue)
                    {
                        ResponseList.Update(surveyQuestionResponseListID, "OptionValue", optionValue);
                    }

                    //see if EnglishOptionText is diff
                    if (updateResponseList.EnglishOptionText != englishText)
                    {
                        ResponseList.Update(surveyQuestionResponseListID, "EnglishOptionText", englishText);
                    }

                    //see if SpanishOptionText is diff
                    if (updateResponseList.SpanishOptionText != spanishText)
                    {
                        ResponseList.Update(surveyQuestionResponseListID, "SpanishOptionText", spanishText);
                    }

                    //see if WeightValue is diff
                    if (updateResponseList.WeightValue != weightValue)
                    {
                        ResponseList.Update(surveyQuestionResponseListID, "WeightValue", weightValue);
                    }

                }

            }



          



        }

        public void Add()
        {

            DatabaseConnect data = new DatabaseConnect();
            try
            {
               
                data.StoredProcedure = "SurveyResponseList_Process";
                data.AddParam("@Type", "responselist-add");
                data.AddParam("@SurveyQuestionID", this.SurveyQuestionID);
                data.AddParam("@AddedBy", Functions.CurrentUser());
                this.SurveyQuestionResponseID = data.NewID(true);

                //now add the rest
                this.Update("OptionValue", this.OptionValue);
                this.Update("EnglishOptionText", this.EnglishOptionText);
                this.Update("SpanishOptionText", this.SpanishOptionText);
                this.Update("ImageFile", this.ImageFile);
                this.Update("NoneOption", this.NoneOption);
                this.Update("DoNotRotate", this.DoNotRotate);
                this.Update("StationID", this.StationID);
                this.Update("ExcludeIncludeShow", this.ExcludeIncludeShow);
                this.Update("WeightValue", this.WeightValue);
                this.Update("OtherOption", this.OtherOption);
                this.Update("PDFText", this.PDFText);

                this.Update("MarketID", this.MarketID);
                this.Update("OptionCountyID", this.OptionCountyID);
                this.Update("OptionMarketID", this.OptionMarketID);
                this.Update("OptionStationID", this.OptionStationID);
                this.Update("ShowOrder", 100);
                this.Update("UserTagOption", this.UserTagOption);

            }
            catch (Exception ex)
            {
                
                Log log = new Log("ResponseList.Add", Functions.WebsiteRootLocation());
                log.AddNote("Error", ex.Message);
                log.sendEmail = true;
                log.ErrorLog();
                
            }
            finally
            {
                data.Dispose();
            }
        }
        public ResponseList DeepCopy()
        {
            ResponseList other = (ResponseList)this.MemberwiseClone();
            return other;
        }
        #endregion

        public static void MoveOption(int surveyQuestionID, int moveFromSurveyQuestionResponseID, int moveToSurveyQuestionResponseID)
        {
            //first let's load the move to SurveyQuestion and get it's current order

            CMM.ResponseList moveToResponseItem = new CMM.ResponseList(moveToSurveyQuestionResponseID);
            CMM.ResponseList moveFromResponseItem = new CMM.ResponseList(moveFromSurveyQuestionResponseID);

            if (moveToResponseItem.ShowOrder > moveFromResponseItem.ShowOrder)
            {
                //update the new show orde
                CMM.ResponseList.Update(moveFromSurveyQuestionResponseID, "ShowOrder", moveToResponseItem.ShowOrder);
                CMM.ResponseList.Update(moveFromSurveyQuestionResponseID, "TempShowOrder", 1);
                CMM.ResponseList.Update(moveToSurveyQuestionResponseID, "TempShowOrder", 0);
            }
            else
            {
                //update the new show orde
                CMM.ResponseList.Update(moveFromSurveyQuestionResponseID, "ShowOrder", moveToResponseItem.ShowOrder);
                CMM.ResponseList.Update(moveFromSurveyQuestionResponseID, "TempShowOrder", 0);
                CMM.ResponseList.Update(moveToSurveyQuestionResponseID, "TempShowOrder", 1);
            }


            ResponseList.ReOrder(surveyQuestionID);


        }
        
        public static void ReOrder(int surveyQuestionID, int marketID = 0)
        {
            if (surveyQuestionID == 0)
            {
                return;
            }

            DatabaseConnect data = new DatabaseConnect();
            try
            {
               
                data.StoredProcedure = "SurveyResponseList_Process";
                data.AddParam("@Type", "responselist-reorder");
                data.AddParam("@SurveyQuestionID", surveyQuestionID);
                data.AddParam("@MarketID", marketID);
                data.Execute(true);
            }
            catch (Exception ex)
            {
                
                Log log = new Log("ResponseList.ReOrder", Functions.WebsiteRootLocation());
                log.AddNote("Error", ex.Message);
                log.sendEmail = true;
                log.ErrorLog();
                
            }
            finally
            {
                data.Dispose();
            }
        }

        public void Validate(Project project)
        {
            this.ValidationErrors = 0;
            this.ValidationNotes = "";
            

        }
        public static ResponseList[] ConvertFromStationRoster(CMM.Station[] stationList)
        {
            ResponseList[] responseList = new ResponseList[stationList.Length + 2];

            int optionCounter = -1;


            for (int counter = 0; counter < stationList.Length; counter++)
            {
                CMM.Station station = stationList[counter];
                optionCounter++;

                responseList[optionCounter] = new ResponseList();

                responseList[optionCounter].OptionStationID = station.StationID;
                responseList[optionCounter].StationID = station.StationID;
                responseList[optionCounter].StationCalls = station.StationName;

                string englishText = "";
                string frequency = station.Frequency;
                string stationName = station.StationName;
                string branding = station.StationBranding;
                string slogan = station.Slogan;


                englishText = frequency;
                englishText = Functions.cmm_cstr(englishText);

                englishText += " " + stationName;
                englishText = Functions.cmm_cstr(englishText);

                englishText += " " + branding;
                englishText = Functions.cmm_cstr(englishText);

                englishText += " " + slogan;
                englishText = Functions.cmm_cstr(englishText);


                responseList[optionCounter].SurveyQuestionResponseID = station.StationID;
                responseList[optionCounter].EnglishOptionText = englishText;
                responseList[optionCounter].OptionValue = station.StationName;
                responseList[optionCounter].ShowResponse = true;

            }


            //then add none and other
            optionCounter++;
            responseList[optionCounter] = new ResponseList();
            responseList[optionCounter].OptionStationID = 20137;
            responseList[optionCounter].StationID = 20137;
            responseList[optionCounter].StationCalls = "Other";
            responseList[optionCounter].SurveyQuestionResponseID = 20137;
            responseList[optionCounter].EnglishOptionText = "Other";
            responseList[optionCounter].OptionValue = "Other";
            responseList[optionCounter].ShowResponse = true;
            responseList[optionCounter].OtherOption = true;

            //then add none and other
            optionCounter++;
            responseList[optionCounter] = new ResponseList();
            responseList[optionCounter].OptionStationID = 20110;
            responseList[optionCounter].StationID = 20110;
            responseList[optionCounter].StationCalls = "None";
            responseList[optionCounter].SurveyQuestionResponseID = 20110;
            responseList[optionCounter].EnglishOptionText = "None";
            responseList[optionCounter].OptionValue = "None";
            responseList[optionCounter].ShowResponse = true;
            responseList[optionCounter].NoneOption = true;
            return responseList;
        }


    }

    public class ResponseExcludeInclude
    {
        private int MasterTableID = 154;

        public int ResponseListExclusionID = 0;
        public int SurveyQuestionID = 0;
        public int ExcludeSurveyQuestionID = 0;
        public int IncludeSurveyQuestionID = 0;
         public string DateAdded = "";
        public string AddedBy = "";
         public string DateRemoved = "";
         public string RemovedBy = "";

        public ResponseExcludeInclude() { }
        public ResponseExcludeInclude(int responseListExclusionID)
        {
            string localFunction = "QuestionType(int)";
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;

            try
            {

                data.StoredProcedure = "SurveyQuestion_ResponseListExcludeInclude_Process";
                data.AddParam("@Type", "responselist-excludeinclude-information");
                data.AddParam("@ResponseListExclusionID", responseListExclusionID);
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

                this.ResponseListExclusionID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "ResponseListExclusionID"));
                this.SurveyQuestionID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "SurveyQuestionID"));
                this.ExcludeSurveyQuestionID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "ExcludeSurveyQuestionID"));
                this.IncludeSurveyQuestionID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "IncludeSurveyQuestionID"));
                this.DateAdded = DatabaseConnect.DataRowField(row, "DateAdded");
                this.AddedBy = DatabaseConnect.DataRowField(row, "AddedBy");
                this.RemovedBy = DatabaseConnect.DataRowField(row, "RemovedBy");
                this.DateRemoved = DatabaseConnect.DataRowField(row, "DateRemoved");
            }
            catch (Exception ex)
            {
                Log log = new Log("ResponseExcludeInclude.LoadRecord", Functions.WebsiteRootLocation());
                log.AddNote("Error", ex.Message);
                log.sendEmail = true;
                log.ErrorLog();
                
            }
        }

         public static ResponseExcludeInclude[] List(int surveyQuestionID, string excludeIncludeType)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            ResponseExcludeInclude[] list = null;
            int counter = 0;
            try
            {

                data.StoredProcedure = "SurveyQuestion_ResponseListExcludeInclude_Process";
                switch (Functions.LowerCase(excludeIncludeType))
                {
                    case "all":
                        data.AddParam("@Type", "responselist-excludeinclude-all-list");
                        break;
                    case "include":
                        data.AddParam("@Type", "responselist-excludeinclude-include-list");
                        break;
                    case "exclude":
                        data.AddParam("@Type", "responselist-excludeinclude-exclude-list");
                        break;
                }
                data.AddParam("@SurveyQuestionID", surveyQuestionID);
                dt = data.GetData(true, "ResponseExcludeInclude.List");
                list = new ResponseExcludeInclude[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    list[counter] = new ResponseExcludeInclude();
                    list[counter].LoadRecord(row);
                    counter++;
                }
            }
            catch
            {

            }
            finally
            {
                data.Dispose();
            }

            return list;

        }
        public void Update(string fieldName, object fieldValue, bool trackChanges = false)
        {
            CMM.Data.UpdateField(this.MasterTableID, fieldName, this.ResponseListExclusionID, fieldValue, trackChanges);
        }
        public static void Update(int responseListExclusionID, string fieldName, object fieldValue, bool trackChanges = false)
        {
            ResponseExcludeInclude exclusion = new ResponseExcludeInclude(responseListExclusionID);
            exclusion.Update(fieldName, fieldValue, trackChanges);
        }
        public string Add()
        {
            DatabaseConnect data = new DatabaseConnect();

            if (this.SurveyQuestionID == 0)
            {
                return CMM.JSON.jsonWrite(false, "Couldn't find a Survey Question");
            }
            if ((this.ExcludeSurveyQuestionID == 0) && (this.IncludeSurveyQuestionID == 0))
            {
                return CMM.JSON.jsonWrite(false, "Please select a Question");
            }

            try
            {

                data.StoredProcedure = "SurveyQuestion_ResponseListExcludeInclude_Process";
                data.AddParam("@Type", "responselist-excludeinclude-add");
                data.AddParam("@SurveyQuestionID", this.SurveyQuestionID);
                data.AddParam("@UserName", Functions.CurrentUser());
                this.ResponseListExclusionID = data.NewID(true);
            }
            catch (Exception ex)
            {
                Log log = new Log("ResponseExcludeInclude.Add", Functions.WebsiteRootLocation());
                log.AddNote("Error", ex.Message);
                log.sendEmail = true;
                log.ErrorLog();
                
            }
            finally
            {
                data.Dispose();
            }

            if (this.ResponseListExclusionID > 0)
            {
                if (this.ExcludeSurveyQuestionID > 0)
                {
                    this.Update("ExcludeSurveyQuestionID", this.ExcludeSurveyQuestionID);
                }

                if (this.IncludeSurveyQuestionID > 0)
                {
                    this.Update("IncludeSurveyQuestionID", this.IncludeSurveyQuestionID);

                }                

            }

            return CMM.JSON.jsonWrite(true, this.ResponseListExclusionID.ToString());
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
        public static string ProcessFormData()
        {
            int surveyQuestionID = CMM.Functions.cmm_cint(CMM.Functions.FormData("sqid"));
            string[] processSurveyQuestionList = Functions.Split(Functions.FormData("IncludeExcludeSQID"));
            ResponseExcludeInclude[] currentList = List(surveyQuestionID, "all");

            //we need to clear out any previous options, and we'll jsut re-add them
            for (int counter = 0; counter < currentList.Length; counter++)
            {
                ResponseExcludeInclude option = currentList[counter];
                option.Remove();
            }

            for (int counter = 0; counter < processSurveyQuestionList.Length; counter++)
            {
                int processSurveyQuestionID = CMM.Functions.cmm_cint(processSurveyQuestionList[counter]);
          
                if (processSurveyQuestionID > 0)
                {
                    int includeExcludeQuestion = Functions.cmm_cint(Functions.FormData("IncludeExcludeSQID" + processSurveyQuestionID));
          
                    ResponseExcludeInclude newOption = new ResponseExcludeInclude();

                    switch (includeExcludeQuestion)
                    {
                        case 1: //include
                            newOption.SurveyQuestionID = surveyQuestionID;
                            newOption.IncludeSurveyQuestionID = processSurveyQuestionID;
                            newOption.Add();
                            break;
                        case 2: //exclude
                            newOption.SurveyQuestionID = surveyQuestionID;
                            newOption.ExcludeSurveyQuestionID = processSurveyQuestionID;
                            newOption.Add();
                            break;
                    }
                  
                }
            }


            return JSON.jsonWrite(true, "success");
        }
        public static bool HasInclude(ResponseExcludeInclude[] optionList, int surveyQuestionID)
        {           
            for (int counter = 0; counter < optionList.Length; counter++)
            {
                ResponseExcludeInclude option = optionList[counter];
                if (option.IncludeSurveyQuestionID == surveyQuestionID)
                {
                    return true;
                }
            }

            return false;
        }

        public static bool HasExclude(ResponseExcludeInclude[] optionList, int surveyQuestionID)
        {
            for (int counter = 0; counter < optionList.Length; counter++)
            {
                ResponseExcludeInclude option = optionList[counter];
                if (option.ExcludeSurveyQuestionID  == surveyQuestionID)
                {
                    return true;
                }
            }

            return false;
        }

    }

    public class ResponseListSearchType
    {
        public const int RESPONSE_LIST_SEARCH_TYPE_TOTAL_OPTIONS = 3;

        public const int RESPONSE_LIST_SEARCH_TYPE_SHOW_LIST = 0;
        public const int RESPONSE_LIST_SEARCH_TYPE_SEARCH_WHOLE_WORD = 1;
        public const int RESPONSE_LIST_SEARCH_TYPE_SEARCH_PARTIAL_WORD = 2;
        public const int RESPONSE_LIST_SEARCH_TYPE_DROPDOWN = 3;


        public int ResponseListSearchTypeID = 0;
         public string ResponseListSearchTypeName = "";

        public ResponseListSearchType()
        {

        }

        public static ResponseListSearchType[] List()
        {
            ResponseListSearchType[] theList = new ResponseListSearchType[RESPONSE_LIST_SEARCH_TYPE_TOTAL_OPTIONS];

            theList[0] = new ResponseListSearchType();
            theList[0].ResponseListSearchTypeID = RESPONSE_LIST_SEARCH_TYPE_SHOW_LIST;
            theList[0].ResponseListSearchTypeName = GetSearchTypeNameName(theList[0].ResponseListSearchTypeID);

            theList[1] = new ResponseListSearchType();
            theList[1].ResponseListSearchTypeID = RESPONSE_LIST_SEARCH_TYPE_SEARCH_WHOLE_WORD;
            theList[1].ResponseListSearchTypeName = GetSearchTypeNameName(theList[1].ResponseListSearchTypeID);

            theList[2] = new ResponseListSearchType();
            theList[2].ResponseListSearchTypeID = RESPONSE_LIST_SEARCH_TYPE_SEARCH_PARTIAL_WORD;
            theList[2].ResponseListSearchTypeName = GetSearchTypeNameName(theList[2].ResponseListSearchTypeID);


            return theList;

        }
        public static DropDownData[] DropDownList()
        {

            ResponseListSearchType[] theList = ResponseListSearchType.List();

            DropDownData[] dropDownList = new CMM.DropDownData[theList.Length];


            for (int counter = 0; counter < theList.Length; counter++)
            {
                dropDownList[counter] = new CMM.DropDownData();
                dropDownList[counter].DropDownValue = theList[counter].ResponseListSearchTypeID.ToString();
                dropDownList[counter].DropDownDescription = theList[counter].ResponseListSearchTypeName;
            }

            return dropDownList;

        }
        public static string GetSearchTypeNameName(int responseListSearchTypeID)
        {
            switch (responseListSearchTypeID)
            {
                case RESPONSE_LIST_SEARCH_TYPE_SHOW_LIST:
                    return "Show List";
                case RESPONSE_LIST_SEARCH_TYPE_SEARCH_WHOLE_WORD:
                    return "Search Whole Word";
                case RESPONSE_LIST_SEARCH_TYPE_SEARCH_PARTIAL_WORD:
                   return "Search Partial Word";
            }

            return "N/A";
        }
    }
}
