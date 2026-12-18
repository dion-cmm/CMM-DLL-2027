using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;

namespace CMM
{
    public class TalentRenewalSubmission
    {
        /*************************************************************************/
        public const int CriticalMassMediaAppID = 185;
        /*************************************************************************/

        /*************************************************************************/
        public const int MasterTableID = 501;
        /*************************************************************************/

        /*************************************************************************/
        public int TalentRenewalSubmissionID = 0;
        public int PersonnelID = 0;
        public int StationID = 0;
        public int SVPPPersonnelID = 0;
        public int EVPPPersonnelID = 0;
        public string OurHosts = "";
        public string CompetitorHosts = "";
        public string OurFeatures = "";
        public string CompetitorFeatures = "";
        public int ScreenOption = 1;
        public string CustomScreen = "";
        public string FinalNotes = "";
        public bool SocialMediaAnalysis = false;
        public string SocialMediaHandles = "";
        public bool AlertLocalMarket = false;
        public string Name = "";
        public string Email = "";
        public bool DemoTest = false;

        public string DateSubmitted = "";

        public string DateAdded = "";

        /*************************************************************************/

        /*************************************************************************/
        public TalentRenewalSubmission()
        {
           
        }
        public TalentRenewalSubmission(int talentRenewalSubmissionID)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            string localFunction = "TalentRenewalSubmissionID()";
            try
            {

                data.StoredProcedure = "TalentReviewSubmission_Process";
                data.AddParam("@Type", "talent-renewal-submission-information");
                data.AddParam("@TalentRenewalSubmissionID", talentRenewalSubmissionID);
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
                log.AddNote("TalentRenewalSubmission", talentRenewalSubmissionID);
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
            try
            {
                this.TalentRenewalSubmissionID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "TalentRenewalSubmissionID", function));
                this.StationID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "StationID", function));
                this.PersonnelID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "PersonnelID", function));
                this.SVPPPersonnelID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "SVPPPersonnelID", function));
                this.EVPPPersonnelID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "EVPPPersonnelID", function));

                this.OurHosts = DatabaseConnect.DataRowField(row, "OurHosts", function);
                this.CompetitorHosts = DatabaseConnect.DataRowField(row, "CompetitorHosts", function);
                this.OurFeatures = DatabaseConnect.DataRowField(row, "OurFeatures", function);
                this.CompetitorFeatures = DatabaseConnect.DataRowField(row, "CompetitorFeatures", function);
                this.OurHosts = DatabaseConnect.DataRowField(row, "OurHosts", function);
                this.CustomScreen = DatabaseConnect.DataRowField(row, "CustomScreen", function);
                this.FinalNotes = DatabaseConnect.DataRowField(row, "FinalNotes", function);
                this.SocialMediaHandles = DatabaseConnect.DataRowField(row, "SocialMediaHandles", function);
                this.DateSubmitted = DatabaseConnect.DataRowField(row, "DateSubmitted", function);
                this.DateAdded = DatabaseConnect.DataRowField(row, "DateAdded", function);
                this.ScreenOption = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "ScreenOption", function));
                this.SocialMediaAnalysis = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "SocialMediaAnalysis", function));
                this.AlertLocalMarket = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "AlertLocalMarket", function));
                this.Email = DatabaseConnect.DataRowField(row, "Email", function);
                this.Name = DatabaseConnect.DataRowField(row, "Name", function);
                this.DemoTest = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "DemoTest", function));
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
        public string Add()
        {
            DatabaseConnect data = new DatabaseConnect();
            string localFunction = "TalentRenewalSubmission.Add()";

            try
            {

                data.StoredProcedure = "TalentReviewSubmission_Process";
                data.AddParam("@Type", "talent-renewal-submission-add");
                data.AddParam("@StationID", this.StationID);
                data.AddParam("@PersonnelID", this.PersonnelID);
                this.TalentRenewalSubmissionID = data.NewID(true);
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


            return "";



        }
        public void Update(string fieldName, object fieldValue)
        {
            CMM.Data.UpdateField(CMM.TalentRenewalSubmission.MasterTableID, fieldName, this.TalentRenewalSubmissionID, fieldValue);
        }
        public static void Update(int talentRenewalSubmissionID, string fieldName, object fieldValue, bool trackChanges = false)
        {
            TalentRenewalSubmission talentRenewalSubmission = new TalentRenewalSubmission(talentRenewalSubmissionID);
            talentRenewalSubmission.Update(fieldName, fieldValue);
        }
        public string Remove()
        {
            this.Update("RemovedBy", Functions.CurrentUser());
            this.Update("DateRemoved", "getdate()");
            return CMM.JSON.jsonWrite(true, this.TalentRenewalSubmissionID.ToString());

        }
        /*************************************************************************/

        /*************************************************************************/
        public static DropDownData[] GetSVPPDropDownList()
        {
            Personnel[] personnelList = Personnel.ListByJobTitle("SVPP");
            DropDownData[] dropDownDataList = Personnel.DropDownList(personnelList);
            return dropDownDataList;
        }
        public static DropDownData[] GetEVPPDropDownList()
        {
            Personnel[] personnelList = Personnel.ListByJobTitle("EVPP");
            DropDownData[] dropDownDataList = Personnel.DropDownList(personnelList);
            return dropDownDataList;
        }

        public static TalentRenewalSubmission[] ListOfSubmissions()
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            TalentRenewalSubmission[] submissionList = null;
            string localFunction = "TalentRenewalSubmission.ListOfSubmissions()";
            int counter = 0;

            try
            {

                data.StoredProcedure = "TalentReviewSubmission_Process";
                data.AddParam("@Type", "talent-renewal-submission-list");
                dt = data.GetData(true, localFunction);
                submissionList = new TalentRenewalSubmission[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    submissionList[counter] = new TalentRenewalSubmission();
                    submissionList[counter].LoadRecord(row, localFunction);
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

            return submissionList;

        }
        /*************************************************************************/


        /*************************************************************************/
        public static string UpdateInformation()
        {
            int criticalMassMediaAppID = CriticalMassMediaAppID;
            CMM.CriticalMassMediaApp cmmApp = new CriticalMassMediaApp(criticalMassMediaAppID);
            cmmApp.LoadHelpList();

            int talentRenewalSubmissionID = CMM.Functions.FormDataNumber("TalentRenewalSubmissionID");
            int stepNumber = CMM.Functions.FormDataNumber("StepNumber");

            CMM.TalentRenewalSubmission updateTalentRenewalSubmission = new CMM.TalentRenewalSubmission(talentRenewalSubmissionID);
            switch (stepNumber)
            {
                case 1: //initial
                    #region
                    updateTalentRenewalSubmission.StationID = CMM.Functions.FormDataNumber("StationID");
                    updateTalentRenewalSubmission.Name = CMM.Functions.FormData("Name");
                    updateTalentRenewalSubmission.Email = CMM.Functions.FormData("Email");
                    updateTalentRenewalSubmission.DemoTest = CMM.Functions.FormDataBool("DemoTest");
                    updateTalentRenewalSubmission.PersonnelID = CMM.Functions.FormDataNumber("PersonnelID");

                    if (string.IsNullOrEmpty(updateTalentRenewalSubmission.Name))
                    {
                        return CMM.JSON.jsonWrite(false, cmmApp.GetHelpText(2338));
                    }

                    if (string.IsNullOrEmpty(updateTalentRenewalSubmission.Email))
                    {
                        return CMM.JSON.jsonWrite(false, cmmApp.GetHelpText(2339));
                    }

                    if (updateTalentRenewalSubmission.StationID == 0)
                    {
                        return CMM.JSON.jsonWrite(false, cmmApp.GetHelpText(2340));
                    }

                    if (updateTalentRenewalSubmission.TalentRenewalSubmissionID == 0)
                    {
                        updateTalentRenewalSubmission.Add();
                        if (updateTalentRenewalSubmission.TalentRenewalSubmissionID == 0)
                        {
                            return CMM.JSON.jsonWrite(false, cmmApp.GetHelpText(2341));
                        }
                    }

                    updateTalentRenewalSubmission.Update("Name", updateTalentRenewalSubmission.Name);
                    updateTalentRenewalSubmission.Update("Email", updateTalentRenewalSubmission.Email);
                    updateTalentRenewalSubmission.Update("StationID", updateTalentRenewalSubmission.StationID);
                    updateTalentRenewalSubmission.Update("DemoTest", updateTalentRenewalSubmission.DemoTest);
                    break;
                #endregion
                case 2: //station Information
                    #region
                    updateTalentRenewalSubmission.SVPPPersonnelID = CMM.Functions.FormDataNumber("SVPPPersonnelID");
                    updateTalentRenewalSubmission.EVPPPersonnelID = CMM.Functions.FormDataNumber("EVPPPersonnelID");

                    updateTalentRenewalSubmission.Update("SVPPPersonnelID", updateTalentRenewalSubmission.SVPPPersonnelID);
                    updateTalentRenewalSubmission.Update("EVPPPersonnelID", updateTalentRenewalSubmission.EVPPPersonnelID);

                    break;
                #endregion
                case 3: //Hosts
                    #region
                    updateTalentRenewalSubmission.OurHosts = CMM.Functions.FormData("OurHosts");
                    updateTalentRenewalSubmission.CompetitorHosts = CMM.Functions.FormData("CompetitorHosts");

                    if (string.IsNullOrEmpty(updateTalentRenewalSubmission.OurHosts))
                    {
                        return CMM.JSON.jsonWrite(false, cmmApp.GetHelpText(2358));
                    }

                    if (string.IsNullOrEmpty(updateTalentRenewalSubmission.CompetitorHosts))
                    {
                        return CMM.JSON.jsonWrite(false, cmmApp.GetHelpText(2359));
                    }
                    updateTalentRenewalSubmission.Update("OurHosts", updateTalentRenewalSubmission.OurHosts);
                    updateTalentRenewalSubmission.Update("CompetitorHosts", updateTalentRenewalSubmission.CompetitorHosts);

                    break;
                #endregion
                case 4: //Features
                    #region
                    updateTalentRenewalSubmission.OurFeatures = CMM.Functions.FormData("OurFeatures");
                    updateTalentRenewalSubmission.CompetitorFeatures = CMM.Functions.FormData("CompetitorFeatures");

                    if (string.IsNullOrEmpty(updateTalentRenewalSubmission.OurFeatures))
                    {
                        return CMM.JSON.jsonWrite(false, cmmApp.GetHelpText(2363));
                    }

                    if (string.IsNullOrEmpty(updateTalentRenewalSubmission.CompetitorFeatures))
                    {
                        return CMM.JSON.jsonWrite(false, cmmApp.GetHelpText(2364));
                    }
                    updateTalentRenewalSubmission.Update("OurFeatures", updateTalentRenewalSubmission.OurFeatures);
                    updateTalentRenewalSubmission.Update("CompetitorFeatures", updateTalentRenewalSubmission.CompetitorFeatures);

                    break;
                #endregion
                case 5: //screen
                    #region
                    updateTalentRenewalSubmission.ScreenOption = CMM.Functions.FormDataNumber("ScreenOption");
                    updateTalentRenewalSubmission.CustomScreen = CMM.Functions.FormData("CustomScreen");

                    if (updateTalentRenewalSubmission.ScreenOption == 2)
                    {
                        if (string.IsNullOrEmpty(updateTalentRenewalSubmission.CustomScreen))
                        {
                            return CMM.JSON.jsonWrite(false, cmmApp.GetHelpText(2369));
                        }
                    }

                    updateTalentRenewalSubmission.Update("ScreenOption", updateTalentRenewalSubmission.ScreenOption);
                    updateTalentRenewalSubmission.Update("CustomScreen", updateTalentRenewalSubmission.CustomScreen);

                    break;
                #endregion
                case 6: //social media
                    #region
                    updateTalentRenewalSubmission.SocialMediaAnalysis = CMM.Functions.FormDataBool("SocialMediaAnalysis");
                    updateTalentRenewalSubmission.SocialMediaHandles = CMM.Functions.FormData("SocialMediaHandles");

                    if (updateTalentRenewalSubmission.SocialMediaAnalysis)
                    {
                        if (string.IsNullOrEmpty(updateTalentRenewalSubmission.SocialMediaHandles))
                        {
                            return CMM.JSON.jsonWrite(false, cmmApp.GetHelpText(2381));
                        }
                    }

                    updateTalentRenewalSubmission.Update("SocialMediaAnalysis", updateTalentRenewalSubmission.SocialMediaAnalysis);
                    updateTalentRenewalSubmission.Update("SocialMediaHandles", updateTalentRenewalSubmission.SocialMediaHandles);

                    break;
                #endregion
                case 7: //final notes
                    #region
                    updateTalentRenewalSubmission.AlertLocalMarket = CMM.Functions.FormDataBool("AlertLocalMarket");
                    updateTalentRenewalSubmission.FinalNotes = CMM.Functions.FormData("FinalNotes");
                    

                    updateTalentRenewalSubmission.Update("AlertLocalMarket", updateTalentRenewalSubmission.AlertLocalMarket);
                    updateTalentRenewalSubmission.Update("FinalNotes", updateTalentRenewalSubmission.FinalNotes);

                    updateTalentRenewalSubmission.Update("DateSubmitted", "getdate()");
                    
                    break;
                    #endregion

            }



            return CMM.JSON.jsonWrite(true, updateTalentRenewalSubmission.TalentRenewalSubmissionID.ToString());
        }
        public string UpdateStationInformation()
        {
            int criticalMassMediaAppID = CriticalMassMediaAppID;
            CMM.CriticalMassMediaApp cmmApp = new CriticalMassMediaApp(criticalMassMediaAppID);
            cmmApp.LoadHelpList();
            

            this.Update("EVPPPersonnelID", this.EVPPPersonnelID);
            this.Update("SVPPPersonnelID", this.SVPPPersonnelID);

            return CMM.JSON.jsonWrite(true, this.TalentRenewalSubmissionID.ToString());
        }
        public static void SendSubmissionEmail(int talentRenewalSubmissionID)
        {
            TalentRenewalSubmission talentRenewalSubmission = new TalentRenewalSubmission(talentRenewalSubmissionID);
            CMM.Station station = new CMM.Station(talentRenewalSubmission.StationID);
            CMM.Market market = new CMM.Market(station.MarketID);
            CMM.Personnel svppPersonnel = new Personnel(talentRenewalSubmission.SVPPPersonnelID);
            CMM.Personnel evppPersonnel = new Personnel(talentRenewalSubmission.EVPPPersonnelID);
            CMM.Personnel submittedPersonnel = new Personnel(talentRenewalSubmission.PersonnelID);

            string submissionInformation = "";

            //build the sumbimsision information
            submissionInformation += "<strong>Submitted By: </strong>" + talentRenewalSubmission.Name + "<br>";
            submissionInformation += "<strong>Submitted Date: </strong>" + talentRenewalSubmission.DateSubmitted + "<br>";
            submissionInformation += "<hr>";

            submissionInformation += "<strong>Station: </strong>" + station.StationName + "<br>";
            submissionInformation += "<strong>Market: </strong>" + market.MarketName + "<br>";
            submissionInformation += "<strong>SVPP: </strong>" + svppPersonnel.Name + "<br>";
            submissionInformation += "<strong>EVPP: </strong>" + evppPersonnel.Name + "<br>";
            submissionInformation += "<hr>";
            submissionInformation += "<strong>Your Hosts: </strong><br>" + talentRenewalSubmission.OurHosts + "<br><br>";
            submissionInformation += "<strong>Competitor Hosts: </strong><br>" + talentRenewalSubmission.CompetitorHosts + "<br><br>";
            submissionInformation += "<hr>";
            submissionInformation += "<strong>Your Features: </strong><br>" + talentRenewalSubmission.OurFeatures + "<br><br>";
            submissionInformation += "<strong>Competitor Features: </strong><br>" + talentRenewalSubmission.CompetitorFeatures + "<br><br>";
            submissionInformation += "<hr>";
            if (talentRenewalSubmission.ScreenOption == 1)
            {
                submissionInformation += "<strong>Screen: </strongHave CMM suggest screen<br>";
            }
            else
            {
                submissionInformation += "<strong>Custom Screen: </strong><br>" + talentRenewalSubmission.CustomScreen + "<br><br>";
            }
            submissionInformation += "<hr>";
            submissionInformation += "<strong>Social Media Analysis: </strong>" + Functions.CBoolToText(talentRenewalSubmission.SocialMediaAnalysis) + "<br>";
            if (talentRenewalSubmission.SocialMediaAnalysis)
            {
                submissionInformation += "<br><strong>Social Media Handles: </strong><br>" + talentRenewalSubmission.SocialMediaHandles + "<br><br>";
            }
            submissionInformation += "<hr>";
            submissionInformation += "<strong>Alert Local Market: </strong>" + Functions.CBoolToText(talentRenewalSubmission.AlertLocalMarket) + "<br>";
            submissionInformation += "<br>";
            submissionInformation += "<hr>";
            submissionInformation += "<strong>Final Notes: </strong><br>" + talentRenewalSubmission.FinalNotes + "<br><br>";


            /* Now build and send the email */
            CMM.Email submissionEmail = new Email(CMM.Email.CONNECT, 200);
            submissionEmail.To = submittedPersonnel.Email;
            submissionEmail.EmailRequestID = 175;
            submissionEmail.Subject = Functions.cmm_replace(submissionEmail.Subject, "[STATION_NAME]", station.StationName);
            submissionEmail.Message = Functions.cmm_replace(submissionEmail.Message, "[SUBMISSION_INFORMATION]", submissionInformation);
            submissionEmail.CriticalMassMediaAppID = TalentRenewalSubmission.CriticalMassMediaAppID;
            submissionEmail.Send();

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

           if (personnel.TalentRenewalSubmissionAccess)
           {
              return true;
            }



            if (personnel.GlobalAccess)
            {
                return true;
            }

            return false;
        }
        public static Station[] FullStationList()
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            Station[] list = new Station[0];

            int counter = 0;
            try
            {

                data.StoredProcedure = "TalentReviewSubmission_Process";
                data.AddParam("@Type", "talent-renewal-submission-station-permission-list");
                dt = data.GetData(true, "TalentRenewalSubmission.FullStationList");
                list = new Station[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    list[counter] = new Station();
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
        public static Station[] StationPermissionList(Personnel personnel)
        {
            //first get a list of available stations for that product line
            Station[] productStationList = FullStationList();

            //now filter out the stations that the user has access to from the list of available stations
            Station[] filteredStationList = ConnectPermissions.FilterListBasedOnPermission(productStationList, personnel,false);

            //return the list
            return filteredStationList;

        }
        #endregion
        
    }
}
