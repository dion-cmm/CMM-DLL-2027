using DocumentFormat.OpenXml.Spreadsheet;
using Org.BouncyCastle.Asn1.X509;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace CMM
{
    public class SuperBowlSquare
    {
       
        /*************************************************************************/
        public const int CriticalMassMediaAppID = 207;
        public const int CriticalMassMediaAdminAppID = 208;
        /*************************************************************************/

        //SuperBowlSquaresSheet - Table 556
        //SuperBowlSquaresSheetSetup = Table 557

        /*************************************************************************/
        public const int MasterTableID = 555;
        /*************************************************************************/

        /*************************************************************************/
        public int SuperBowlSquareID = 0;
        public string GameTitle = "";
        public string StartDate = "";
        public string EndDate = "";
        public bool Active = false;
        public string Instructions = "";
        public int TotalMaxEntries = 0;
        public string Team1Name = "";
        public string Team2Name = "";

        public int Q1Team1Score = 0;
        public int Q1Team2Score = 0;
        public int Q2Team1Score = 0;
        public int Q2Team2Score = 0;
        public int Q3Team1Score = 0;
        public int Q3Team2Score = 0;
        public int Q4Team1Score = 0;
        public int Q4Team2Score = 0;
        public int FinalTeam1Score = 0;
        public int FinalTeam2Score = 0;

        public string DateAdded = "";
        public string AddedBy = "";
        public string DateRemoved = "";
        public string RemovedBy = "";


        /**************************************************************************/
        //for rendering 1.20.26
        /**************************************************************************/
        public CMM.FieldDataRendering FieldDataRendering = null;

        /*************************************************************************/
        public SuperBowlSquare()
        {
        }
        public SuperBowlSquare(int superBowlSquareID)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            string localFunction = "SuperBowlSquares(int)";
            try
            {

                data.StoredProcedure = "SuperBowlSquares_Process";
                data.AddParam("@Type", "superbowl-squares-information");
                data.AddParam("@SuperBowlSquareID", superBowlSquareID);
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
            string localFunction = "SuperBowlSquare.LoadRecord(" + function + ")";
            try
            {
                this.SuperBowlSquareID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "SuperBowlSquareID", localFunction));
                this.GameTitle = DatabaseConnect.DataRowField(row, "GameTitle", localFunction);
                this.Instructions = DatabaseConnect.DataRowField(row, "Instructions", localFunction);
                this.StartDate = DatabaseConnect.DataRowField(row, "StartDate", localFunction);
                this.EndDate = DatabaseConnect.DataRowField(row, "EndDate", localFunction);
                this.Team1Name = DatabaseConnect.DataRowField(row, "Team1Name", localFunction);
                this.Team2Name = DatabaseConnect.DataRowField(row, "Team2Name", localFunction);
                this.TotalMaxEntries = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "TotalMaxEntries", localFunction));
                this.Active = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "Active", localFunction));

                this.Q1Team1Score = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "Q1Team1Score", localFunction));
                this.Q1Team2Score = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "Q1Team2Score", localFunction));
                this.Q2Team1Score = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "Q2Team1Score", localFunction));
                this.Q2Team2Score = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "Q2Team2Score", localFunction));
                this.Q3Team1Score = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "Q3Team1Score", localFunction));
                this.Q3Team2Score = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "Q3Team2Score", localFunction));
                this.Q4Team1Score = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "Q4Team1Score", localFunction));
                this.Q4Team2Score = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "Q4Team2Score", localFunction));
                this.FinalTeam1Score = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "FinalTeam1Score", localFunction));
                this.FinalTeam2Score = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "FinalTeam2Score", localFunction));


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
        #region
        public void Update(string fieldName, object fieldValue, bool trackChanges = false)
        {
            CMM.Data.UpdateField(SuperBowlSquare.MasterTableID, fieldName, this.SuperBowlSquareID, fieldValue);
        }
        public static void Update(int SuperBowlSquaresID, string fieldName, object fieldValue, bool trackChanges = false)
        {
        SuperBowlSquare superBowlSquare = new SuperBowlSquare(SuperBowlSquaresID);
        superBowlSquare.Update(fieldName, fieldValue, trackChanges);
        }

        public void UpdateScores()
        {

            this.Update("Q1Team1Score", this.Q1Team1Score);
            this.Update("Q2Team1Score", this.Q2Team1Score);
            this.Update("Q3Team1Score", this.Q3Team1Score);
            this.Update("Q4Team1Score", this.Q4Team1Score);
            this.Update("FinalTeam1Score", this.FinalTeam1Score);

            this.Update("Q1Team2Score", this.Q1Team2Score);
            this.Update("Q2Team2Score", this.Q2Team2Score);
            this.Update("Q3Team2Score", this.Q3Team2Score);
            this.Update("Q4Team2Score", this.Q4Team2Score);
            this.Update("FinalTeam2Score", this.FinalTeam2Score);

        }
        public string Add()
        {
            DatabaseConnect data = new DatabaseConnect();

            try
            {

                data.StoredProcedure = "SuperBowlSquares_Process";
            data.AddParam("@Type", "superbowl-squares-add");
            data.AddParam("@GameTitle", this.GameTitle);
            data.AddParam("@UserName", Functions.CurrentUser());
                this.SuperBowlSquareID = data.NewID(true);
            }
            catch (Exception ex)
            {
                return CMM.JSON.jsonWrite(false, "There was a problem: " + ex.Message);
            }
            finally
            {
                data.Dispose();
            }

        if (this.SuperBowlSquareID > 0)
        {
            this.Update("StartDate", this.StartDate);
            this.Update("EndDate", this.EndDate);
            this.Update("Team1Name", this.Team1Name);
            this.Update("Team2Name", this.Team2Name);
            return CMM.JSON.jsonWrite(true, this.SuperBowlSquareID.ToString());

        }
        else
        {
            return CMM.JSON.jsonWrite(false, "There was a problem");
        }
    }

        public string AddForm()
        {
            CMM.CriticalMassMediaApp cmmApp = new CMM.CriticalMassMediaApp(SuperBowlSquare.CriticalMassMediaAdminAppID);           
            cmmApp.LoadHelpList();

            if (string.IsNullOrEmpty(this.GameTitle))
            {
                return CMM.JSON.jsonWrite(false, cmmApp.GetHelpText(2932));
            }

            if (string.IsNullOrEmpty(Functions.cmm_date(this.StartDate)))
            {
                return CMM.JSON.jsonWrite(false, cmmApp.GetHelpText(2933));
            }

            if (string.IsNullOrEmpty(Functions.cmm_date(this.EndDate)))
            {
                return CMM.JSON.jsonWrite(false, cmmApp.GetHelpText(2933));
            }

            if (string.IsNullOrEmpty(this.Team1Name))
            {
                return CMM.JSON.jsonWrite(false, cmmApp.GetHelpText(2934));
            }

            if (string.IsNullOrEmpty(this.Team2Name))
            {
                return CMM.JSON.jsonWrite(false, cmmApp.GetHelpText(2935));
            }

            return this.Add();
        }
        public string Remove()
            {
                this.Update("DateRemoved", "getdate()");
                this.Update("RemovedBy", Functions.CurrentUser());
                return CMM.JSON.jsonWrite(true, this.SuperBowlSquareID.ToString());
            }
        public static string Remove(int superBowlSquareID)
        {
        SuperBowlSquare superBowlSquares = new SuperBowlSquare(superBowlSquareID);
            return superBowlSquares.Remove();
        }
        #endregion
        /*************************************************************************/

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
                fieldID = AdminField.GetFieldID(SuperBowlSquare.MasterTableID, fieldName, this.FieldDataRendering.AdminFieldList);
            }

            //***************************************************************
            // Let's render the data and return
            //***************************************************************
            string renderedValue = RenderField(fieldID);

            return renderedValue;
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
            string renderedValue = CMM.AdminField.GetRenderFieldValueDION(this, this.FieldDataRendering, this.SuperBowlSquareID, fieldID);

            //***************************************************************
            // Return the value
            //***************************************************************
            return renderedValue;
        }


        #endregion
        //***************************************************************
        //***************************************************************

        /*************************************************************************/
        /* Send Numbers Picked 
        /*************************************************************************/
        #region
        public static Personnel[] GetListOfAllUsers(int superBowlSquareID)
        {
            /*************************************************************************/
            //INitialize 500 recods
            /*************************************************************************/
            CMM.Personnel[] personnelList = new Personnel[500];
            for (int counter = 0; counter < personnelList.Length; counter++)
            {
                personnelList[counter] = new Personnel();
                personnelList[counter].ValidRecord = false;
            }

            SuperBowlSquareSheetSetup[] sheetList = CMM.SuperBowlSquare.SuperBowlSquareSheetSetup.List(superBowlSquareID);

            string perosonnelTracker = "";

            for (int sheetCounter = 0; sheetCounter < sheetList.Length; sheetCounter++)
            {
                SuperBowlSquareSheetSetup sheet = sheetList[sheetCounter];

                for (int rowCounter = 1; rowCounter <= 10; rowCounter++)
                {
                    for (int colCounter = 1; colCounter <= 10; colCounter++)
                    {
                        string fieldName = "Row" + rowCounter + "Col" + colCounter + "User";
                        int personnelID = Functions.cmm_cint(sheet.GetFieldValue(fieldName));
                        if (personnelID > 0)
                        {
                            if (!string.IsNullOrEmpty(perosonnelTracker))
                            {
                                perosonnelTracker += ",";
                            }
                            perosonnelTracker += personnelID.ToString();
                        }                        
                    }
                }
            }

            perosonnelTracker = Functions.RemoveDuplicates(perosonnelTracker);

            string[] personnelArray = Functions.Split(perosonnelTracker);
            for (int counter = 0; counter < personnelArray.Length; counter++)
            {
                int personnelID = Functions.cmm_cint(personnelArray[counter]);
                if (personnelID > 0)
                {
                    personnelList[counter] = new Personnel(personnelID);
                    personnelList[counter].ValidRecord = true;
                }
            }

            personnelList = Array.FindAll(personnelList, x => x.ValidRecord == true);

            personnelList = personnelList.OrderBy(t => t.Name).ToArray();

            return personnelList;
        }

        public static void SendNumbersPickedEmail(int superBowlSquareID)
        {
            CMM.SuperBowlSquare superBowlSquare = new SuperBowlSquare(superBowlSquareID);
            string rowTeam = superBowlSquare.Team2Name;
            string columnTeam = superBowlSquare.Team1Name;


            CMM.Personnel[] personnelList = GetListOfAllUsers(superBowlSquareID);

            SuperBowlSquareSheetSetup[] sheetList = CMM.SuperBowlSquare.SuperBowlSquareSheetSetup.List(superBowlSquareID);

            for (int personnelCounter = 0; personnelCounter < personnelList.Length; personnelCounter++)
            {
                CMM.Personnel personnel = personnelList[personnelCounter];

                string personnelScoreTracker = "";

                for (int sheetCounter = 0; sheetCounter < sheetList.Length; sheetCounter++)
                {
                    SuperBowlSquareSheetSetup sheet = sheetList[sheetCounter];

                    string personnelScoreTrackerSheet = "";
                    for (int rowCounter = 1; rowCounter <= 10; rowCounter++)
                    {
                        for (int colCounter = 1; colCounter <= 10; colCounter++)
                        {
                            string fieldName = "Row" + rowCounter + "Col" + colCounter + "User";
                            int personnelID = Functions.cmm_cint(sheet.GetFieldValue(fieldName));
                            if (personnelID == personnel.PersonnelID)
                            {
                                fieldName = "Row" + rowCounter + "Number";
                                string rowValue = sheet.GetFieldValue(fieldName);

                                fieldName = "Col" + colCounter + "Number";
                                string colValue = sheet.GetFieldValue(fieldName);

                                personnelScoreTrackerSheet += rowTeam + " " + rowValue + " - " + columnTeam + " " + colValue + "<br>";

                            }
                        }
                    }

                    if (!string.IsNullOrEmpty(personnelScoreTrackerSheet))
                    {
                        personnelScoreTracker += "<strong>" + sheet.SheetName + "</strong><br>";
                        personnelScoreTracker += personnelScoreTrackerSheet + "<hr>";
                    }
                }

                if (!string.IsNullOrEmpty(personnelScoreTracker))
                {
                    //send email
                    CMM.Email cmmEmail = new Email(CMM.Email.CONNECT, 357);
                    cmmEmail.To = personnel.Email;
                    cmmEmail.Message = Functions.cmm_replace(cmmEmail.Message, "[NAME]", personnel.Name);
                    cmmEmail.Message = Functions.cmm_replace(cmmEmail.Message, "[SUPERBOWL_PICKS]", personnelScoreTracker);
                    cmmEmail.Send();

                }
            }

        }

        #endregion
        public string GetScore(int quarter, bool showTeamName  = false, CMM.SuperBowlSquare.SuperBowlSquareSheetSetup sheet = null)
        {
            string returnScore = "";

            int score1 = 0;
            int score2 = 0;
            switch (quarter)
            {
                case 1:
                    if ((this.Q1Team1Score == -1) || (this.Q1Team2Score == -1))
                    {
                        score1 = -1;
                        score2 = -1;
                        returnScore = "N/A";
                    }
                    else
                    {
                        if (showTeamName)
                        {
                            returnScore = this.Team1Name + " " + this.Q1Team1Score + " " + this.Team2Name + " " + this.Q1Team2Score;
                        }
                        else
                        {
                            returnScore = this.Q1Team1Score + "-" + this.Q1Team2Score;
                        }
                        score1 =this.Q1Team1Score;
                        score2 = this.Q1Team2Score;

                    }
                    break;
                case 2:
                    if ((this.Q2Team1Score == -1) || (this.Q2Team2Score == -1))
                    {
                        score1 = -1;
                        score2 = -1;
                        returnScore = "N/A";
                    }
                    else
                    {
                        if (showTeamName)
                        {
                            returnScore = this.Team1Name + " " + this.Q2Team1Score + " " + this.Team2Name + " " + this.Q2Team2Score;
                        }
                        else
                        {
                            returnScore = this.Q2Team1Score + "-" + this.Q2Team2Score;
                        }
                        score1 = this.Q2Team1Score;
                        score2 = this.Q2Team2Score;

                    }
                    break;
                case 3:
                    if ((this.Q3Team1Score == -1) || (this.Q3Team2Score == -1))
                    {
                        score1 = -1;
                        score2 = -1;
                        returnScore = "N/A";
                    }
                    else
                    {
                        if (showTeamName)
                        {
                            returnScore = this.Team1Name + " " + this.Q3Team1Score + " " + this.Team2Name + " " + this.Q3Team2Score;
                        }
                        else
                        {
                            returnScore = this.Q3Team1Score + "-" + this.Q3Team2Score;
                        }
                        score1 = this.Q3Team1Score;
                        score2 = this.Q3Team2Score;

                    }
                    break;
                case 4:
                    if ((this.Q4Team1Score == -1) || (this.Q4Team2Score == -1))
                    {
                        score1 = -1;
                        score2 = -1;
                        returnScore = "N/A";
                    }
                    else
                    {
                        if (showTeamName)
                        {
                            returnScore = this.Team1Name + " " + this.Q4Team1Score + " " + this.Team2Name + " " + this.Q4Team2Score;
                        }
                        else
                        {
                            returnScore = this.Q4Team1Score + "-" + this.Q4Team2Score;
                        }
                        score1 = this.Q4Team1Score;
                        score2 = this.Q4Team2Score;

                    }
                    break;
                case 5:
                    if ((this.FinalTeam1Score == -1) || (this.FinalTeam2Score == -1))
                    {
                        score1 = -1;
                        score2 = -1;
                        returnScore = "N/A";
                    }
                    else
                    {
                        if (showTeamName)
                        {
                            returnScore = this.Team1Name + " " + this.FinalTeam1Score + "-" + this.Team2Name + " " + this.FinalTeam2Score;
                        }
                        else
                        {
                            returnScore = this.FinalTeam1Score + "-" + this.FinalTeam2Score;
                        }
                        score1 = this.FinalTeam1Score;
                        score2 = this.FinalTeam2Score;

                    }
                    break;
            }

            if (sheet !=null)
            {
                if ((score1 >= 0) && (score2 >= 0))
                {
                    int rightScore1 = Functions.cmm_cint(Functions.cmm_right(score1.ToString(), 1));
                    int rightScore2 = Functions.cmm_cint(Functions.cmm_right(score2.ToString(), 1));

                    int winningRow = 0;
                    int winningCol = 0;

                    for (int rowCounter = 1; rowCounter <= 10; rowCounter++)
                    {
                        for (int colCounter = 1; colCounter <= 10; colCounter++)
                        {
                            string colFieldName = "Col" +  colCounter + "Number";
                            int colFieldData = Functions.cmm_cint(sheet.GetFieldValue(colFieldName));

                            string rowFieldName = "Row" + rowCounter + "Number";
                            int rowFieldData = Functions.cmm_cint(sheet.GetFieldValue(rowFieldName));


                            if (rowFieldData == rightScore2)
                            {
                                winningRow = rowCounter;
                            }

                            if (colFieldData == rightScore1)
                            {
                                winningCol = colCounter;
                            }
                        }
                    }

                    if ((winningRow > 0) && (winningCol > 0))
                    {
                        string fieldName = "Row" + winningRow + "Col" + winningCol + "User";
                        string fieldData = sheet.GetFieldValue(fieldName);

                        //if it's already claimed
                        int cellUserID = Functions.cmm_cint(fieldData);
                        if (cellUserID > 0)
                        {
                            Personnel personnel = new Personnel(cellUserID);
                            returnScore += " (" + personnel.Name + ")";
                        }

                    }
                }

            }





            return returnScore;
        }

        public static SuperBowlSquare[] List()
            {
                DatabaseConnect data = new DatabaseConnect();
                DataTable dt = null;
            SuperBowlSquare[] list = null;
                int counter = 0;
                string localFunction = "SuperBowlSquare.List()";

                try
                {

                    data.StoredProcedure = "SuperBowlSquares_Process";
                    data.AddParam("@Type", "superbowl-squares-list");
                    dt = data.GetData(true, localFunction);
                    list = new SuperBowlSquare[dt.Rows.Count];

                    foreach (DataRow row in dt.Rows)
                    {
                        list[counter] = new SuperBowlSquare();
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

        public static SuperBowlSquare GetActive()
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            SuperBowlSquare[] superBowlSquareList = null;
            int counter = 0;
            string localFunction = "SuperBowlSquare.List()";

            try
            {

                data.StoredProcedure = "SuperBowlSquares_Process";
                data.AddParam("@Type", "superbowl-squares-get-active");
                dt = data.GetData(true, localFunction);
                superBowlSquareList = new SuperBowlSquare[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    superBowlSquareList[counter] = new SuperBowlSquare();
                    superBowlSquareList[counter].LoadRecord(row, localFunction);
                    return superBowlSquareList[counter];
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

            return new SuperBowlSquare();
        }

        /*************************************************************************/
        /*************************************************************************/
        /*************************************************************************/
        /*************************************************************************/


        public class SuperBowlSquareSheetSetup
        {

            //SuperBowlSquaresSheet - Table 556

            /*************************************************************************/
            public const int MasterTableID = 557;
            /*************************************************************************/

            /*************************************************************************/
            public int SuperBowlSquareSheetSetupID = 0;
            public int SuperBowlSquareID = 0;
            public bool CMMOnly = false;
            public string SheetName = "";
            public string SheetInformation = "";

            public int MaxEntries = 0;

            public int Row1Number = 0;
            public int Row2Number = 0;
            public int Row3Number = 0;
            public int Row4Number = 0;
            public int Row5Number = 0;
            public int Row6Number = 0;
            public int Row7Number = 0;
            public int Row8Number = 0;
            public int Row9Number = 0;
            public int Row10Number = 0;

            public int Col1Number = 0;
            public int Col2Number = 0;
            public int Col3Number = 0;
            public int Col4Number = 0;
            public int Col5Number = 0;
            public int Col6Number = 0;
            public int Col7Number = 0;
            public int Col8Number = 0;
            public int Col9Number = 0;
            public int Col10Number = 0;

            public int Row1Col1User = 0;
            public int Row1Col2User = 0;
            public int Row1Col3User = 0;
            public int Row1Col4User = 0;
            public int Row1Col5User = 0;
            public int Row1Col6User = 0;
            public int Row1Col7User = 0;
            public int Row1Col8User = 0;
            public int Row1Col9User = 0;
            public int Row1Col10User = 0;

            public int Row2Col1User = 0;
            public int Row2Col2User = 0;
            public int Row2Col3User = 0;
            public int Row2Col4User = 0;
            public int Row2Col5User = 0;
            public int Row2Col6User = 0;
            public int Row2Col7User = 0;
            public int Row2Col8User = 0;
            public int Row2Col9User = 0;
            public int Row2Col10User = 0;

            public int Row3Col1User = 0;
            public int Row3Col2User = 0;
            public int Row3Col3User = 0;
            public int Row3Col4User = 0;
            public int Row3Col5User = 0;
            public int Row3Col6User = 0;
            public int Row3Col7User = 0;
            public int Row3Col8User = 0;
            public int Row3Col9User = 0;
            public int Row3Col10User = 0;

            public int Row4Col1User = 0;
            public int Row4Col2User = 0;
            public int Row4Col3User = 0;
            public int Row4Col4User = 0;
            public int Row4Col5User = 0;
            public int Row4Col6User = 0;
            public int Row4Col7User = 0;
            public int Row4Col8User = 0;
            public int Row4Col9User = 0;
            public int Row4Col10User = 0;

            public int Row5Col1User = 0;
            public int Row5Col2User = 0;
            public int Row5Col3User = 0;
            public int Row5Col4User = 0;
            public int Row5Col5User = 0;
            public int Row5Col6User = 0;
            public int Row5Col7User = 0;
            public int Row5Col8User = 0;
            public int Row5Col9User = 0;
            public int Row5Col10User = 0;

            public int Row6Col1User = 0;
            public int Row6Col2User = 0;
            public int Row6Col3User = 0;
            public int Row6Col4User = 0;
            public int Row6Col5User = 0;
            public int Row6Col6User = 0;
            public int Row6Col7User = 0;
            public int Row6Col8User = 0;
            public int Row6Col9User = 0;
            public int Row6Col10User = 0;

            public int Row7Col1User = 0;
            public int Row7Col2User = 0;
            public int Row7Col3User = 0;
            public int Row7Col4User = 0;
            public int Row7Col5User = 0;
            public int Row7Col6User = 0;
            public int Row7Col7User = 0;
            public int Row7Col8User = 0;
            public int Row7Col9User = 0;
            public int Row7Col10User = 0;

            public int Row8Col1User = 0;
            public int Row8Col2User = 0;
            public int Row8Col3User = 0;
            public int Row8Col4User = 0;
            public int Row8Col5User = 0;
            public int Row8Col6User = 0;
            public int Row8Col7User = 0;
            public int Row8Col8User = 0;
            public int Row8Col9User = 0;
            public int Row8Col10User = 0;

            public int Row9Col1User = 0;
            public int Row9Col2User = 0;
            public int Row9Col3User = 0;
            public int Row9Col4User = 0;
            public int Row9Col5User = 0;
            public int Row9Col6User = 0;
            public int Row9Col7User = 0;
            public int Row9Col8User = 0;
            public int Row9Col9User = 0;
            public int Row9Col10User = 0;

            public int Row10Col1User = 0;
            public int Row10Col2User = 0;
            public int Row10Col3User = 0;
            public int Row10Col4User = 0;
            public int Row10Col5User = 0;
            public int Row10Col6User = 0;
            public int Row10Col7User = 0;
            public int Row10Col8User = 0;
            public int Row10Col9User = 0;
            public int Row10Col10User = 0;

            public string DateAdded = "";
            public string AddedBy = "";
            public string DateRemoved = "";
            public string RemovedBy = "";


            /**************************************************************************/
            //for rendering 1.20.26
            /**************************************************************************/
            public CMM.FieldDataRendering FieldDataRendering = null;



            /*************************************************************************/
            public SuperBowlSquareSheetSetup()
            {
            }
            public SuperBowlSquareSheetSetup(int superBowlSquareSheetSetupID)
            {
                DatabaseConnect data = new DatabaseConnect();
                DataTable dt = null;
                string localFunction = "SuperBowlSquares(int)";
                try
                {

                    data.StoredProcedure = "SuperBowlSquares_Process";
                    data.AddParam("@Type", "superbowl-squares-sheet-setup-information");
                    data.AddParam("@SuperBowlSquareSheetSetupID", superBowlSquareSheetSetupID);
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
                string localFunction = "SuperBowlSquare.LoadRecord(" + function + ")";
                try
                {
                    this.SuperBowlSquareSheetSetupID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "SuperBowlSquareSheetSetupID", localFunction));
                    this.SuperBowlSquareID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "SuperBowlSquareID", localFunction));
                    this.SheetName = DatabaseConnect.DataRowField(row, "SheetName", localFunction);
                    this.SheetInformation = DatabaseConnect.DataRowField(row, "SheetInformation", localFunction);
                    this.CMMOnly = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "CMMOnly", localFunction));


                    this.MaxEntries = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "MaxEntries", localFunction));

                    this.Row1Number = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "Row1Number", localFunction));
                    this.Row2Number = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "Row2Number", localFunction));
                    this.Row3Number = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "Row3Number", localFunction));
                    this.Row4Number = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "Row4Number", localFunction));
                    this.Row5Number = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "Row5Number", localFunction));
                    this.Row6Number = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "Row6Number", localFunction));
                    this.Row7Number = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "Row7Number", localFunction));
                    this.Row8Number = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "Row8Number", localFunction));
                    this.Row9Number = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "Row9Number", localFunction));
                    this.Row10Number = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "Row10Number", localFunction));

                    this.Col1Number = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "Col1Number", localFunction));
                    this.Col2Number = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "Col2Number", localFunction));
                    this.Col3Number = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "Col3Number", localFunction));
                    this.Col4Number = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "Col4Number", localFunction));
                    this.Col5Number = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "Col5Number", localFunction));
                    this.Col6Number = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "Col6Number", localFunction));
                    this.Col7Number = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "Col7Number", localFunction));
                    this.Col8Number = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "Col8Number", localFunction));
                    this.Col9Number = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "Col9Number", localFunction));
                    this.Col10Number = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "Col10Number", localFunction));

                    this.Row1Col1User = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "Row1Col1User", localFunction));
                    this.Row1Col2User = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "Row1Col2User", localFunction));
                    this.Row1Col3User = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "Row1Col3User", localFunction));
                    this.Row1Col4User = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "Row1Col4User", localFunction));
                    this.Row1Col5User = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "Row1Col5User", localFunction));
                    this.Row1Col6User = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "Row1Col6User", localFunction));
                    this.Row1Col7User = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "Row1Col7User", localFunction));
                    this.Row1Col8User = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "Row1Col8User", localFunction));
                    this.Row1Col9User = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "Row1Col9User", localFunction));
                    this.Row1Col10User = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "Row1Col10User", localFunction));

                    this.Row2Col1User = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "Row2Col1User", localFunction));
                    this.Row2Col2User = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "Row2Col2User", localFunction));
                    this.Row2Col3User = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "Row2Col3User", localFunction));
                    this.Row2Col4User = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "Row2Col4User", localFunction));
                    this.Row2Col5User = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "Row2Col5User", localFunction));
                    this.Row2Col6User = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "Row2Col6User", localFunction));
                    this.Row2Col7User = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "Row2Col7User", localFunction));
                    this.Row2Col8User = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "Row2Col8User", localFunction));
                    this.Row2Col9User = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "Row2Col9User", localFunction));
                    this.Row2Col10User = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "Row2Col10User", localFunction));
                    
                    this.Row3Col1User = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "Row3Col1User", localFunction));
                    this.Row3Col2User = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "Row3Col2User", localFunction));
                    this.Row3Col3User = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "Row3Col3User", localFunction));
                    this.Row3Col4User = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "Row3Col4User", localFunction));
                    this.Row3Col5User = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "Row3Col5User", localFunction));
                    this.Row3Col6User = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "Row3Col6User", localFunction));
                    this.Row3Col7User = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "Row3Col7User", localFunction));
                    this.Row3Col8User = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "Row3Col8User", localFunction));
                    this.Row3Col9User = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "Row3Col9User", localFunction));
                    this.Row3Col10User = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "Row3Col10User", localFunction));

                    this.Row4Col1User = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "Row4Col1User", localFunction));
                    this.Row4Col2User = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "Row4Col2User", localFunction));
                    this.Row4Col3User = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "Row4Col3User", localFunction));
                    this.Row4Col4User = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "Row4Col4User", localFunction));
                    this.Row4Col5User = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "Row4Col5User", localFunction));
                    this.Row4Col6User = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "Row4Col6User", localFunction));
                    this.Row4Col7User = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "Row4Col7User", localFunction));
                    this.Row4Col8User = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "Row4Col8User", localFunction));
                    this.Row4Col9User = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "Row4Col9User", localFunction));
                    this.Row4Col10User = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "Row4Col10User", localFunction));

                    this.Row5Col1User = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "Row5Col1User", localFunction));
                    this.Row5Col2User = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "Row5Col2User", localFunction));
                    this.Row5Col3User = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "Row5Col3User", localFunction));
                    this.Row5Col4User = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "Row5Col4User", localFunction));
                    this.Row5Col5User = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "Row5Col5User", localFunction));
                    this.Row5Col6User = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "Row5Col6User", localFunction));
                    this.Row5Col7User = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "Row5Col7User", localFunction));
                    this.Row5Col8User = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "Row5Col8User", localFunction));
                    this.Row5Col9User = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "Row5Col9User", localFunction));
                    this.Row5Col10User = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "Row5Col10User", localFunction));

                    this.Row6Col1User = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "Row6Col1User", localFunction));
                    this.Row6Col2User = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "Row6Col2User", localFunction));
                    this.Row6Col3User = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "Row6Col3User", localFunction));
                    this.Row6Col4User = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "Row6Col4User", localFunction));
                    this.Row6Col5User = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "Row6Col5User", localFunction));
                    this.Row6Col6User = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "Row6Col6User", localFunction));
                    this.Row6Col7User = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "Row6Col7User", localFunction));
                    this.Row6Col8User = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "Row6Col8User", localFunction));
                    this.Row6Col9User = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "Row6Col9User", localFunction));
                    this.Row6Col10User = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "Row6Col10User", localFunction));

                    this.Row7Col1User = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "Row7Col1User", localFunction));
                    this.Row7Col2User = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "Row7Col2User", localFunction));
                    this.Row7Col3User = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "Row7Col3User", localFunction));
                    this.Row7Col4User = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "Row7Col4User", localFunction));
                    this.Row7Col5User = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "Row7Col5User", localFunction));
                    this.Row7Col6User = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "Row7Col6User", localFunction));
                    this.Row7Col7User = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "Row7Col7User", localFunction));
                    this.Row7Col8User = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "Row7Col8User", localFunction));
                    this.Row7Col9User = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "Row7Col9User", localFunction));
                    this.Row7Col10User = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "Row7Col10User", localFunction));

                    this.Row8Col1User = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "Row8Col1User", localFunction));
                    this.Row8Col2User = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "Row8Col2User", localFunction));
                    this.Row8Col3User = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "Row8Col3User", localFunction));
                    this.Row8Col4User = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "Row8Col4User", localFunction));
                    this.Row8Col5User = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "Row8Col5User", localFunction));
                    this.Row8Col6User = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "Row8Col6User", localFunction));
                    this.Row8Col7User = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "Row8Col7User", localFunction));
                    this.Row8Col8User = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "Row8Col8User", localFunction));
                    this.Row8Col9User = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "Row8Col9User", localFunction));
                    this.Row8Col10User = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "Row8Col10User", localFunction));

                    this.Row9Col1User = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "Row9Col1User", localFunction));
                    this.Row9Col2User = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "Row9Col2User", localFunction));
                    this.Row9Col3User = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "Row9Col3User", localFunction));
                    this.Row9Col4User = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "Row9Col4User", localFunction));
                    this.Row9Col5User = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "Row9Col5User", localFunction));
                    this.Row9Col6User = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "Row9Col6User", localFunction));
                    this.Row9Col7User = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "Row9Col7User", localFunction));
                    this.Row9Col8User = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "Row9Col8User", localFunction));
                    this.Row9Col9User = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "Row9Col9User", localFunction));
                    this.Row9Col10User = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "Row9Col10User", localFunction));

                    this.Row10Col1User = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "Row10Col1User", localFunction));
                    this.Row10Col2User = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "Row10Col2User", localFunction));
                    this.Row10Col3User = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "Row10Col3User", localFunction));
                    this.Row10Col4User = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "Row10Col4User", localFunction));
                    this.Row10Col5User = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "Row10Col5User", localFunction));
                    this.Row10Col6User = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "Row10Col6User", localFunction));
                    this.Row10Col7User = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "Row10Col7User", localFunction));
                    this.Row10Col8User = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "Row10Col8User", localFunction));
                    this.Row10Col9User = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "Row10Col9User", localFunction));
                    this.Row10Col10User = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "Row10Col10User", localFunction));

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
                CMM.Data.UpdateField(SuperBowlSquareSheetSetup.MasterTableID, fieldName, this.SuperBowlSquareSheetSetupID, fieldValue);
            }
            public static void Update(int superBowlSquareSheetSetupID, string fieldName, object fieldValue, bool trackChanges = false)
            {
                SuperBowlSquareSheetSetup record = new SuperBowlSquareSheetSetup(superBowlSquareSheetSetupID);
                record.Update(fieldName, fieldValue, trackChanges);
            }
            public string Add()
            {
                DatabaseConnect data = new DatabaseConnect();

                try
                {
                    data.StoredProcedure = "SuperBowlSquares_Process";
                    data.AddParam("@Type", "superbowl-squares-sheet-setup-add");
                    data.AddParam("@SuperBowlSquareID", this.SuperBowlSquareID);
                    data.AddParam("@SheetName", this.SheetName);
                    data.AddParam("@UserName", Functions.CurrentUser());
                    this.SuperBowlSquareSheetSetupID = data.NewID(true);
                }
                catch (Exception ex)
                {
                    return CMM.JSON.jsonWrite(false, "There was a problem: " + ex.Message);
                }
                finally
                {
                    data.Dispose();
                }

                if (this.SuperBowlSquareSheetSetupID > 0)
                {
                    return CMM.JSON.jsonWrite(true, this.SuperBowlSquareSheetSetupID.ToString());

                }
                else
                {
                    return CMM.JSON.jsonWrite(false, "There was a problem");
                }
            }

            public string AddForm()
            {
                CMM.CriticalMassMediaApp cmmApp = new CMM.CriticalMassMediaApp(SuperBowlSquare.CriticalMassMediaAdminAppID);
                cmmApp.LoadHelpList();

                if (string.IsNullOrEmpty(this.SheetName))
                {
                    return CMM.JSON.jsonWrite(false, cmmApp.GetHelpText(2936));
                }


                return this.Add();
            }
            public string Remove()
            {
                this.Update("DateRemoved", "getdate()");
                this.Update("RemovedBy", Functions.CurrentUser());
                return CMM.JSON.jsonWrite(true, this.SuperBowlSquareSheetSetupID.ToString());
            }
            public static string Remove(int superBowlSquareSheetSetupID)
            {
                SuperBowlSquareSheetSetup record = new SuperBowlSquareSheetSetup(superBowlSquareSheetSetupID);
                return record.Remove();
            }
            /*************************************************************************/

            public static string ClaimSquare(int superBowlSquareSheetSetupID, int rowNumber, int colNumber, int userID)
            {
                SuperBowlSquare.SuperBowlSquareSheetSetup sheet = new SuperBowlSquareSheetSetup(superBowlSquareSheetSetupID);

                string fieldName = "Row" + rowNumber + "Col" + colNumber + "User";
                string fieldData = sheet.GetFieldValue(fieldName);

                //if it's already claimed
                int cellUserID = Functions.cmm_cint(fieldData);
                if (cellUserID > 0)
                {
                    return CMM.JSON.jsonWrite(false, "Oops! Looks like someone beat you to it");
                }

                sheet.Update(fieldName, userID);

                
                return CMM.JSON.jsonWrite(true, "success");
            }

            public static SuperBowlSquareSheetSetup[] List(int superBowlSquareID)
            {
                DatabaseConnect data = new DatabaseConnect();
                DataTable dt = null;
                SuperBowlSquareSheetSetup[] list = null;
                int counter = 0;
                string localFunction = "SuperBowlSquare.List()";

                try
                {
                    data.StoredProcedure = "SuperBowlSquares_Process";
                    data.AddParam("@Type", "superbowl-squares-sheet-setup-list");
                    data.AddParam("@SuperBowlSquareID", superBowlSquareID);
                    dt = data.GetData(true, localFunction);
                    list = new SuperBowlSquareSheetSetup[dt.Rows.Count];

                    foreach (DataRow row in dt.Rows)
                    {
                        list[counter] = new SuperBowlSquareSheetSetup();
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

            public static SuperBowlSquareSheetSetup[] ListBasedOnEmployeeStatus(SuperBowlSquareSheetSetup[] sheetList, Personnel personnel)
            {

                if (personnel.SuperBowlSquareAdminAccess)
                {
                    return sheetList;
                }

                //otherwise
               // sheetList = Array.FindAll(sheetList, x => x.CMMOnly == personnel.CMMEmployee);
                return sheetList;
            }


            public static string AutoPick(int superBowlSquareSheetSetupID, string personnelStringList, int numEntriesPer )
            {

                SuperBowlSquare.SuperBowlSquareSheetSetup sheet = new SuperBowlSquareSheetSetup(superBowlSquareSheetSetupID);

                string[] personnelArray = Functions.Split(personnelStringList);
                int numUsers = 0;
                for (int counter = 0; counter < personnelArray.Length; counter++)
                {
                    int personnelID = Functions.cmm_cint(personnelArray[counter]);
                    if (personnelID > 0)
                    {
                        numUsers++;
                    }
                }

                if (numUsers == 0)
                {
                    return CMM.JSON.jsonWrite(false, "No Valid Users Selected");
                }

                if (numEntriesPer == 0)
                {
                    return CMM.JSON.jsonWrite(false, "No # Of Entries Entered");
                }

                int totalEntries = numUsers * numEntriesPer;
                if (totalEntries > 100)
                {
                    return CMM.JSON.jsonWrite(false, "Total AutoPicks would be " + totalEntries + ".  That's more than the 100");
                }

                SortBlock[] userSortBlockList = new SortBlock[totalEntries];
                for (int counter = 0; counter < userSortBlockList.Length; counter++)
                {
                    userSortBlockList[counter] = new SortBlock();                                       
                }

                int userBlockCounter = -1;
                for (int userCounter = 0; userCounter < personnelArray.Length; userCounter++)
                {
                    int personnelID = Functions.cmm_cint(personnelArray[userCounter]);
                    if (personnelID > 0)
                    {
                        for (int entryCounter = 0; entryCounter < numEntriesPer; entryCounter++)
                        {
                            int seedNumber = (userCounter + 1) * (entryCounter + 1);

                            userBlockCounter++;
                            int randomNumber = Functions.RandomNumber(1000000, seedNumber);

                            userSortBlockList[userBlockCounter].RandomNumber = randomNumber;
                            userSortBlockList[userBlockCounter].RecordName = personnelID.ToString();
                        }                   
                    }
                   
                }
                Array.Sort(userSortBlockList, delegate (SortBlock x, SortBlock y) { return x.RandomNumber.CompareTo(y.RandomNumber); });


                int numEntries = sheet.TotalEntries();
                int remainingEntries = 100 - numEntries;

                //now create the row columns
                SortBlock[] squareBlockList = new SortBlock[remainingEntries];
                for (int counter = 0; counter < squareBlockList.Length; counter++)
                {
                    squareBlockList[counter] = new SortBlock();
                }

                int squreBlockCounter = -1;
                for (int rowCounter = 1; rowCounter <= 10; rowCounter++)
                {
                    for (int colCounter = 1; colCounter <= 10; colCounter++)
                    {
                        string fieldName = "Row" + rowCounter + "Col" + colCounter + "User";

                        string fieldData = sheet.GetFieldValue(fieldName);

                        //if it's already claimed
                        int cellUserID = Functions.cmm_cint(fieldData);
                        if (cellUserID == 0)
                        {
                            int seedNumber = (rowCounter + 1) * (colCounter + 1);

                            squreBlockCounter++;
                            int randomNumber = Functions.RandomNumber(1000000, seedNumber);

                            squareBlockList[squreBlockCounter].RandomNumber = randomNumber;
                            squareBlockList[squreBlockCounter].RecordName = fieldName;

                        }
                       

                    }
                }
                Array.Sort(squareBlockList, delegate (SortBlock x, SortBlock y) { return x.RandomNumber.CompareTo(y.RandomNumber); });


                if (squareBlockList.Length < userSortBlockList.Length)
                {
                    return CMM.JSON.jsonWrite(false, "There are more Entries than Squares");
                }

                for (int userCounter = 0; userCounter < userSortBlockList.Length; userCounter++)
                {
                    int personnelID = Functions.cmm_cint(userSortBlockList[userCounter].RecordName);
                    string squareField = Functions.cmm_cstr(squareBlockList[userCounter].RecordName);

                    sheet.Update(squareField, personnelID);
                }
                return CMM.JSON.jsonWrite(true, "success");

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
                    fieldID = AdminField.GetFieldID(SuperBowlSquare.SuperBowlSquareSheetSetup.MasterTableID, fieldName, this.FieldDataRendering.AdminFieldList);
                }

                //***************************************************************
                // Let's render the data and return
                //***************************************************************
                string renderedValue = RenderField(fieldID);

                return renderedValue;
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
                string renderedValue = CMM.AdminField.GetRenderFieldValueDION(this, this.FieldDataRendering, this.SuperBowlSquareSheetSetupID, fieldID);

                //***************************************************************
                // Return the value
                //***************************************************************
                return renderedValue;
            }


            #endregion
            //***************************************************************
            //***************************************************************
            public string GetFieldValue(string fieldName)
            {
                string fieldValue = "";


                FieldInfo field = typeof(SuperBowlSquareSheetSetup).GetField(fieldName);
                fieldValue = Functions.cmm_cstr(field.GetValue(this));

                return Functions.cmm_cstr(fieldValue);


            }

            public string GetRowHeader(int rowNumber)
            {
                string rowHeader = "N/A";

                switch (rowNumber)
                {
                    case 1:
                        if (this.Row1Number > -1)
                        {
                            return this.Row1Number.ToString();
                        }
                        break;
                    case 2:
                        if (this.Row2Number > -1)
                        {
                            return this.Row2Number.ToString();
                        }
                        break;
                    case 3:
                        if (this.Row3Number > -1)
                        {
                            return this.Row3Number.ToString();
                        }
                        break;
                    case 4:
                        if (this.Row4Number > -1)
                        {
                            return this.Row4Number.ToString();
                        }
                        break;
                    case 5:
                        if (this.Row1Number > -1)
                        {
                            return this.Row5Number.ToString();
                        }
                        break;
                    case 6:
                        if (this.Row6Number > -1)
                        {
                            return this.Row6Number.ToString();
                        }
                        break;
                    case 7:
                        if (this.Row7Number > -1)
                        {
                            return this.Row7Number.ToString();
                        }
                        break;
                    case 8:
                        if (this.Row8Number > -1)
                        {
                            return this.Row8Number.ToString();
                        }
                        break;
                    case 9:
                        if (this.Row9Number > -1)
                        {
                            return this.Row9Number.ToString();
                        }
                        break;
                    case 10:
                        if (this.Row10Number > -1)
                        {
                            return this.Row10Number.ToString();
                        }
                        break;                    
                }

                return rowHeader;
            }
            public string GetColumnHeader(int columNumber)
            {
                string columnHeader = "N/A";

                switch (columNumber)
                {
                    case 1:
                        if (this.Col1Number > -1)
                        {
                            return this.Col1Number.ToString();
                        }
                        break;
                    case 2:
                        if (this.Col2Number > -1)
                        {
                            return this.Col2Number.ToString();
                        }
                        break;
                    case 3:
                        if (this.Col3Number > -1)
                        {
                            return this.Col3Number.ToString();
                        }
                        break;
                    case 4:
                        if (this.Col4Number > -1)
                        {
                            return this.Col4Number.ToString();
                        }
                        break;
                    case 5:
                        if (this.Col5Number > -1)
                        {
                            return this.Col5Number.ToString();
                        }
                        break;
                    case 6:
                        if (this.Col6Number > -1)
                        {
                            return this.Col6Number.ToString();
                        }
                        break;
                    case 7:
                        if (this.Col7Number > -1)
                        {
                            return this.Col7Number.ToString();
                        }
                        break;
                    case 8:
                        if (this.Col8Number > -1)
                        {
                            return this.Col8Number.ToString();
                        }
                        break;
                    case 9:
                        if (this.Col9Number > -1)
                        {
                            return this.Col9Number.ToString();
                        }
                        break;
                    case 10:
                        if (this.Col10Number > -1)
                        {
                            return this.Col10Number.ToString();
                        }
                        break;
                }

                return columnHeader;
            }
            public static string ConvertTeamName2ForDisplay(string team2Name)
            {
                string newName = "";

                for (int counter = 0; counter < team2Name.Length; counter++)
                {
                    string chr = team2Name[counter].ToString();

                    if (!string.IsNullOrEmpty(newName))
                    {
                        newName += "<br>";
                    }
                    newName += chr;
                }

                return newName;
            }


            public int TotalEntries()
            {
                int totalEntries = 0;

                for (int rowCounter =1; rowCounter <=10; rowCounter++)
                {
                    for (int colCounter = 1; colCounter <=10; colCounter++)
                    {
                        string fieldName = "Row" + rowCounter + "Col" + colCounter + "User";
                        string fieldData = this.GetFieldValue(fieldName);

                        //if it's already claimed
                        int cellUserID = Functions.cmm_cint(fieldData);
                        if (cellUserID > 0)
                        {
                            totalEntries++;
                        }
                    }
                }
                return totalEntries;
            }

            public static void RemoveSquare(int superBowlSquareSheetSetupID, int rowNumber, int columnNumber)
            {
                CMM.SuperBowlSquare.SuperBowlSquareSheetSetup superBowlSquareSheetSetup = new SuperBowlSquareSheetSetup(superBowlSquareSheetSetupID);
                string fieldName = "Row" + rowNumber + "Col" + columnNumber + "User";
                superBowlSquareSheetSetup.Update(fieldName, "0");
            }
            public static string GetUserName(int superBowlSquareSheetSetupID, int rowNumber, int columnNumber)
            {
                CMM.SuperBowlSquare.SuperBowlSquareSheetSetup superBowlSquareSheetSetup = new SuperBowlSquareSheetSetup(superBowlSquareSheetSetupID);
                return superBowlSquareSheetSetup.GetUserName(rowNumber, columnNumber);
            }

            public string GetUserName(int rowNumber, int columnNumber)
            {
                string fieldName = "Row" + rowNumber + "Col" + columnNumber + "User";
                string fieldData = this.GetFieldValue(fieldName);

                string personnelName = "N/A";

                int cellUserID = Functions.cmm_cint(fieldData);
                if (cellUserID > 0)
                {
                    CMM.Personnel personnel = new Personnel(cellUserID);
                    personnelName = personnel.Name;
                }

                return personnelName;
            }

            public string ShowSquareOption(CMM.SuperBowlSquare.SuperBowlSquareSheetSetup sheet, int rowNumber, int columnNumber, bool viewOnly, int userID)
            {

                string writeSquareOption = "";

                string fieldName = "Row" + rowNumber + "Col"+ columnNumber + "User";
                string fieldData = this.GetFieldValue(fieldName);

                //if it's already claimed
                int cellUserID = Functions.cmm_cint(fieldData);
                if (cellUserID > 0)
                {
                    CMM.Personnel personnel = new Personnel(cellUserID);
                    writeSquareOption = personnel.Name;
                    return writeSquareOption;
                }

                //otherwise it can be claimed.

                if (viewOnly)
                {
                    writeSquareOption = "";
                }
                else
                {
                    bool allowToClaim = AllowToClaim(sheet, userID);
                    if (allowToClaim)
                    {
                        writeSquareOption = "<span class='pointer' onClick=\"superBowlSquaresClaimSquare('prompt'," + this.SuperBowlSquareSheetSetupID + ", " + rowNumber + ", " + columnNumber + ", " + userID + ")\">Claim</span>";
                    }
                    else
                    {
                        writeSquareOption = "";
                    }
                }
                return writeSquareOption;
            }

            public bool IsSquareAWinner(CMM.SuperBowlSquare superBowlSquare, int rowNumber, int columnNumber)
            {
                bool isWinner = false;

                int team1Score = -1;
                int team2Score = -1;
                for (int quarterCounter = 1; quarterCounter <=5; quarterCounter++)
                {
                    switch (quarterCounter)
                    {
                        case 1:
                            team1Score = superBowlSquare.Q1Team1Score;
                            team2Score = superBowlSquare.Q1Team2Score;
                            break;
                        case 2:
                            team1Score = superBowlSquare.Q2Team1Score;
                            team2Score = superBowlSquare.Q2Team2Score;
                            break;
                        case 3:
                            team1Score = superBowlSquare.Q3Team1Score;
                            team2Score = superBowlSquare.Q3Team2Score;
                            break;
                        case 4:
                            team1Score = superBowlSquare.Q4Team1Score;
                            team2Score = superBowlSquare.Q4Team2Score;
                            break;
                        case 5:
                            team1Score = superBowlSquare.FinalTeam1Score;
                            team2Score = superBowlSquare.FinalTeam2Score;
                            break;
                    }

                    //if we have scores
                    if ((team1Score >=0) && (team2Score >=0))
                    {
                        int team1RightScore = Functions.cmm_cint(Functions.cmm_right(team1Score.ToString(), 1));
                        int team2RightScore = Functions.cmm_cint(Functions.cmm_right(team2Score.ToString(), 1));

                        //column - team 1
                        string columnHeaderField = "Col" + columnNumber + "Number";
                        int columnHeaderValue = Functions.cmm_cint(this.GetFieldValue(columnHeaderField));

                        //column - team2
                        string rowHeaderField = "Row" + rowNumber + "Number";
                        int rowHeaderValue = Functions.cmm_cint(this.GetFieldValue(rowHeaderField));

                        if ((team1RightScore == columnHeaderValue) && (team2RightScore == rowHeaderValue))
                        {
                            isWinner = true;
                            break;
                        }
                    }
                }


                return isWinner;
            }

            public int NumEntriesBySheet(int userID)
            {
                int numEntries = 0;

                CMM.SuperBowlSquare.SuperBowlSquareSheetSetup[] sheetList = CMM.SuperBowlSquare.SuperBowlSquareSheetSetup.List(this.SuperBowlSquareID);

                for (int sheetCounter = 0;  sheetCounter < sheetList.Length; sheetCounter++)
                {
                    CMM.SuperBowlSquare.SuperBowlSquareSheetSetup currentSheet = sheetList[sheetCounter];

                    for (int rowCounter = 1; rowCounter <= 10; rowCounter++)
                    {
                        for (int colCounter = 1; colCounter <= 10; colCounter++)
                        {
                            string fieldName = "Row" + rowCounter + "Col" + colCounter + "User";
                            string fieldData = currentSheet.GetFieldValue(fieldName);
                            int cellUserID = Functions.cmm_cint(fieldData);

                            if ((userID > 0) && (userID == cellUserID))
                            {
                                numEntries++;
                            }

                        }
                    }
                }

                
                return numEntries;
            }
            public static bool AllowToClaim(CMM.SuperBowlSquare.SuperBowlSquareSheetSetup sheet, int userID)
            {
                bool allowToClaim = true;

               int sheetEntries = sheet.NumEntriesBySheet(userID);
                    
                    if (sheetEntries >= sheet.MaxEntries)
                    {
                        allowToClaim = false;
                    }
                

                return allowToClaim;
            }
            public string ShowSquareClass(CMM.SuperBowlSquare superBowlSquare, int rowNumber, int columnNumber, bool viewOnly, int userID)
            {

                string squareClass = "superbowl-available";

                string fieldName = "Row" + rowNumber + "Col" + columnNumber + "User";
                string fieldData = this.GetFieldValue(fieldName);

                int cellUserID = Functions.cmm_cint(fieldData);

                if ((userID > 0) && (userID == cellUserID))
                {
                    squareClass = " superbowl-user-picked";
                }
                else
                {
                    if (cellUserID > 0)
                    {
                        squareClass = " superbowl-nonuser-picked";
                    }
                }

                //check if winner
                bool isWinner = this.IsSquareAWinner(superBowlSquare, rowNumber, columnNumber);
                if (isWinner)
                {
                    squareClass = " superbowl-winner";
                }


                return squareClass;
            }

            public static void DrawNumbers(int superBowlSquareSheetSetupID)
            {
                CMM.SuperBowlSquare.SuperBowlSquareSheetSetup sheet = new SuperBowlSquareSheetSetup(superBowlSquareSheetSetupID);

                //reset 
                #region
                sheet.Row1Number = -1;
                sheet.Row2Number = -1;
                sheet.Row3Number = -1;
                sheet.Row4Number = -1;
                sheet.Row5Number = -1;
                sheet.Row6Number = -1;
                sheet.Row7Number = -1;
                sheet.Row8Number = -1;
                sheet.Row9Number = -1;
                sheet.Row10Number = -1;

                sheet.Col1Number = -1;
                sheet.Col2Number = -1;
                sheet.Col3Number = -1;
                sheet.Col4Number = -1;
                sheet.Col5Number = -1;
                sheet.Col6Number = -1;
                sheet.Col7Number = -1;
                sheet.Col8Number = -1;
                sheet.Col9Number = -1;
                sheet.Col10Number = -1;

                #endregion


                //let's do rows first
                RandomNumberSquare[] squareList = new RandomNumberSquare[10];
                squareList = RandomNumberSquare.Initialize(squareList);

                for (int rowCounter = 0; rowCounter < 10; rowCounter++)
                {
                    bool foundRecord = false;
                    int numTries = 0;
                    int randomNumber = -1;
                    while ((!foundRecord) && (numTries < 500000))
                    {
                        numTries++;
                        randomNumber = Functions.RandomNumber(0, 9, rowCounter);

                        bool foundNumber = RandomNumberSquare.CheckNumber(squareList, randomNumber);

                        if (!foundNumber)
                        {
                            foundRecord = true;
                            squareList[rowCounter].NumberTaken = true;
                            squareList[rowCounter].RecordNumber = randomNumber;
                            
                        }
                    }
                }
                sheet.Update("Row1Number", squareList[0].RecordNumber);
                sheet.Update("Row2Number", squareList[1].RecordNumber);
                sheet.Update("Row3Number", squareList[2].RecordNumber);
                sheet.Update("Row4Number", squareList[3].RecordNumber);
                sheet.Update("Row5Number", squareList[4].RecordNumber);
                sheet.Update("Row6Number", squareList[5].RecordNumber);
                sheet.Update("Row7Number", squareList[6].RecordNumber);
                sheet.Update("Row8Number", squareList[7].RecordNumber);
                sheet.Update("Row9Number", squareList[8].RecordNumber);
                sheet.Update("Row10Number", squareList[9].RecordNumber);

                //now let's do columns
                squareList = RandomNumberSquare.Initialize(squareList);

                for (int columnCounter = 0; columnCounter < 10; columnCounter++)
                {
                    bool foundRecord = false;
                    int numTries = 0;
                    int randomNumber = -1;
                    while ((!foundRecord) && (numTries < 500000))
                    {
                        numTries++;
                        randomNumber = Functions.RandomNumber(0, 9, columnCounter);

                        bool foundNumber = RandomNumberSquare.CheckNumber(squareList, randomNumber);

                        if (!foundNumber)
                        {
                            foundRecord = true;
                            squareList[columnCounter].NumberTaken = true;
                            squareList[columnCounter].RecordNumber = randomNumber;

                        }
                    }
                }
                sheet.Update("Col1Number", squareList[0].RecordNumber);
                sheet.Update("Col2Number", squareList[1].RecordNumber);
                sheet.Update("Col3Number", squareList[2].RecordNumber);
                sheet.Update("Col4Number", squareList[3].RecordNumber);
                sheet.Update("Col5Number", squareList[4].RecordNumber);
                sheet.Update("Col6Number", squareList[5].RecordNumber);
                sheet.Update("Col7Number", squareList[6].RecordNumber);
                sheet.Update("Col8Number", squareList[7].RecordNumber);
                sheet.Update("Col9Number", squareList[8].RecordNumber);
                sheet.Update("Col10Number", squareList[9].RecordNumber);

            }

            public class RandomNumberSquare
            {
                public bool NumberTaken = false;
                public int RecordNumber = -1;

                public RandomNumberSquare()
                {

                }

                public static RandomNumberSquare[] Initialize(RandomNumberSquare[] randomList)
                {
                    for (int counter = 0; counter < randomList.Length; counter++)
                    {
                        randomList[counter] = new RandomNumberSquare();
                    }

                    return randomList;
                }

                public static bool CheckNumber(RandomNumberSquare[] randomList, int findNumber)
                {
                    bool foundRecord = false;

                    for (int counter = 0; counter < randomList.Length; counter++)
                    {
                        RandomNumberSquare randomNumberSquare = randomList[counter];

                        if (randomNumberSquare.RecordNumber == findNumber)
                        {
                            foundRecord = true;
                            break;
                        }
                    }

                    return foundRecord;
                }

            }

            public class SortBlock
            {
                public string RecordName = "";
                public int RandomNumber = 0;

                public SortBlock()
                {

                }
            }


            public static void TempField()
            {
                DatabaseConnect data = new DatabaseConnect();

                for (int rowCounter = 1; rowCounter<=10; rowCounter++)
                {
                    for (int colCounter = 1; colCounter <= 10; colCounter++)
                    {
                        string fieldName = "Row" + rowCounter + "Col" + colCounter + "User";
                        string sql = "INSERT INTO AdminTableField  (FieldName, TableID, AddedBy)  VALUES('" + fieldName + "', 557, 'Dion')";
                        data.SQL = sql;
                        data.Execute();
                    }
                }
                

            }
        }
        public class Connect
        {
            /*******************************************************************************************************/
            public static bool Access(Personnel personnel)
            {
                //let's check if the app is turned off
                #region
                CMM.CriticalMassMediaApp cmmApp = new CriticalMassMediaApp(SuperBowlSquare.CriticalMassMediaAppID);
                if (cmmApp.TurnOffApplication)
                {
                    return false;
                }
                #endregion

                if (!personnel.CMMEmployee)
                {
                 //   return false;

                }
                return true;
            }
            /*******************************************************************************************************/

            public static bool AdminAccess(Personnel personnel)
            {
                //let's check if the app is turned off
                #region
                CMM.CriticalMassMediaApp cmmApp = new CriticalMassMediaApp(SuperBowlSquare.CriticalMassMediaAppID);
                if (cmmApp.TurnOffApplication)
                {
                    return false;
                }
                #endregion


                if (personnel.SuperBowlSquareAdminAccess)
                {
                    return true;
                }
                return false;
            }
            /*******************************************************************************************************/


        }
    }
}
