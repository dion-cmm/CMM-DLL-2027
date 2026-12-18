using System;
using System.Data;
using System.IO;

using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Wordprocessing;
using DocumentFormat.OpenXml;
namespace CMM
{
    public class OMTSubmission
    {
        
        /*************************************************************************/
        public const int CriticalMassMediaAppID = 36;
        /*************************************************************************/

        /*************************************************************************/
        public const int MasterTableID = 325;
        /*************************************************************************/

        /*************************************************************************/
        public int OMTSubmissionID = 0;
        public int PersonnelID = 0;
        public int ProjectID = 0;
        public int StationID = 0;
        public string Name = "";
        public string Email = "";
        public string ProgramDirector = "";
        public string EVPPName = "";
        public string BrandManager = "";
        public string MarketSVP = "";
        public string AdditionalContactPeople = "";
        public bool SkipForm = false;
        public string KickOffCallDateTimes = "";
        public string AnythingNew = "";
        public string AnythingDifferent = "";
        public string StationArchitecture = "";
        public string ArchitectureFileName = "";
        public string StationSort = "";
        public string ProjectGoals = "";
        public string Notes = "";
        public string ScreenChanges = "";
        public bool MontageUpdate = false;
        public string MontageChanges = "";
        public string DateAdded = "";
        public string DateSubmitted = "";
        public string ScreenReviewApprovalType = "";
        public bool TakingCustomProgramming = false;    //djr 8.21.19
        public string TakingCustomProgrammingNotes = ""; //djr 8.21.19

        public string FormatCenterContact = ""; //3.19.22
        public string SpecificOMTDataDate = ""; //3.19.22

        public bool SpecialityProgamming = false; //3.19.22
        public string SpecialityProgammingNotes = ""; //3.19.22

        public bool AnticipateArchChanges = false; //8.23.23
        public string AnticipateArchChangesDetails = "";

        public string CurrentCategoryCodes = ""; //5.10.24

       //delete 12.2.24 public string TopTestingSong = ""; //1.10.24

        /*************************************************************************/

        /*************************************************************************/
        public OMTSubmission()
        {

        }
        public OMTSubmission(int omtSubmissionID)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            string localFunction = "OMTSubmission()";
            try
            {

                data.StoredProcedure = "OMTSubmission_Process";
                data.AddParam("@Type", "omt-submission-information");
                data.AddParam("@omtSubmissionID", omtSubmissionID);
                dt = data.GetData(true, localFunction);

                foreach (DataRow row in dt.Rows)
                {
                    this.LoadRecord(row, localFunction);
                    break;
                }
            }
            catch (Exception ex)
            {

                Log log = new Log("TalentGPS", Functions.WebsiteRootLocation());
                log.AddNote("OMTSubmissionID", OMTSubmissionID);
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
        public static OMTSubmission FindRecordByProjectID(int projectID)
        {
            OMTSubmission omtSubmission = new OMTSubmission();

            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            string localFunction = "OMTSubmission.FindRecordByProjectID()";
            try
            {

                data.StoredProcedure = "OMTSubmission_Process";
                data.AddParam("@Type", "omt-submission-information-by-projectid");
                data.AddParam("@ProjectID", projectID);
                dt = data.GetData(true, localFunction);

                foreach (DataRow row in dt.Rows)
                {
                    omtSubmission.LoadRecord(row, localFunction);
                    break;
                }
            }
            catch (Exception ex)
            {

                Log log = new Log(localFunction, Functions.WebsiteRootLocation());
                log.AddNote("ProjectID", projectID);
                log.AddNote("Error", ex.Message);
                log.sendEmail = true;
                log.ErrorLog();

            }
            finally
            {
                dt.Dispose();
                data.Dispose();
            }

            return omtSubmission;
        }
        public void LoadRecord(DataRow row, string function)
        {
            try
            {
                this.OMTSubmissionID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "OMTSubmissionID", function));
                this.PersonnelID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "PersonnelID", function));
                this.ProjectID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "ProjectID", function));
                this.Name = DatabaseConnect.DataRowField(row, "Name", function);
                this.Email = DatabaseConnect.DataRowField(row, "Email", function);
                this.ProgramDirector = DatabaseConnect.DataRowField(row, "ProgramDirector", function);
                this.EVPPName = DatabaseConnect.DataRowField(row, "EVPPName", function);
                this.BrandManager = DatabaseConnect.DataRowField(row, "BrandManager", function);
                this.MarketSVP = DatabaseConnect.DataRowField(row, "MarketSVP", function);
                this.AdditionalContactPeople = DatabaseConnect.DataRowField(row, "AdditionalContactPeople", function);
                this.SkipForm = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "AdditionalContactPeople", function));
                this.KickOffCallDateTimes = DatabaseConnect.DataRowField(row, "KickOffCallDateTimes", function);
                this.AnythingNew = DatabaseConnect.DataRowField(row, "AnythingNew", function);
                this.AnythingDifferent = DatabaseConnect.DataRowField(row, "AnythingDifferent", function);
                this.StationArchitecture = DatabaseConnect.DataRowField(row, "StationArchitecture", function);
                this.ArchitectureFileName = DatabaseConnect.DataRowField(row, "ArchitectureFileName", function);
                this.StationSort = DatabaseConnect.DataRowField(row, "StationSort", function);
                this.ProjectGoals = DatabaseConnect.DataRowField(row, "ProjectGoals", function);
                this.Notes = DatabaseConnect.DataRowField(row, "Notes", function);
                this.ScreenChanges = DatabaseConnect.DataRowField(row, "ScreenChanges", function);
                this.MontageUpdate = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "MontageUpdate", function));
                this.MontageChanges = DatabaseConnect.DataRowField(row, "MontageChanges", function);
                this.DateAdded = DatabaseConnect.DataRowField(row, "DateAdded", function);
                this.DateSubmitted = DatabaseConnect.DataRowField(row, "DateSubmitted", function);
                this.ScreenReviewApprovalType = DatabaseConnect.DataRowField(row, "ScreenReviewApprovalType", function);
                this.TakingCustomProgramming = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "TakingCustomProgramming", function));
                this.TakingCustomProgrammingNotes = DatabaseConnect.DataRowField(row, "TakingCustomProgrammingNotes", function);
                this.FormatCenterContact = DatabaseConnect.DataRowField(row, "FormatCenterContact", function);
                this.SpecificOMTDataDate = DatabaseConnect.DataRowField(row, "SpecificOMTDataDate", function);
                this.SpecialityProgamming = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "SpecialityProgamming", function));
                this.SpecialityProgammingNotes = DatabaseConnect.DataRowField(row, "SpecialityProgammingNotes", function);

                this.AnticipateArchChanges = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "AnticipateArchChanges", function));

              //dion_Delete this.TopTestingSong = DatabaseConnect.DataRowField(row, "TopTestingSong", function);
                this.CurrentCategoryCodes = DatabaseConnect.DataRowField(row, "CurrentCategoryCodes", function);

            }
            catch (Exception ex)
            {
                Log log = new Log(function, Functions.WebsiteRootLocation());
                log.AddNote("Error", ex.Message);
                log.sendEmail = true;
                log.ErrorLog();

            }
        }
        /*************************************************************************/

        /*************************************************************************/
        public void Add()
        {
            DatabaseConnect data = new DatabaseConnect();
            string localFunction = "OMTSubmission.Add()";
            
            try
            {

                data.StoredProcedure = "OMTSubmission_Process";
                data.AddParam("@Type", "omt-submission-add");
                data.AddParam("@ProjectID", this.ProjectID);
                this.OMTSubmissionID = data.NewID(true);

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
        public void Update(string fieldName, object fieldValue)
        {
            CMM.Data.UpdateField(CMM.OMTSubmission.MasterTableID, fieldName, this.OMTSubmissionID, fieldValue);
        }
        public static void Update(int omtSubmissionID, string fieldName, object fieldValue, bool trackChanges = false)
        {
            OMTSubmission omtSubmission = new OMTSubmission(omtSubmissionID);
            omtSubmission.Update(fieldName, fieldValue);
        }
        public static void Remove(int projectID)
        {
            DatabaseConnect data = new DatabaseConnect();
            string localFunction = "OMTSubmission.Add()";

            try
            {

                data.StoredProcedure = "OMTSubmission_Process";
                data.AddParam("@Type", "omt-submissions-remove");
                data.AddParam("@ProjectID", projectID);
                data.AddParam("@UserName", Functions.CurrentUser());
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

        /*************************************************************************/
        public static string UpdateInformation()
        {
            //load the app and the help messages
            CMM.CriticalMassMediaApp cmmApp = new CriticalMassMediaApp(OMTSubmission.CriticalMassMediaAppID);
            cmmApp.LoadHelpList();

            //get some basic form information
            int omtSubmissionID = Functions.FormDataNumber("OMTSubmissionID");
            int stepNumber = Functions.FormDataNumber("StepNumber");

            //load the record if it exists
            OMTSubmission omtSubmission = new OMTSubmission(omtSubmissionID);

            switch (stepNumber)
            {
                case 1: //initial
                    #region
                    string name = Functions.FormData("Name");
                    string email = Functions.FormData("Email");
                    int projectID = Functions.FormDataNumber("ProjectID");
                    int personnelID = Functions.FormDataNumber("PersonnelID");

                    //validate
                    #region
                    if (string.IsNullOrEmpty(name))
                    {
                        return CMM.JSON.jsonWrite(false, cmmApp.GetHelpText(2425));
                    }

                    if (string.IsNullOrEmpty(email))
                    {
                        return CMM.JSON.jsonWrite(false, cmmApp.GetHelpText(2426));
                    }

                    if (projectID == 0)
                    {
                        return CMM.JSON.jsonWrite(false, cmmApp.GetHelpText(2427));
                    }
                    #endregion


                    //let's see if we have one already
                    if (omtSubmissionID == 0)
                    {
                       omtSubmission = FindRecordByProjectID(projectID);
                       omtSubmissionID = omtSubmission.OMTSubmissionID;
                    }

                    //if we still don't add it
                    if (omtSubmissionID == 0)
                    {
                        omtSubmission.ProjectID = projectID;
                        omtSubmission.Add();

                        Project project = new Project(projectID);
                        SalesOrder salesOrder = new SalesOrder(project.SalesOrderID);
                        Station station = new Station(salesOrder.StationID);
                        omtSubmission.Update("StationID", station.StationID);

                        string programDirector = Personnel.PersonnelJobs.StationPersonnelListByJobTitle(station.StationID, station.FormatID, station.MarketID, "Program Director");
                        omtSubmission.Update("ProgramDirector", programDirector);

                        string stationEVPP = Personnel.PersonnelJobs.StationPersonnelListByJobTitle(station.StationID, station.FormatID, station.MarketID, "EVPP");
                        omtSubmission.Update("EVPPName", stationEVPP);

                        string brandManager = Personnel.PersonnelJobs.StationPersonnelListByJobTitleMultiple(station.StationID, station.FormatID, station.MarketID, "Brand Manager");
                        omtSubmission.Update("BrandManager", brandManager);

                        string marketSVP = Personnel.PersonnelJobs.StationPersonnelListByJobTitle(station.StationID, station.FormatID, station.MarketID, "SVPP");
                        omtSubmission.Update("MarketSVP", marketSVP);

                        omtSubmission.Update("PersonnelID", personnelID);                        
                    }

                    if (omtSubmission.OMTSubmissionID == 0)
                    {
                        return CMM.JSON.jsonWrite(false, cmmApp.GetHelpText(2428));
                    }
                    else
                    {
                        omtSubmission.Update("Name", name);
                        omtSubmission.Update("Email", email);
                    }
                    break;
                #endregion
                case 2: //station info
                    #region
                    string programDirector2 = Functions.FormData("ProgramDirector");
                    string brandManager2 = Functions.FormData("BrandManager");
                    string stationEVPP2 = Functions.FormData("EVPPName");
                    string marketSVP2 = Functions.FormData("MarketSVP");
                    string formatCenterContact2 = Functions.FormData("FormatCenterContact");
                    string additionalContactPeople2 = Functions.FormData("AdditionalContactPeople");

                    //validate
                    #region
                    if (string.IsNullOrEmpty(programDirector2))
                    {
                        return CMM.JSON.jsonWrite(false, cmmApp.GetHelpText(2432));
                    }

                    if (string.IsNullOrEmpty(brandManager2))
                    {
                        return CMM.JSON.jsonWrite(false, cmmApp.GetHelpText(2434));
                    }

                    if (string.IsNullOrEmpty(stationEVPP2))
                    {
                        return CMM.JSON.jsonWrite(false, cmmApp.GetHelpText(2433));
                    }
                    if (string.IsNullOrEmpty(marketSVP2))
                    {
                        return CMM.JSON.jsonWrite(false, cmmApp.GetHelpText(2435));
                    }
                    #endregion

                    omtSubmission.Update("ProgramDirector", programDirector2);
                    omtSubmission.Update("BrandManager", brandManager2);
                    omtSubmission.Update("EVPPName", stationEVPP2);
                    omtSubmission.Update("MarketSVP", marketSVP2);
                    omtSubmission.Update("FormatCenterContact", formatCenterContact2);
                    omtSubmission.Update("AdditionalContactPeople", additionalContactPeople2);
                    break;
                #endregion
                case 3: //skip form
                    #region
                    bool skipForm = Functions.FormDataBool("SkipForm");
                    string kickOffCallDateTimes = Functions.FormData("KickOffCallDateTimes");

                    omtSubmission.Update("SkipForm", skipForm);

                    //we are done
                    if (skipForm)
                    {
                        //make sure the enter something
                        if (string.IsNullOrEmpty(kickOffCallDateTimes))
                        {
                            return CMM.JSON.jsonWrite(false, cmmApp.GetHelpText(2430));
                        }
                        omtSubmission.Update("KickOffCallDateTimes", kickOffCallDateTimes);
                        return Submit(omtSubmission.OMTSubmissionID);
                    }

                    #endregion
                    break;
                case 4: //project goals
                    #region
                    string projectGoals = Functions.FormData("ProjectGoals");
                    string specificOMTDataDate = Functions.FormData("SpecificOMTDataDate");

                    //validate
                    #region
                    if (string.IsNullOrEmpty(projectGoals))
                    {
                        return CMM.JSON.jsonWrite(false, cmmApp.GetHelpText(2429));
                    }
                    #endregion

                    omtSubmission.Update("ProjectGoals", projectGoals);
                    omtSubmission.Update("SpecificOMTDataDate", specificOMTDataDate);
                    #endregion
                    break;
                case 5: //anything new
                    #region
                    string anythingNew = Functions.FormData("AnythingNew");

                    omtSubmission.Update("AnythingNew", anythingNew);

                    #endregion
                    break;
                case 6: //custom programming
                    #region
                    bool takingCustomProgramming = Functions.FormDataBool("TakingCustomProgramming");
                    string takingCustomProgrammingNotes = Functions.FormData("TakingCustomProgrammingNotes");

                    if (!takingCustomProgramming)
                    {
                        takingCustomProgrammingNotes = "";
                    }

                    omtSubmission.Update("takingCustomProgramming", takingCustomProgramming);
                    omtSubmission.Update("TakingCustomProgrammingNotes", takingCustomProgrammingNotes);
                    #endregion
                    break;
                case 7: //speciality programming
                    #region
                    bool specialityProgamming = Functions.FormDataBool("SpecialityProgamming");
                    string specialityProgammingNotes = Functions.FormData("SpecialityProgammingNotes");

                    if (!specialityProgamming)
                    {
                        specialityProgammingNotes = "";
                    }

                    omtSubmission.Update("SpecialityProgamming", specialityProgamming);
                    omtSubmission.Update("SpecialityProgammingNotes", specialityProgammingNotes);
                    break;

                #endregion
                case 8://category codes
                    string currentCategoryCodes = Functions.FormData("CurrentCategoryCodes");
                    omtSubmission.Update("CurrentCategoryCodes", currentCategoryCodes);
                    break;
                case 9://anticipate arch AnticipateArchChanges
                    bool anticipateArchChanges = Functions.FormDataBool("AnticipateArchChanges");
                    string anticipateArchChangesDetails = Functions.FormData("AnticipateArchChangesDetails");

                    if (!anticipateArchChanges)
                    {
                        anticipateArchChangesDetails = "";
                    }

                    omtSubmission.Update("AnticipateArchChanges", anticipateArchChanges);
                    omtSubmission.Update("AnticipateArchChangesDetails", anticipateArchChangesDetails);

                    //all done submit
                    return Submit(omtSubmission.OMTSubmissionID);
                                
            }


            return CMM.JSON.jsonWrite(true, omtSubmission.OMTSubmissionID.ToString());

        }


    /*************************************************************************/
    /*************************************************************************/
    public static Project[] ProjectListByYearMonth(int year, int month)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            Project[] projectList = null;
            int rowCounter = 0;
            string localFunction = "OMTSubmission.ProjectListByYearMonth()";

            try
            {
                data.StoredProcedure = "OMTSubmission_Process";
                data.AddParam("@Type", "omt-submission-project-list-by-year-month");
                data.AddParam("@Year", year);
                data.AddParam("@Month", month);
                dt = data.GetData(true, localFunction);
                projectList = new Project[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    projectList[rowCounter] = new Project();
                    projectList[rowCounter].LoadRecord(row, localFunction);
                    projectList[rowCounter].SalesOrderInformation.LoadRecord(row, localFunction);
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


            return projectList;
        }
        public static DropDownData[] StationProjectList(Project[] projectList)
        {
           

            DropDownData[] dropDownList = new CMM.DropDownData[projectList.Length];

            for (int counter = 0; counter < projectList.Length; counter++)
            {
                Project project = projectList[counter];
                SalesOrder salesOrder = project.salesOrder;
                Station station = new Station(salesOrder.StationID);

                dropDownList[counter] = new DropDownData();
                dropDownList[counter].DropDownValue = project.ProjectID.ToString();               
                string buildSalesOrderName = station.StationName + " " +  Functions.GetMonthName(salesOrder.BudgetedMonth) + "-" + salesOrder.Year;
                dropDownList[counter].DropDownDescription = buildSalesOrderName;
            }

            return dropDownList;
        }
        public static string SendInvites(string salesOrderIDList = "", string omtSubmissionDueDate = "", string emailList = "")
        {
            if (string.IsNullOrEmpty(salesOrderIDList))
            {
                salesOrderIDList = CMM.Functions.FormData("SalesOrderID");
            }

            if (string.IsNullOrEmpty(omtSubmissionDueDate))
            {
                omtSubmissionDueDate = CMM.Functions.FormData("OMTSubmissionDueDate");
            }

            if (string.IsNullOrEmpty(emailList))
            {
                emailList = CMM.Functions.FormData("EmailList");
            }

            string[] arrayList = Functions.Split(salesOrderIDList);

            for (int counter = 0; counter < arrayList.Length; counter++)
            {
                int salesOrderID = Functions.cmm_cint(arrayList[counter]);
                SalesOrder salesOrder = new SalesOrder(salesOrderID);
                SendInvite(salesOrder, omtSubmissionDueDate, emailList);
            }

            return CMM.JSON.jsonWrite(true, "success");

        }

        public static string GetEmailList(int salesOrderID)
        {
            string emailList = "";
            CMM.SalesOrder salesOrder = new SalesOrder(salesOrderID);
            CMM.Station station = new Station(salesOrder.StationID);
           
            string[] programDirectorList = CMM.Functions.Split(Personnel.PersonnelJobs.StationPersonnelListByJobTitle(station.StationID, station.FormatID, station.MarketID, "Program Director", "id"), ";");
            string[] evppList = Functions.Split(Personnel.PersonnelJobs.StationPersonnelListByJobTitle(station.StationID, station.FormatID, station.MarketID, "EVPP", "id"), ";");
            string[] localSVPPList = Functions.Split(Personnel.PersonnelJobs.StationPersonnelListByJobTitle(station.StationID, station.FormatID, station.MarketID, "SVPP", "id"), ";");
            string[] brandManagerList = Functions.Split(Personnel.PersonnelJobs.StationPersonnelListByJobTitle(station.StationID, station.FormatID, station.MarketID, "Brand Manager", "id"), ";");

            //add the ProgramDirectors
            for (int counter = 0; counter < programDirectorList.Length; counter++)
            {
                int personnelID = CMM.Functions.cmm_cint(programDirectorList[counter]);
                if (personnelID > 0)
                {
                    Personnel personnel = new Personnel(personnelID);
                    if (!string.IsNullOrEmpty(personnel.Email))
                    {
                        if (!string.IsNullOrEmpty(emailList))
                        {
                            emailList += ";";
                        }

                        emailList += personnel.Email;
                    }
                }

            }

            //add the EVPP
            for (int counter = 0; counter < evppList.Length; counter++)
            {
                int personnelID = CMM.Functions.cmm_cint(evppList[counter]);
                if (personnelID > 0)
                {
                    Personnel personnel = new Personnel(personnelID);
                    if (!string.IsNullOrEmpty(personnel.Email))
                    {
                        if (!string.IsNullOrEmpty(emailList))
                        {
                            emailList += ";";
                        }

                        emailList += personnel.Email;
                    }
                }

            }

            //add the market SVPP
            for (int counter = 0; counter < localSVPPList.Length; counter++)
            {
                int personnelID = CMM.Functions.cmm_cint(localSVPPList[counter]);
                if (personnelID > 0)
                {
                    Personnel personnel = new Personnel(personnelID);
                    if (!string.IsNullOrEmpty(personnel.Email))
                    {
                        if (!string.IsNullOrEmpty(emailList))
                        {
                            emailList += ";";
                        }

                        emailList += personnel.Email;
                    }
                }

            }

            //add the Brand Manager
            for (int counter = 0; counter < brandManagerList.Length; counter++)
            {
                int personnelID = CMM.Functions.cmm_cint(brandManagerList[counter]);
                if (personnelID > 0)
                {
                    Personnel personnel = new Personnel(personnelID);
                    if (!string.IsNullOrEmpty(personnel.Email))
                    {
                        if (!string.IsNullOrEmpty(emailList))
                        {
                            emailList += ";";
                        }

                        emailList += personnel.Email;
                    }
                }

            }

            emailList = Functions.RemoveDuplicatesSemiColon(emailList);

            return emailList;
        }
        public static void SendInvite(SalesOrder salesOrder, string omtSubmissionDueDate, string emailList)
        {
            //get the station record
            CMM.Station station = new Station(salesOrder.StationID);

            /* initialize email*/
            CMM.Email inviteEmail = new CMM.Email(EmailProductType.CONNECT, 135);

            //get the current month name and next month name
            string monthName = Functions.GetMonthName(salesOrder.BudgetedMonth);
            string nextMonth = Functions.GetMonthName(salesOrder.BudgetedMonth);
            if (salesOrder.BudgetedMonth == 12)
            {
                nextMonth = Functions.GetMonthName(1);
            }
            else
            {
                nextMonth = Functions.GetMonthName(salesOrder.BudgetedMonth +  1);
            }

            /* replace variables in the email*/
            inviteEmail.Subject = Functions.cmm_replace(inviteEmail.Subject, "[SALESORDER]", salesOrder.SalesOrderName);
            inviteEmail.Subject = Functions.cmm_replace(inviteEmail.Subject, "[STATION]", station.StationName);
            inviteEmail.Subject = Functions.cmm_replace(inviteEmail.Subject, "[MONTH]", monthName);
            inviteEmail.Subject = Functions.cmm_replace(inviteEmail.Subject, "[YEAR]", salesOrder.Year.ToString());
            inviteEmail.Subject = Functions.cmm_replace(inviteEmail.Subject, "[DUE_DATE]", CMM.Functions.cmm_date(omtSubmissionDueDate));
            inviteEmail.Subject = Functions.cmm_replace(inviteEmail.Subject, "[NUMHOOKS]", salesOrder.OMTSubmissionNumProjectedHooks);
            inviteEmail.Subject = Functions.cmm_replace(inviteEmail.Subject, "[NEXTMONTH]", nextMonth);

            inviteEmail.Message = Functions.cmm_replace(inviteEmail.Message, "[SALESORDER]", salesOrder.SalesOrderName);
            inviteEmail.Message = Functions.cmm_replace(inviteEmail.Message, "[STATION]", station.StationName);
            inviteEmail.Message = Functions.cmm_replace(inviteEmail.Message, "[MONTH]", monthName);
            inviteEmail.Message = Functions.cmm_replace(inviteEmail.Message, "[YEAR]", salesOrder.Year.ToString());
            inviteEmail.Message = Functions.cmm_replace(inviteEmail.Message, "[DUE_DATE]", CMM.Functions.cmm_date(omtSubmissionDueDate));
            inviteEmail.Message = Functions.cmm_replace(inviteEmail.Message, "[NUMHOOKS]", salesOrder.OMTSubmissionNumProjectedHooks);
            inviteEmail.Message = Functions.cmm_replace(inviteEmail.Message, "[NEXTMONTH]", nextMonth);




            //setup the recievers and send the email
              inviteEmail.To = emailList;
             inviteEmail.EmailRequestID = 152;
            inviteEmail.CriticalMassMediaAppID = OMTSubmission.CriticalMassMediaAppID;
            inviteEmail.Send();


            //update the sales order
         salesOrder.Update("OMTSubmissionInviteSent", "getdate()");
          salesOrder.Update("OMTSubmissionReleaseForSubmission", "1");
            salesOrder.Update("OMTSubmissionDueDate", omtSubmissionDueDate);

        }

        public static string MarkHidden(string salesOrderIDList = "")
        {
            if (string.IsNullOrEmpty(salesOrderIDList))
            {
                salesOrderIDList = CMM.Functions.FormData("SalesOrderID");
            }
            

            string[] arrayList = Functions.Split(salesOrderIDList);

            for (int counter = 0; counter < arrayList.Length; counter++)
            {
                int salesOrderID = Functions.cmm_cint(arrayList[counter]);
                SalesOrder salesOrder = new SalesOrder(salesOrderID);
                salesOrder.Update("OMTSubmissionReleaseForSubmission", 0);                
            }

            return CMM.JSON.jsonWrite(true, "success");

        }
        public static Project[] ProjectPermissionList(Personnel personnel = null, int personnelID = 0)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            Project[] projectList = new Project[0];
            ConnectPermissions[] permissionStationList = null;
            string localFucntion = "OMTSubmission.ProjectPermissionList";

            if (personnel == null)
            {
                personnel = new Personnel(personnelID);
            }

            //get the list if it doesn't exists
            if (permissionStationList == null)
            {
                permissionStationList = ConnectPermissions.GetPermissionList(personnel.PersonnelID);
            }

            int counter = 0;
            try
            {

                data.StoredProcedure = "OMTSubmission_Process";
                data.AddParam("@Type", "omt-submissions-project-permission-list");
                dt = data.GetData(true, localFucntion);
                projectList = new Project[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    projectList[counter] = new Project();
                    projectList[counter].LoadRecord(row, localFucntion);
                    projectList[counter].LoadSalesOrder();
                    counter++;
                }
            }
            catch (Exception ex)
            {
                Log log = new Log("localFucntion", Functions.WebsiteRootLocation());
                log.AddNote("Error", ex.Message);
                log.sendEmail = true;
                log.ErrorLog();
                
            }
            finally
            {
                data.Dispose();
            }


            //now go through all the sales order and only tag the ones that have rights too
            for (int projectCounter = 0; projectCounter < projectList.Length; projectCounter++)
            {
                CMM.Project project = projectList[projectCounter];

                CMM.SalesOrder salesOrder = project.salesOrder;
                CMM.Station salesOrderStation = new CMM.Station(salesOrder.StationID);

                project.FilterRecord = false;

                if (personnel.GlobalAccess)
                {
                    project.FilterRecord = true;
                }
                else
                {
                    for (int stationCounter = 0; stationCounter < permissionStationList.Length; stationCounter++)
                    {
                        ConnectPermissions connectPermission = permissionStationList[stationCounter];
                        if (connectPermission.StationID == salesOrderStation.StationID)
                        {
                            project.FilterRecord = true;
                            break;
                        }

                        if ((salesOrderStation.FormatID > 0) && (salesOrderStation.FormatID == connectPermission.FormatID))
                        {
                            project.FilterRecord = true;
                            break;

                        }

                        if ((salesOrderStation.MarketID > 0) && (salesOrderStation.MarketID == connectPermission.MarketID))
                        {
                            project.FilterRecord = true;
                            break;

                        }

                    }
                }

            }

            projectList = Array.FindAll(projectList, x => x.FilterRecord == true);

            return projectList;
        }

        /*************************************************************************/
       
       
        public string UpdateScreenChanges()
        {
            this.Update("ScreenChanges", this.ScreenChanges);

           

            return CMM.JSON.jsonWrite(true, this.OMTSubmissionID.ToString());
        }
       
       
        public string UpdateNotes()
        {
            this.Update("Notes", this.Notes);
            this.Update("ScreenReviewApprovalType", this.ScreenReviewApprovalType);

            return Submit(this.OMTSubmissionID);
            
        }
        /*************************************************************************/

        /*************************************************************************/
        public static RunProperties WordDocumentHeader()
        {
            string fontName = GlobalSettings.GetValue(117);
            //perint out summary
            RunProperties runProperties = new RunProperties();
            //set the color
            runProperties.Color = new Color();
            runProperties.Color.Val = "#000000"; //black                                                       
            runProperties.RunFonts = new RunFonts();
            runProperties.RunFonts.Ascii = fontName;
            //set the fontsize
            runProperties.FontSize = new FontSize();
            runProperties.FontSize.Val = "20";
            //set the bold
            runProperties.Bold = new Bold();
            runProperties.Bold.Val = OnOffValue.FromBoolean(true);

            return runProperties;
        }
        public static RunProperties WordDocumentText()
        {

            string fontName = GlobalSettings.GetValue(117);
            //perint out summary
            RunProperties runProperties = new RunProperties();
            //set the color
            runProperties.Color = new Color();
            runProperties.Color.Val = "#000000"; //black                                                       
            runProperties.RunFonts = new RunFonts();
            runProperties.RunFonts.Ascii = fontName;
            //set the fontsize
            runProperties.FontSize = new FontSize();
            runProperties.FontSize.Val = "20";
            runProperties.Bold = new Bold();
            runProperties.Bold.Val = OnOffValue.FromBoolean(true);

            return runProperties;
        }
        public static Paragraph WriteWordNewParagrah(Body body)
        {
            Paragraph para = body.AppendChild(new Paragraph());
            return para;
        }
        public static void WriteWordText(Paragraph para, RunProperties runProperty, string writeText)
        {
            Run run = para.AppendChild(new Run());
           // run.AppendChild(runProperty);
            run.AppendChild(new Text(writeText));
          //  run.AppendChild(new Break());

        }
        public static void WriteWordBreak(Paragraph para)
        {
            Run run = para.AppendChild(new Run());
            run.AppendChild(new Break());
        }

        /*************************************************************************/

        /*************************************************************************/
        public static string Submit(int omtSubmissionID)
        {
            //load all information
            OMTSubmission omtSubmission = new OMTSubmission(omtSubmissionID);

            Project project = new Project(omtSubmission.ProjectID);
            SalesOrder salesOrder = new SalesOrder(project.SalesOrderID);
            Station station = new Station(salesOrder.StationID);

            CMM.CriticalMassMediaApp cmmApp = new CriticalMassMediaApp(OMTSubmission.CriticalMassMediaAppID);
            cmmApp.LoadHelpList();


            string workflowPath = WorkFlow.CreatePath(project, "OMT Submission", true);
            string fullFileName = workflowPath + "OMT Submission Form.docx";


            CMM.CMMWord cmmWord = new CMMWord(fullFileName);
            cmmWord.AddDefaultStyles();
            cmmWord.AddTitle(project.ProjectNameFull);
            cmmWord.LinBreak();


            Email email = new Email(CMM.Email.CONNECT, 136);

            #region
            string wordWriteDetails = "";
            string submissionDetails = "<hr>";

            //Write the Email Version
            wordWriteDetails = "<strong>Submitted By</strong>: ";
            cmmWord.WriteText(wordWriteDetails, "", true);
            wordWriteDetails = omtSubmission.Name;
            cmmWord.WriteText(wordWriteDetails, "");
            cmmWord.LinBreak();
            submissionDetails += "<strong>Submitted By: </strong>" + omtSubmission.Name + "<br>";

            //Write Station Name
            wordWriteDetails = "<strong>Station</strong>: ";
            cmmWord.WriteText(wordWriteDetails);
            wordWriteDetails = station.StationName;
            cmmWord.WriteText(wordWriteDetails);
            cmmWord.LinBreak();
            submissionDetails += "<strong>Station: </strong>" + station.StationName + "<br>";

            //Write the Email Version (EVPP)
            wordWriteDetails = cmmApp.GetHelpText(2392, false) + ": ";
            cmmWord.WriteText(wordWriteDetails);
            wordWriteDetails = omtSubmission.EVPPName;
            cmmWord.WriteText(wordWriteDetails);
            cmmWord.LinBreak();
            submissionDetails = cmmApp.GetHelpText(2392, false) + omtSubmission.EVPPName + "<br>";


            //Write the Email Version (Brand Manager)
            wordWriteDetails = cmmApp.GetHelpText(2393, false) + ": ";
            cmmWord.WriteText(wordWriteDetails);
            wordWriteDetails = omtSubmission.BrandManager;
            cmmWord.WriteText(wordWriteDetails);
            cmmWord.LinBreak();
            submissionDetails += cmmApp.GetHelpText(2393, false) + ": " + omtSubmission.BrandManager + "<br>";

            //Write the Email Version (Program Director)
            wordWriteDetails = cmmApp.GetHelpText(2391, false) + ": ";
            cmmWord.WriteText(wordWriteDetails);
            wordWriteDetails = omtSubmission.ProgramDirector;
            cmmWord.WriteText(wordWriteDetails);
            cmmWord.LinBreak();
            submissionDetails += cmmApp.GetHelpText(2391, false) + ": " + omtSubmission.ProgramDirector + "<br>";

            //Write the Email Version (SVPP)
            wordWriteDetails = cmmApp.GetHelpText(2394, false) + ": ";
            cmmWord.WriteText(wordWriteDetails);
            wordWriteDetails = omtSubmission.MarketSVP;
            cmmWord.WriteText(wordWriteDetails);
            cmmWord.LinBreak();
            submissionDetails += cmmApp.GetHelpText(2394, false) + ": " + omtSubmission.MarketSVP + "<br>";

            //Write the Email Version (Format Center)
            wordWriteDetails = cmmApp.GetHelpText(2398, false) + ": ";
            cmmWord.WriteText(wordWriteDetails);
            wordWriteDetails = omtSubmission.FormatCenterContact;
            cmmWord.WriteText(wordWriteDetails);
            cmmWord.LinBreak();
            submissionDetails += cmmApp.GetHelpText(2398, false) + ": " + omtSubmission.FormatCenterContact + "<br>";

            //Write the Email Version (Additional Contact)
            cmmWord.LinBreak();
            wordWriteDetails = cmmApp.GetHelpText(2399, false);
            cmmWord.WriteText(wordWriteDetails);
            cmmWord.LinBreak();
            wordWriteDetails = omtSubmission.AdditionalContactPeople;
            cmmWord.WriteText(wordWriteDetails);
            cmmWord.LinBreak();
            submissionDetails += cmmApp.GetHelpText(2399, false) + ":<br>" + omtSubmission.AdditionalContactPeople + "<br>";
            submissionDetails += "<hr>";


            if (omtSubmission.SkipForm)
            {
                wordWriteDetails = cmmApp.GetHelpText(2401, false);
                cmmWord.WriteText(wordWriteDetails);
                wordWriteDetails = "Yes";
                cmmWord.WriteText(wordWriteDetails);
                cmmWord.LinBreak();
                submissionDetails += "<br><strong>" + cmmApp.GetHelpText(2401, false) + ":</strong> Yes<br>";

                wordWriteDetails = cmmApp.GetHelpText(2405, false) + ": ";
                cmmWord.WriteText(wordWriteDetails);
                wordWriteDetails = "Yes";
                cmmWord.WriteText(wordWriteDetails);
                cmmWord.LinBreak();
                cmmWord.WriteText(CMM.Functions.cmm_text(omtSubmission.KickOffCallDateTimes));
                cmmWord.LinBreak();
                submissionDetails += "<br><strong>" + cmmApp.GetHelpText(2405, false) + ":</strong><br>";
                submissionDetails += CMM.Functions.cmm_text(omtSubmission.KickOffCallDateTimes);

            }
            else
            {
                //Write the Email Version
                wordWriteDetails = cmmApp.GetHelpText(2401, false) + ": ";
                cmmWord.WriteText(wordWriteDetails);
                cmmWord.LinBreak();
                wordWriteDetails = "No";
                cmmWord.WriteText(wordWriteDetails);
                cmmWord.LinBreak();
                cmmWord.LinBreak();
                submissionDetails += "<br><strong>" + cmmApp.GetHelpText(2401, false) + ":</strong> No<br>";
                submissionDetails += "<hr>";

                //Write the Email Version
                wordWriteDetails = cmmApp.GetHelpText(2406, false);
                cmmWord.WriteText(wordWriteDetails);
                cmmWord.LinBreak();
                wordWriteDetails = omtSubmission.ProjectGoals;
                cmmWord.WriteText(wordWriteDetails);
                cmmWord.LinBreak();
                cmmWord.LinBreak();
                submissionDetails += "<strong>" + cmmApp.GetHelpText(2406, false) + ":</strong><br>";
                submissionDetails += omtSubmission.ProjectGoals;
                submissionDetails += "<hr>";

                //Write the Email Version
                wordWriteDetails = cmmApp.GetHelpText(2409, false);
                cmmWord.WriteText(wordWriteDetails);
                cmmWord.LinBreak();
                wordWriteDetails = omtSubmission.SpecificOMTDataDate;
                cmmWord.WriteText(wordWriteDetails);
                cmmWord.LinBreak();
                cmmWord.LinBreak();
                submissionDetails += "<strong>" + cmmApp.GetHelpText(2409, false) + "</strong><br>";
                submissionDetails += omtSubmission.SpecificOMTDataDate;
                submissionDetails += "<hr>";

                //Write the Email Version
                wordWriteDetails = cmmApp.GetHelpText(2410, false);
                cmmWord.WriteText(wordWriteDetails);
                cmmWord.LinBreak();
                wordWriteDetails = omtSubmission.AnythingNew;
                cmmWord.WriteText(wordWriteDetails);
                cmmWord.LinBreak();
                cmmWord.LinBreak();
                submissionDetails += "<strong>" + cmmApp.GetHelpText(2410, false) + "</strong><br>";
                submissionDetails += omtSubmission.AnythingNew;
                submissionDetails += "<hr>";

                if (omtSubmission.UploadFileExists())
                {
                    string filePath = omtSubmission.FullUploadFilePath();

                    //Write the Email Version
                    wordWriteDetails = "<strong>Station's Architecture File: </strong>Attached";
                    cmmWord.WriteText(wordWriteDetails);
                    cmmWord.LinBreak();
                    wordWriteDetails = filePath;
                    cmmWord.WriteText(wordWriteDetails);
                    cmmWord.LinBreak();
                    cmmWord.LinBreak();

                    submissionDetails += "<strong>Station's Architecture File: </strong>Attached<br>";
                    email.AttachmentLocation = filePath;

                    submissionDetails += "<hr>";
                }
                else
                {
                    //Write the Email Version
                    wordWriteDetails = "<strong>Station's Architecture File: </strong><br>";
                    cmmWord.WriteText(wordWriteDetails);
                    wordWriteDetails = "No File Uploaded";
                    cmmWord.WriteText(wordWriteDetails);
                    cmmWord.LinBreak();
                    cmmWord.LinBreak();

                    submissionDetails += "<strong>Station's Architecture File: </strong> No File Uploaded<br>";
                    submissionDetails += "<hr>";
                }

                //Write the Email Version
                wordWriteDetails = cmmApp.GetHelpText(2413, false);
                cmmWord.WriteText(wordWriteDetails);
                cmmWord.LinBreak();
                wordWriteDetails = Functions.CBoolToText(omtSubmission.TakingCustomProgramming);
                cmmWord.WriteText(wordWriteDetails);
                cmmWord.LinBreak();
                cmmWord.LinBreak();
                submissionDetails += "<strong>" + cmmApp.GetHelpText(2413, false) + "</strong> " + Functions.CBoolToText(omtSubmission.TakingCustomProgramming) + "<br>";

                if (omtSubmission.TakingCustomProgramming)
                {
                    //Write the Email Version
                    wordWriteDetails = cmmApp.GetHelpText(2417, false) + ": ";
                    cmmWord.WriteText(wordWriteDetails);
                    cmmWord.LinBreak();
                    wordWriteDetails = omtSubmission.TakingCustomProgrammingNotes;
                    cmmWord.WriteText(wordWriteDetails);
                    cmmWord.LinBreak();
                    cmmWord.LinBreak();

                    submissionDetails += "<strong>" + cmmApp.GetHelpText(2417, false) + ":</strong><br>";
                    submissionDetails += omtSubmission.TakingCustomProgrammingNotes;
                    submissionDetails += "<hr>";
                }
                submissionDetails += "<hr>";


                //Write the Email Version
                wordWriteDetails = cmmApp.GetHelpText(2419, false);
                cmmWord.WriteText(wordWriteDetails);
                cmmWord.LinBreak();
                wordWriteDetails = Functions.CBoolToText(omtSubmission.SpecialityProgamming);
                cmmWord.WriteText(wordWriteDetails);
                cmmWord.LinBreak();
                cmmWord.LinBreak();
                submissionDetails += "<strong>" + cmmApp.GetHelpText(2419, false) + "</strong> " + Functions.CBoolToText(omtSubmission.SpecialityProgamming) + "<br>";

                //Write the Word Portion
                if (omtSubmission.SpecialityProgamming)
                {
                    //Write the Email Version
                    wordWriteDetails = cmmApp.GetHelpText(2422, false) + ": ";
                    cmmWord.WriteText(wordWriteDetails);
                    cmmWord.LinBreak();
                    wordWriteDetails = Functions.CBoolToText(omtSubmission.SpecialityProgammingNotes);
                    cmmWord.WriteText(wordWriteDetails);
                    cmmWord.LinBreak();
                    cmmWord.LinBreak();

                    submissionDetails += "<strong>" + cmmApp.GetHelpText(2422, false) + ":</strong><br>";
                    submissionDetails += omtSubmission.SpecialityProgammingNotes;
                }
                submissionDetails += "<hr>";

                //category codes
                //Write the Email Version
                wordWriteDetails = cmmApp.GetHelpText(3524, false) + ": ";
                cmmWord.WriteText(wordWriteDetails);
                cmmWord.LinBreak();
                wordWriteDetails = omtSubmission.CurrentCategoryCodes;
                cmmWord.WriteText(wordWriteDetails);
                cmmWord.LinBreak();
                cmmWord.LinBreak();

                submissionDetails += "<strong>" + cmmApp.GetHelpText(3524, false) + ":</strong><br>";
                submissionDetails += omtSubmission.CurrentCategoryCodes + "<br>";
                submissionDetails += "<hr>";


                /*** ANTICIPATE ARCH */

                //Write the Email Version
                wordWriteDetails = cmmApp.GetHelpText(3348, false);
                cmmWord.WriteText(wordWriteDetails);
                wordWriteDetails = Functions.CBoolToText(omtSubmission.AnticipateArchChanges);
                cmmWord.WriteText(wordWriteDetails);
                cmmWord.LinBreak();
                cmmWord.LinBreak();

                submissionDetails += "<strong>" + cmmApp.GetHelpText(3348, false) + "</strong> " + Functions.CBoolToText(omtSubmission.AnticipateArchChanges) + "<br>";


                //Write the Word Portion
                if (omtSubmission.AnticipateArchChanges)
                {
                    //Write the Email Version
                    wordWriteDetails = cmmApp.GetHelpText(3349, false) + ": ";
                    cmmWord.WriteText(wordWriteDetails);
                    cmmWord.LinBreak();
                    wordWriteDetails = omtSubmission.AnticipateArchChangesDetails;
                    cmmWord.WriteText(wordWriteDetails);
                    cmmWord.LinBreak();
                    cmmWord.LinBreak();

                    submissionDetails += "<strong>" + cmmApp.GetHelpText(3349, false) + ":</strong><br>";
                    submissionDetails += omtSubmission.AnticipateArchChangesDetails;
                }
            }
            #endregion


            cmmWord.Save();


            //Update Subject with pre-defined fields
            email.Subject = Functions.cmm_replace(email.Subject, "[STATION]", station.StationName);
            email.Subject = Functions.cmm_replace(email.Subject, "[SALESORDER]", salesOrder.SalesOrderName);

            //update message with pre-dfined fiels
            email.Message = Functions.cmm_replace(email.Message, "[STATION]", station.StationName);
            email.Message = Functions.cmm_replace(email.Message, "[SALESORDER]", salesOrder.SalesOrderName);
            email.Message = Functions.cmm_replace(email.Message, "[SUBMISSION_DETAILS]", submissionDetails);

            email.EmailRequestID = 152;  //OMT Submission
            email.CriticalMassMediaAppID = OMTSubmission.CriticalMassMediaAppID;
            email.Send();

            omtSubmission.Update("DateSubmitted", "getdate()");
            salesOrder.Update("OMTSubmissionEntered", "getdate()");

            //now send an email to the client
            Email emailConfirmation = new Email(CMM.Email.CONNECT, 175);
            emailConfirmation.To = omtSubmission.Email;
            emailConfirmation.Subject = Functions.cmm_replace(emailConfirmation.Subject, "[STATION]", station.StationName);
            emailConfirmation.Subject = Functions.cmm_replace(emailConfirmation.Subject, "[SALESORDER]", salesOrder.SalesOrderName);
            emailConfirmation.Message = Functions.cmm_replace(emailConfirmation.Message, "[STATION]", station.StationName);
            emailConfirmation.Message = Functions.cmm_replace(emailConfirmation.Message, "[SALESORDER]", salesOrder.SalesOrderName);
            emailConfirmation.CriticalMassMediaAppID = OMTSubmission.CriticalMassMediaAppID;
            emailConfirmation.Send();
        



            return CMM.JSON.jsonWrite(true, omtSubmission.OMTSubmissionID.ToString());
        }

        public static void SaveWordDoc(CMM.Station cmmStation, CMM.Project project, string submissionDetails)
        {



        }
        public static SalesOrder GetMostRecentSalesOrderByStation(int stationID)
        {
            DatabaseConnect data = new DatabaseConnect();
            System.Data.DataTable dt = null;
            SalesOrder salesOrder = new SalesOrder(); ;
            int counter = 0;
            string localFunction = "OMTSubmissions.GetMostRecentSalesOrderByStation";
            try
            {
                data.StoredProcedure = "OMTSubmission_Process";
                data.AddParam("@type", "omt-submissions-most-recent-omt");
                data.AddParam("@StationID", stationID);
                dt = data.GetData(true, localFunction);
                foreach (DataRow row in dt.Rows)
                {
                    salesOrder = new SalesOrder();
                    salesOrder.LoadRecord(row, localFunction);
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
                data.Dispose();
                dt.Dispose();
            }

          
            return salesOrder;
        }
        public bool CheckIfMarket(int stationID, int checkUserID)
        {

            Station station = new Station(stationID);
            string stationEVPP = Personnel.PersonnelJobs.StationPersonnelListByJobTitle(station.StationID, station.FormatID, station.MarketID, "EVPP", "id");
            if (checkUserID > 0)
            {
                if (Functions.cmm_findStringArray(stationEVPP, checkUserID.ToString()))
                {
                    return true;
                }
            }
            return false;

        }
        public bool PhoneOnlyFormat(int stationID)
        {

            Station station = new Station(stationID);
            Format format = new Format(station.FormatID);

            return format.OMTSubmissionPhoneOnly;

        }
        /*************************************************************************/

        /*************************************************************************/
        /* Upload Functionality
        /*************************************************************************/
        public static string OMTSubmissionUploadPath()
        {
            string path = CMM.GlobalSettings.GetValue(458);
            Functions.DirectoryCreate(path);

            return path;

        }
        public static string UploadFiles()
        {
            int iUploadedCnt = 0;
            int omtSubmissionID = CMM.Functions.cmm_cint(CMM.Functions.FormData("OMTSubmissionID"));
      

            OMTSubmission omtSubmission = new OMTSubmission(omtSubmissionID);

            // DEFINE THE PATH WHERE WE WANT TO SAVE THE FILES.
            string sPath = OMTSubmissionUploadPath();
            Functions.DirectoryCreate(sPath);

            sPath += omtSubmissionID + "\\";
            Functions.DirectoryCreate(sPath);

            System.Web.HttpFileCollection hfc = System.Web.HttpContext.Current.Request.Files;

            // CHECK THE FILE COUNT.
            for (int iCnt = 0; iCnt <= hfc.Count - 1; iCnt++)
            {
                System.Web.HttpPostedFile hpf = hfc[iCnt];

                if (hpf.ContentLength > 0)
                {
                    string fileName = Path.GetFileName(hpf.FileName);

                    // CHECK IF THE SELECTED FILE(S) ALREADY EXISTS IN FOLDER. (AVOID DUPLICATE)
                    if (!File.Exists(sPath + fileName))
                    {
                        // SAVE THE FILES IN THE FOLDER.
                        hpf.SaveAs(sPath + fileName);
                        iUploadedCnt = iUploadedCnt + 1;

                        omtSubmission.Update("ArchitectureFileName", fileName);
                        break;
                    }
                }
            }

            // RETURN A MESSAGE.
            if (iUploadedCnt > 0)
            {
                return iUploadedCnt + " File Uploaded Successfully";
            }
            else
            {
                return "Upload Failed";
            }
        }
        public string FullUploadFilePath()
        {
            //if there is no file
            if (string.IsNullOrEmpty(this.ArchitectureFileName))
            {
                return "";
            }

            //get the path, then the ID, then the file name
            string filePath = OMTSubmissionUploadPath();
            filePath += this.OMTSubmissionID + "\\";
            filePath += this.ArchitectureFileName;

            return filePath;

        }
        public bool UploadFileExists()
        {
            string filePath = this.FullUploadFilePath();
            return File.Exists(filePath);
        }
        /*************************************************************************/

        /*************************************************************************/
        //permissions
        /*************************************************************************/
        #region
        public static bool Access(Personnel personnel)
        {
            //let's check if the app is turned off
            #region
            CMM.CriticalMassMediaApp cmmApp = new CriticalMassMediaApp(OMTSubmission.CriticalMassMediaAppID);
            if (cmmApp.TurnOffApplication)
            {
                return false;
            }
            #endregion

            if (personnel.ProjectSubmissionOMTAccess)
            {
                return true;
            }
           


            if (personnel.GlobalAccess)
            {
                return true;
            }

            return false;
        }

        #endregion
    }
}
