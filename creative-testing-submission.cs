using System;
using System.Data;
using System.Web;
using System.IO;

namespace CMM
{
    public class CreativeTesting
    {
        /*************************************************************************/
        private const int CriticalMassMediaAppID = 33;

        /*************************************************************************/
        #region
        private int MasterTableID = 93;
        

         public string creativeTestingWebPath = Functions.WebsiteRootLocation() + "vd-ConnectUploads/Creative Testing/";

        public int CreativeTestingID = 0;
        public int StationID = 0;
         public string DateSubmitted = "";
         public string DateAdded = "";
         public string DateProcessed = "";       
        public int ProjectID = 0;        
         public string SubmittedBy = "";
         public string DateFilesCopied = "";

         public string ScreenDemo = "";
        public int ScreenDemoAgreeDisagree = 0;
         public string ScreenDemoChange = "";

         public string ScreenGeography = "";
        public int ScreenGeographyAgreeDisagree = 0;
         public string ScreenGeographyChange = "";

         public string ScreenRace = "";
        public int ScreenRaceAgreeDisagree = 0;
         public string ScreenRaceChange = "";

         public string ScreenListening = "";
        public int ScreenListeningAgreeDisagree = 0;
         public string ScreenListeningChange = "";
        public int ScreenListeningOptionType = 0;

        public string UserName = "";
        public string UserEmail = "";
         public string SVPPName = "";
         public string RegionalSVPP = "";
         public string EVPName = "";
         public string Notes = "";
        public int CreativeTestingOptionTypeID = 0;
        public string OptionValue1 = "";
        public string OptionValue2 = "";
        public string OptionValue3 = "";
        public string OptionValue4 = "";
        public string OptionValue5 = "";
        public string OptionValue6 = "";
        public string OptionValue7 = "";
        public string OptionValue8 = "";
        public string OptionValue9 = "";
        public string OptionValue10 = "";
        public string OptionValue11 = "";
        public string OptionValue12 = "";
        

        public CreativeTesting()
        {

        }
        public CreativeTesting(int creativeTestingID)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            string localFunction = "CreativeTesting()";

            try
            {
                
                data.StoredProcedure = "CreativeTesting_Process";
                data.AddParam("@Type", "creative-testing-information");
                data.AddParam("@CreativeTestingID", creativeTestingID);
                dt = data.GetData(true, "CreativeTesting()");

                foreach (DataRow row in dt.Rows)
                {
                    this.LoadRecord(row, localFunction);
                    break;
                }
            }
            catch (Exception ex)
            {

                Log log = new Log("CreativeTesting", Functions.WebsiteRootLocation());
                log.AddNote("ProjecCreativeTestingIDtID", creativeTestingID);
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
        public static CreativeTesting FindActive(int stationID)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            CreativeTesting creativeTesting = new CreativeTesting();
            string localFunction = "CreativeTesting.FindActive()";

            try
            {
                
                data.StoredProcedure = "CreativeTesting_Process";
                data.AddParam("@Type", "creative-testing-find");
                data.AddParam("@StationID", stationID);
                dt = data.GetData(true, localFunction);

                foreach (DataRow row in dt.Rows)
                {
                    creativeTesting.LoadRecord(row, localFunction);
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

            return creativeTesting;
        }
        public void LoadRecord(DataRow row, string function)
        {
            try
            {
                this.CreativeTestingID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "CreativeTestingID", function));
                this.StationID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "StationID", function));
                this.DateSubmitted = DatabaseConnect.DataRowField(row, "DateSubmitted", function);
                this.DateAdded = DatabaseConnect.DataRowField(row, "DateAdded", function);
                this.DateProcessed = DatabaseConnect.DataRowField(row, "DateProcessed", function);                
                this.ProjectID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "ProjectID", function));
                this.SubmittedBy = DatabaseConnect.DataRowField(row, "SubmittedBy", function);
                this.DateFilesCopied = Functions.cmm_date(DatabaseConnect.DataRowField(row, "DateFilesCopied", function));

                this.ScreenDemo = DatabaseConnect.DataRowField(row, "ScreenDemo", function);
                this.ScreenDemoAgreeDisagree = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "ScreenDemoAgreeDisagree", function));
                this.ScreenDemoChange = DatabaseConnect.DataRowField(row, "ScreenDemoChange", function);

                this.ScreenGeography = DatabaseConnect.DataRowField(row, "ScreenGeography", function);
                this.ScreenGeographyAgreeDisagree = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "ScreenGeographyAgreeDisagree", function));
                this.ScreenGeographyChange = DatabaseConnect.DataRowField(row, "ScreenGeographyChange", function);

                this.ScreenListening = DatabaseConnect.DataRowField(row, "ScreenListening", function);
                this.ScreenListeningAgreeDisagree = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "ScreenListeningAgreeDisagree", function));
                this.ScreenListeningChange = DatabaseConnect.DataRowField(row, "ScreenListeningChange", function);
                this.ScreenListeningOptionType = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "ScreenListeningOptionType", function));

                this.ScreenRace = DatabaseConnect.DataRowField(row, "ScreenRace", function);
                this.ScreenRaceAgreeDisagree = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "ScreenRaceAgreeDisagree", function));
                this.ScreenRaceChange = DatabaseConnect.DataRowField(row, "ScreenRaceChange", function);

                this.UserName = DatabaseConnect.DataRowField(row, "UserName", function);
                this.UserEmail = DatabaseConnect.DataRowField(row, "UserEmail", function);
                this.EVPName = DatabaseConnect.DataRowField(row, "EVPName", function);
                this.SVPPName = DatabaseConnect.DataRowField(row, "SVPPName", function);
                this.RegionalSVPP = DatabaseConnect.DataRowField(row, "RegionalSVPP", function);
                this.Notes = DatabaseConnect.DataRowField(row, "Notes", function);
                this.OptionValue1 = DatabaseConnect.DataRowField(row, "OptionValue1", function);
                this.OptionValue2 = DatabaseConnect.DataRowField(row, "OptionValue2", function);
                this.OptionValue3 = DatabaseConnect.DataRowField(row, "OptionValue3", function);
                this.OptionValue4 = DatabaseConnect.DataRowField(row, "OptionValue4", function);
                this.OptionValue5 = DatabaseConnect.DataRowField(row, "OptionValue5", function);
                this.OptionValue6 = DatabaseConnect.DataRowField(row, "OptionValue6", function);
                this.OptionValue7 = DatabaseConnect.DataRowField(row, "OptionValue7", function);
                this.OptionValue8 = DatabaseConnect.DataRowField(row, "OptionValue8", function);
                this.OptionValue9 = DatabaseConnect.DataRowField(row, "OptionValue9", function);
                this.OptionValue10 = DatabaseConnect.DataRowField(row, "OptionValue10", function);
                this.OptionValue11 = DatabaseConnect.DataRowField(row, "OptionValue11", function);
                this.OptionValue12 = DatabaseConnect.DataRowField(row, "OptionValue12", function);
                this.CreativeTestingOptionTypeID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "CreativeTestingOptionTypeID", function));
            }
            catch (Exception ex)
            {               
                Log log = new Log("CreativeTesting.LoadRecord", Functions.WebsiteRootLocation());
                log.AddNote("Error", ex.Message);
                log.sendEmail = true;
                log.ErrorLog();
                
            }
        }

        public static string CreativeTestingUploadPath()
        {
            GlobalSettings connectUpload = new GlobalSettings("ConnectUploadPath");

            string path = connectUpload.GlobalSettingValue;
            path += "Creative Testing\\";
            Functions.DirectoryCreate(path);


            return path;

        }
        public string Add()
        {
            DatabaseConnect data = new DatabaseConnect();

            if (string.IsNullOrEmpty(this.UserName))
            {
                return CMM.JSON.jsonWrite(false, "Please enter a Name");

            }

            if (string.IsNullOrEmpty(this.UserName))
            {
                return CMM.JSON.jsonWrite(false, "Please enter your email addresss");

            }

            if (this.StationID == 0)
            {
                return CMM.JSON.jsonWrite(false, "Please Select a Station from the drop down box");
            }

            try
            {
                
                data.StoredProcedure = "CreativeTesting_Process";
                data.AddParam("@Type", "creative-testing-add");
                data.AddParam("@StationID", this.StationID);
                this.CreativeTestingID = data.NewID(true);
                
            }
            catch (Exception ex)
            {

                Log log = new Log("CreativeTesting.Add()", Functions.WebsiteRootLocation());
                log.AddNote("Error", ex.Message);
                log.sendEmail = true;
                log.ErrorLog();
                
            }
            finally
            {
                data.Dispose();
            }

            if (this.CreativeTestingID > 0)
            {
                this.Update("UserName", this.UserName);
                this.Update("UserEmail", this.UserEmail);
                
                Station station = new Station(this.StationID);
                string stationEVPP = Personnel.PersonnelJobs.StationPersonnelListByJobTitle(station.StationID, station.FormatID, station.MarketID, "EVPP");
                string stationsSVPP = Personnel.PersonnelJobs.StationPersonnelListByJobTitle(station.StationID, station.FormatID, station.MarketID, "Local SVPP");

                this.Update("EVPName", stationEVPP);
                this.Update("SVPPName", stationsSVPP);

                string regionalSVPP = Personnel.PersonnelJobs.StationPersonnelListByJobTitle(station.StationID, station.FormatID, station.MarketID, "Regional SVPP");
                this.Update("RegionalSVPP", regionalSVPP);

                Screen.ScreenByFormat screenByFormat = Screen.ScreenByFormat.GetScreenByFormat(station.FormatID, Globals.CREATIVE_TESTING, station.MarketID);

                //get the default
                this.Update("ScreenDemo", screenByFormat.ScreenDemo);
                this.Update("ScreenGeography", screenByFormat.ScreenGeography);
                this.Update("ScreenListening", screenByFormat.ScreenListening);
                this.Update("ScreenRace", screenByFormat.ScreenRace);

                return CMM.JSON.jsonWrite(true, this.CreativeTestingID.ToString());
            }           
            else
            {
                return CMM.JSON.jsonWrite(false, "There was a problem creating this project");
            }                 
        }
      
        public static string LinkSalesOrder(int creativeTestingID, int salesOrderID, int projectID, string projectNickName)
        {
            CreativeTesting creativeTesting = new CreativeTesting(creativeTestingID);
            CreativeTestingOptionType creativeTestingOptionType = new CreativeTestingOptionType(creativeTesting.CreativeTestingOptionTypeID);

            if (creativeTesting.CreativeTestingID == 0)
            {
                return CMM.JSON.jsonWrite(false, "Can't find Creative Testing Project");
            }

            if (salesOrderID == 0)
            {
                return CMM.JSON.jsonWrite(false, "You need to select a Sales Order");
            }

            
            if (projectID == 0)
            {
                if (string.IsNullOrEmpty(projectNickName))
                {
                    return CMM.JSON.jsonWrite(false, "Please enter a project name");
                }

                Project newProject = new Project();
                newProject.SalesOrderID = salesOrderID;
                newProject.ProjectNameFull = projectNickName;
                newProject.Add();

                if (newProject.ProjectID == 0)
                {
                    return CMM.JSON.jsonWrite(false, "Problem adding the project");
                }
                projectID = newProject.ProjectID;
            }
            
            creativeTesting.ProjectID = projectID;
            creativeTesting.Update("ProjectID", creativeTesting.ProjectID);
            

            //then move files
            if (creativeTestingOptionType.UploadFiles)
            {

                string sourceDiretory = creativeTesting.MediaFilePath();
                string workflowPath = creativeTesting.WorkFlowPath();
                Functions.CopyFolder(sourceDiretory, workflowPath);

                string surveyMediaPath = creativeTesting.SurveyMedaiFilePath();
                Functions.CopyFolder(sourceDiretory, surveyMediaPath);

            }

            return CMM.JSON.jsonWrite(true, creativeTesting.CreativeTestingID.ToString());
        }
        
        public bool MediaFilesExist()
        {
            string pathWorkFlow = this.WorkFlowPath();
            string[] fileList = Directory.GetFiles(pathWorkFlow);
            if (fileList.Length > 0)
            {
                return true;
            }
            return false;
        }
        public static string MoveMediaFiles(int creativeTestingID)
        {
            GlobalSettings creativeTestingSetting = new GlobalSettings("CreativeTestingUploadClientLocation");
            CreativeTesting creativeTesting = new CreativeTesting(creativeTestingID);

            string path = creativeTestingSetting.GlobalSettingValue;
            //Get the path of the folder
            path += creativeTestingID + "\\";

       
            try
            {
                // Put all file names in root directory into array.
                string[] fileList = Directory.GetFiles(path);
                foreach (string fileName in fileList)
                {
                    FileInfo file = new FileInfo(fileName);

                    string pathWorkFlow = creativeTesting.WorkFlowPath();
                    pathWorkFlow += file.Name;

                    CMM.Functions.cmm_write("Copy: " + fileName + " to " + pathWorkFlow);


                    File.Copy(fileName, pathWorkFlow, true);                    
                }
            }
            catch
            {

            }
            finally
            {

            }
            

            return CMM.JSON.jsonWrite(true, creativeTestingID.ToString());


        }
         public string SurveyMedaiFilePath()
        {
            return Globals.SurveyMediaPath() + "project" + this.ProjectID + "\\";
        }
         public string MediaFilePath()
        {
            return Globals.CreativeTestingUploadClientPath() + this.CreativeTestingID + "\\";

        }
        public string WorkFlowPath()
        {
            Project project = new Project(this.ProjectID);
            string workFlowPath = WorkFlow.CreatePath(project, "Creative Testing Media");
            return workFlowPath;
        }
         public string MediaLink(int optionValue)
        {
            string returnLink = "";
            string optionValueText = "";

            switch (optionValue)
            {
                case 1:
                    optionValueText = this.OptionValue1;
                    break;
                case 2:
                    optionValueText = this.OptionValue2;
                    break;
                case 3:
                    optionValueText = this.OptionValue3;
                    break;
                case 4:
                    optionValueText = this.OptionValue4;
                    break;
                case 5:
                    optionValueText = this.OptionValue5;
                    break;
                case 6:
                    optionValueText = this.OptionValue6;
                    break;
                case 7:
                    optionValueText = this.OptionValue7;
                    break;
                case 8:
                    optionValueText = this.OptionValue8;
                    break;
                case 9:
                    optionValueText = this.OptionValue9;
                    break;
                case 10:
                    optionValueText = this.OptionValue10;
                    break;
                case 11:
                    optionValueText = this.OptionValue11;
                    break;
                case 12:
                    optionValueText = this.OptionValue12;
                    break;
            }

            string fileType = "";

            if (!string.IsNullOrEmpty(optionValueText))
            {
                fileType = Functions.LowerCase(Functions.cmm_right(optionValueText, 4));

                switch (fileType)
                {
                    case ".jpg":
                    case "jpeg":
                    case ".png":
                    case ".gif":
                    case ".pdf":
                        returnLink = "<img class='" + CMM.CMMFramework.ImageFluid() + "' src='" + creativeTestingWebPath + this.CreativeTestingID + "/" + optionValueText + "'>";
                        break;
                    case ".mp3":
                        returnLink = "<audio controls>";
                        returnLink += "<source src = '" + creativeTestingWebPath + this.CreativeTestingID + "/" + optionValueText + "' type='audio/mp4' />";
                        returnLink += "</audio>";
                        break;
                    case ".mp4":
                    case ".mpg":
                    case ".mov":
                        returnLink = "<video controls>";
                        returnLink += "<source src = '" + creativeTestingWebPath + this.CreativeTestingID + "/" + optionValueText + "' type='video/mp4' />";
                        returnLink += "</video>";
                        break;
                    default:
                        returnLink += "The file format you uploaded isn't a valid file type.";
                        break;
                }
            }

            

            return returnLink;
        }
        public string UpdateInitialInformation()
        {
            this.Update("UserName", this.UserName);
            this.Update("UserEmail", this.UserEmail);
            return CMM.JSON.jsonWrite(true, this.CreativeTestingID.ToString());
        }
        public string UpdateStationInfo()
        {

            if (string.IsNullOrEmpty(this.EVPName))
            {
                return CMM.JSON.jsonWrite(false, "Please enter an EVP Name");
            }

            this.Update("SVPPName", this.SVPPName);
            this.Update("RegionalSVPP", this.RegionalSVPP);
            this.Update("EVPName", this.EVPName);
            return CMM.JSON.jsonWrite(true, this.CreativeTestingID.ToString());
        }
        public string UpdateScreen()
        {
            if (this.ScreenDemoAgreeDisagree == 0)
            {
                return CMM.JSON.jsonWrite(false, "Please select Agree or Disagree for the Demo Screen");
            }
            if ((this.ScreenDemoAgreeDisagree == 2) & (string.IsNullOrEmpty(this.ScreenDemoChange)))
            {
                return CMM.JSON.jsonWrite(false, "You suggested a change to Demo Screen. Please enter something in the box");
            }
            
            if (this.ScreenListeningOptionType == 0)
            {
                return CMM.JSON.jsonWrite(false, "Please select a Listening Option");
            }

            if ((this.ScreenListeningOptionType == 2) & (string.IsNullOrEmpty(this.ScreenListeningChange)))
            {
                return CMM.JSON.jsonWrite(false, "Please enter something in the Listening Screen box.  Type NONE if you have no changes");
            }
            
            if (this.ScreenRaceAgreeDisagree == 0)
            {
                return CMM.JSON.jsonWrite(false, "Please select Agree or Disagree for the Race/Ethnicity Screen");
            }
            if ((this.ScreenRaceAgreeDisagree == 2) & (string.IsNullOrEmpty(this.ScreenRaceChange)))
            {
                return CMM.JSON.jsonWrite(false, "You suggested a change to Race/Ethnicity Screen. Please enter something in the box");
            }

            if (this.ScreenGeographyAgreeDisagree == 0)
            {
                return CMM.JSON.jsonWrite(false, "Please select Agree or Disagree for the Geography Screen");
            }
            if ((this.ScreenGeographyAgreeDisagree == 2) & (string.IsNullOrEmpty(this.ScreenGeographyChange)))
            {
                return CMM.JSON.jsonWrite(false, "You suggested a change to Geography Screen. Please enter something in the box");
            }


            this.Update("ScreenDemoAgreeDisagree", this.ScreenDemoAgreeDisagree);
            this.Update("ScreenDemoChange", this.ScreenDemoChange);

            this.Update("ScreenListeningOptionType", this.ScreenListeningOptionType);
            this.Update("ScreenListeningChange", this.ScreenListeningChange);
            switch (this.ScreenListeningOptionType)
            {
                case 1:
                    this.Update("ScreenListening", "100% Cume to your station");
                    break;
                case 2:
                    this.Update("ScreenListening", "100% Cume to your station and/or other stations");
                    break;
            }

            this.Update("ScreenRaceAgreeDisagree", this.ScreenRaceAgreeDisagree);
            this.Update("ScreenRaceChange", this.ScreenRaceChange);

            this.Update("ScreenGeographyAgreeDisagree", this.ScreenGeographyAgreeDisagree);
            this.Update("ScreenGeographyChange", this.ScreenGeographyChange);

            return CMM.JSON.jsonWrite(true, this.CreativeTestingID.ToString());
        }

        public string UpdateOptions()
        {

            if (this.CreativeTestingOptionTypeID == 0)
            {
                return CMM.JSON.jsonWrite(false, "Please select an option from the drop down box");
            }

            this.Update("CreativeTestingOptionTypeID", this.CreativeTestingOptionTypeID);
            return CMM.JSON.jsonWrite(true, this.CreativeTestingID.ToString());
        }

        public string UpdateOptionValues()
        {
            int numOptions = 0;
            CreativeTestingOptionType optionType = new CreativeTestingOptionType(this.CreativeTestingOptionTypeID);

            if (!string.IsNullOrEmpty(this.OptionValue1))
            {
                numOptions++;
            }

            if (!string.IsNullOrEmpty(this.OptionValue2))
            {
                numOptions++;                
            }

            if (!string.IsNullOrEmpty(this.OptionValue3))
            {
                numOptions++;
            }
            if (!string.IsNullOrEmpty(this.OptionValue4))
            {
                numOptions++;
            }
            if (!string.IsNullOrEmpty(this.OptionValue5))
            {
                numOptions++;
            }
            if (!string.IsNullOrEmpty(this.OptionValue6))
            {
                numOptions++;
            }
            if (!string.IsNullOrEmpty(this.OptionValue7))
            {
                numOptions++;
            }

            if (!string.IsNullOrEmpty(this.OptionValue8))
            {
                numOptions++;
            }
            if (!string.IsNullOrEmpty(this.OptionValue9))
            {
                numOptions++;
            }
            if (!string.IsNullOrEmpty(this.OptionValue10))
            {
                numOptions++;
            }
            if (!string.IsNullOrEmpty(this.OptionValue11))
            {
                numOptions++;
            }
            if (!string.IsNullOrEmpty(this.OptionValue12))
            {
                numOptions++;
            }
            this.Update("OptionValue1", this.OptionValue1);
            this.Update("OptionValue2", this.OptionValue2);
            this.Update("OptionValue3", this.OptionValue3);
            this.Update("OptionValue4", this.OptionValue4);
            this.Update("OptionValue5", this.OptionValue5);
            this.Update("OptionValue6", this.OptionValue6);
            this.Update("OptionValue7", this.OptionValue7);
            this.Update("OptionValue8", this.OptionValue8);
            this.Update("OptionValue9", this.OptionValue9);
            this.Update("OptionValue10", this.OptionValue10);
            this.Update("OptionValue11", this.OptionValue11);
            this.Update("OptionValue12", this.OptionValue12);

            
            if (numOptions < optionType.MinOptions)
            {
                return CMM.JSON.jsonWrite(false, "Please enter or upload at least " + optionType.MinOptions + " item(s)");
            }

            if (numOptions > optionType.MaxOptions)
            {
                return CMM.JSON.jsonWrite(false, "Please enter a Maximum of " + optionType.MaxOptions + " items");
            }
            return CMM.JSON.jsonWrite(true, this.CreativeTestingID.ToString());
        }

        public string FinalScreenDemo()
        {
            if (this.ScreenDemoAgreeDisagree == 2)
            {
                return this.ScreenDemoChange;
            }
            else
            {
                return this.ScreenDemo;
            }
        }

        public string FinalScreenRace()
        {
            if (this.ScreenRaceAgreeDisagree == 2)
            {
                return this.ScreenRaceChange;
            }
            else
            {
                return this.ScreenRace;
            }
        }

        public string FinalScreenGeography()
        {
            if (this.ScreenGeographyAgreeDisagree == 2)
            {
                return this.ScreenGeographyChange;
            }
            else
            {
                return this.ScreenGeography;
            }
        }

        public string FinalScreenListening()
        {
            if (this.ScreenListeningOptionType == 2)
            {
                return this.ScreenListening + ": " + this.ScreenListeningChange;
            }
            else
            {
                return this.ScreenListening;
            }
        }

        public string FinalWriteOutOptions()
        {
            string writeData = "";

            if (!string.IsNullOrEmpty(this.OptionValue1))
            {
                writeData += this.OptionValue1 + System.Environment.NewLine;
            }

            if (!string.IsNullOrEmpty(this.OptionValue2))
            {
                writeData += this.OptionValue2 + System.Environment.NewLine;
            }

            if (!string.IsNullOrEmpty(this.OptionValue3))
            {
                writeData += this.OptionValue3 + System.Environment.NewLine;
            }

            if (!string.IsNullOrEmpty(this.OptionValue4))
            {
                writeData += this.OptionValue4 + System.Environment.NewLine;
            }

            if (!string.IsNullOrEmpty(this.OptionValue5))
            {
                writeData += this.OptionValue5 + System.Environment.NewLine;
            }

            if (!string.IsNullOrEmpty(this.OptionValue6))
            {
                writeData += this.OptionValue6 + System.Environment.NewLine;
            }

            if (!string.IsNullOrEmpty(this.OptionValue7))
            {
                writeData += this.OptionValue7 + System.Environment.NewLine;
            }

            if (!string.IsNullOrEmpty(this.OptionValue8))
            {
                writeData += this.OptionValue8 + System.Environment.NewLine;
            }

            if (!string.IsNullOrEmpty(this.OptionValue9))
            {
                writeData += this.OptionValue9 + System.Environment.NewLine;
            }

            if (!string.IsNullOrEmpty(this.OptionValue10))
            {
                writeData += this.OptionValue10 + System.Environment.NewLine;
            }

            if (!string.IsNullOrEmpty(this.OptionValue11))
            {
                writeData += this.OptionValue11 + System.Environment.NewLine;

            }
            if (!string.IsNullOrEmpty(this.OptionValue12))
            {
                writeData += this.OptionValue12 + System.Environment.NewLine;
                }
            return writeData;
        }
        public string UpdateNotes()
        {
            
            this.Update("Notes", this.Notes);

            //now submit
            this.Submit();
            return CMM.JSON.jsonWrite(true, this.CreativeTestingID.ToString());
        }

      

        public void Update(string fieldName, object fieldValue)
        {
            CMM.Data.UpdateField(this.MasterTableID, fieldName, this.CreativeTestingID, fieldValue, false);
        }
        public static void Update(int creativeTestingID, string fieldName, object fieldValue, bool trackChanges = false)
        {
            CreativeTesting creativeTesting = new CreativeTesting(creativeTestingID);
            creativeTesting.Update(fieldName, fieldValue);
        }

       
        public static string DownloadCSV(int creativeTestingID)
        {
            CreativeTesting creativeTesting = new CreativeTesting(creativeTestingID);
            CreativeTestingOptionType optionType = new CreativeTestingOptionType(creativeTesting.CreativeTestingOptionTypeID);
            string downloadMessage = "";
            Station station = new Station(creativeTesting.StationID);
            Market market = new Market(station.MarketID);
            Format format = new Format(station.FormatID);

            string fileName = "Creative Testing - " + station.StationName + " (" + creativeTestingID + ").csv";
            string fullDownloadFilePath = Globals.SurveyDataDownloadPath() + fileName;
            
            try
            {
                Functions.FileRemove(fullDownloadFilePath);
                using (StreamWriter writer = new StreamWriter(fullDownloadFilePath))
                {
                    #region
                    //****************************************************************************************************************
                    //write out the headers
                    //****************************************************************************************************************
                    writer.Write(Functions.writeData("Station", true));
                    writer.Write(Functions.writeData("Market", true));
                    writer.Write(Functions.writeData("Format", true));
                    writer.Write(Functions.writeData("Type", true));
                    writer.Write(Functions.writeData("EVPP", true));
                    writer.Write(Functions.writeData("Local SVPP", true));
                    writer.Write(Functions.writeData("Regional SVPP", true));
                    writer.Write(Functions.writeData("Notes", true));
                    writer.Write(Functions.writeData("Demo", true));
                    writer.Write(Functions.writeData("Listening", true));
                    writer.Write(Functions.writeData("Race", true));
                    writer.Write(Functions.writeData("Geography", true));
                    writer.Write(Functions.writeData("Option1", true));
                    writer.Write(Functions.writeData("Option2", true));
                    writer.Write(Functions.writeData("Option3", true));
                    writer.Write(Functions.writeData("Option4", true));
                    writer.Write(Functions.writeData("Option5", true));
                    writer.Write(Functions.writeData("Option6", true));
                    writer.Write(Functions.writeData("Option7", true));
                    writer.Write(Functions.writeData("Option8", true));
                    writer.Write(Functions.writeData("Option9", true));
                    writer.Write(Functions.writeData("Option10", true));
                    writer.Write(Functions.writeData("Option11", true));
                    writer.Write(Functions.writeData("Option12", true));
                    writer.WriteLine("");

                    //****************************************************************************************************************
                    //write out the data
                    //****************************************************************************************************************
                    writer.Write(Functions.writeData(station.StationName, true));
                    writer.Write(Functions.writeData(market.MarketName, true));
                    writer.Write(Functions.writeData(format.FormatName, true));
                    writer.Write(Functions.writeData(optionType.CreativeTestingOption, true));
                    writer.Write(Functions.writeData(creativeTesting.EVPName, true));
                    writer.Write(Functions.writeData(creativeTesting.SVPPName, true));
                    writer.Write(Functions.writeData(creativeTesting.RegionalSVPP, true));
                    writer.Write(Functions.writeData(Functions.cmm_text_csv(creativeTesting.Notes), true));
                    writer.Write(Functions.writeData(Functions.cmm_text_csv(creativeTesting.FinalScreenDemo()), true));
                    writer.Write(Functions.writeData(Functions.cmm_text_csv(creativeTesting.FinalScreenListening()), true));
                    writer.Write(Functions.writeData(Functions.cmm_text_csv(creativeTesting.FinalScreenRace()), true));
                    writer.Write(Functions.writeData(Functions.cmm_text_csv(creativeTesting.FinalScreenGeography()), true));
                    writer.Write(Functions.writeData(creativeTesting.OptionValue1, true));
                    writer.Write(Functions.writeData(creativeTesting.OptionValue2, true));
                    writer.Write(Functions.writeData(creativeTesting.OptionValue3, true));
                    writer.Write(Functions.writeData(creativeTesting.OptionValue4, true));
                    writer.Write(Functions.writeData(creativeTesting.OptionValue5, true));
                    writer.Write(Functions.writeData(creativeTesting.OptionValue6, true));
                    writer.Write(Functions.writeData(creativeTesting.OptionValue7, true));
                    writer.Write(Functions.writeData(creativeTesting.OptionValue8, true));
                    writer.Write(Functions.writeData(creativeTesting.OptionValue9, true));
                    writer.Write(Functions.writeData(creativeTesting.OptionValue10, true));
                    writer.Write(Functions.writeData(creativeTesting.OptionValue11, true));
                    writer.Write(Functions.writeData(creativeTesting.OptionValue12, true));

                    writer.WriteLine("");
                    downloadMessage = "File as been downloaded to: " + fullDownloadFilePath;
                    return JSON.jsonWrite(true, downloadMessage);
                    #endregion
                }
            }
            catch (Exception ex)
            {
                downloadMessage = "There was a problem: " + ex.Message;
                return JSON.jsonWrite(false, downloadMessage);
            }
           

        }
        public static string MarkComplete(int creativeTestingID)
        {
            CreativeTesting creativeTesting = new CreativeTesting(creativeTestingID);

            if (creativeTesting.CreativeTestingID == 0)
            {
                return JSON.jsonWrite(false, "Can't find Creative Testing Project");
            }

            creativeTesting.Update("DateProcessed", "getdate()");
            return JSON.jsonWrite(true, "success");
        }
        public static bool Access(Personnel personnel = null)
        {
            //let's check if the app is turned off
            #region
            CMM.CriticalMassMediaApp cmmApp = new CriticalMassMediaApp(CreativeTesting.CriticalMassMediaAppID);
            if (cmmApp.TurnOffApplication)
            {
                return false;
            }

            #endregion
            if ((personnel.GlobalAccess) || (personnel.ProjectSubmissionCreativeTestingAccess))
            {
                return true;
            }
           
            return false;
            
        }
        public static Station[] StationPermissionList(int personnelID, Personnel personnel = null)
        {

            if (personnel == null)
            {
                personnel = new Personnel(personnelID);
            }

            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            Station[] list = new Station[0];
            bool allAccess = false;

            if ((personnel.AllAccess) | (personnel.GlobalAccess))
            {
                allAccess = true;
            }

            int counter = 0;
            try
            {
                
                data.StoredProcedure = "CreativeTesting_Process";
                data.AddParam("@Type", "creative-testing-station-permission-list");
                data.AddParam("@AllAccess", Functions.CBoolToNumber(allAccess));
                dt = data.GetData(true, "CreativeTest.StationPermissionList");
                list = new Station[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    list[counter] = new Station();
                    list[counter].LoadRecord(row, true);
                    counter++;
                }
            }
            catch (Exception ex)
            {
                Log log = new Log("CreativeTest.StationPermissionList", Functions.WebsiteRootLocation());
                log.AddNote("Error", ex.Message);
                log.sendEmail = true;
                log.ErrorLog();
                
            }
            finally
            {
                data.Dispose();
            }

            return list;
        }
       
        public static string UploadFiles()
        {
            int iUploadedCnt = 0;
            int creativeTestingID = CMM.Functions.cmm_cint(CMM.Functions.FormData("CreativeTestingID"));
            int optionValue = CMM.Functions.cmm_cint(CMM.Functions.FormData("OptionValue"));

            
            CreativeTesting creativeTesting = new CreativeTesting(creativeTestingID);

            // DEFINE THE PATH WHERE WE WANT TO SAVE THE FILES.
            string sPath = CreativeTestingUploadPath();

           
            sPath += creativeTestingID + "\\";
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

                        creativeTesting.Update("OptionValue" + optionValue, fileName);
                        break;
                    }
                }
            }

            // RETURN A MESSAGE.
            if (iUploadedCnt > 0)
            {
                return iUploadedCnt + " File(s) Uploaded Successfully";
            }
            else
            {
                return "Upload Failed";
            }
        }
        public void ProcessRequest(HttpContext context)
        {
            context.Response.ContentType = "text/plain";
            try
            {
                string dirFullPath = HttpContext.Current.Server.MapPath("~/Creative Testing Media/");
                string[] files;
                int numFiles;
                files = System.IO.Directory.GetFiles(dirFullPath);
                numFiles = files.Length;
                numFiles = numFiles + 1;
                string str_image = "";

                foreach (string s in context.Request.Files)
                {
                    HttpPostedFile file = context.Request.Files[s];
                    string fileName = file.FileName;
                    string fileExtension = file.ContentType;

                    if (!string.IsNullOrEmpty(fileName))
                    {
                        fileExtension = Path.GetExtension(fileName);
                        str_image = "MyPHOTO_" + numFiles.ToString() + fileExtension;
                        string pathToSave_100 = HttpContext.Current.Server.MapPath("~/MediaUploader/") + str_image;
                        file.SaveAs(pathToSave_100);
                    }
                }
                //  database record update logic here  ()

                context.Response.Write(str_image);
            }
            catch (Exception)
            {

            }
        }
        public void Submit()
        {
            Station station = new Station(this.StationID);
            Market market = new Market(station.MarketID);
            Format format = new Format(station.FormatID);          
            CMM.CreativeTesting.CreativeTestingOptionType optionType = new CMM.CreativeTesting.CreativeTestingOptionType(this.CreativeTestingOptionTypeID);

            this.Update("SubmittedBy", this.UserName);
            this.Update("DateSubmitted", "getdate()");
            Email email = new Email(CMM.Email.INTRANET, 0);
            email.EmailRequestID = 130;  //Creative TEsting
            email.From = this.UserEmail;
            email.CC = this.UserEmail;
            email.Subject = "Creative Testing Client Submit: " + station.StationName;
            email.Message = "A request for Creative Testing has been submitted<br><br>";
            email.Message += "<strong>Submitted By: </strong>" + this.UserName + "<br>";
            email.Message += "<strong>Station: </strong>" + station.StationName + "<br>";
            email.Message += "<strong>Market: </strong>" + market.MarketName + "<br>";
            email.Message += "<strong>Format: </strong>" + format.FormatName + "<br>";
            email.Message += "<strong>EVP: </strong>" + this.EVPName + "<br>";
            email.Message += "<strong>Local SVPP: </strong>" + this.SVPPName + "<br>";
            email.Message += "<strong>Regional SVPP: </strong>" + this.RegionalSVPP + "<br>";
            email.Message += "<br>";
            email.Message += "<strong>Demo: </strong>" + this.FinalScreenDemo() + "<br>";
            email.Message += "<strong>Listening: </strong>" + this.FinalScreenListening() + "<br>";
            email.Message += "<strong>Race: </strong>" + this.FinalScreenRace() + "<br>";
            email.Message += "<strong>Geography: </strong>" + this.FinalScreenGeography() + "<br>";
            email.Message += "<br>";
            email.Message += "<strong>Marketing Type: </strong>" + optionType.CreativeTestingOption + "<br>";

            int optionCounter = 0;

            if (!string.IsNullOrEmpty(this.OptionValue1))
            {
                optionCounter++;
                email.Message += "<strong>Option #" + optionCounter + ": </strong>" + this.OptionValue1 + "<br>";
            }

            if (!string.IsNullOrEmpty(this.OptionValue2))
            {
                optionCounter++;
                email.Message += "<strong>Option #" + optionCounter + ": </strong>" + this.OptionValue2 + "<br>";
            }

            if (!string.IsNullOrEmpty(this.OptionValue3))
            {
                optionCounter++;
                email.Message += "<strong>Option #" + optionCounter + ": </strong>" + this.OptionValue3 + "<br>";
            }

            if (!string.IsNullOrEmpty(this.OptionValue4))
            {
                optionCounter++;
                email.Message += "<strong>Option #" + optionCounter + ": </strong>" + this.OptionValue4 + "<br>";
            }

            if (!string.IsNullOrEmpty(this.OptionValue5))
            {
                optionCounter++;
                email.Message += "<strong>Option #" + optionCounter + ": </strong>" + this.OptionValue5 + "<br>";
            }

            if (!string.IsNullOrEmpty(this.OptionValue6))
            {
                optionCounter++;
                email.Message += "<strong>Option #" + optionCounter + ": </strong>" + this.OptionValue6 + "<br>";
            }

            if (!string.IsNullOrEmpty(this.OptionValue7))
            {
                optionCounter++;
                email.Message += "<strong>Option #" + optionCounter + ": </strong>" + this.OptionValue7 + "<br>";
            }

            if (!string.IsNullOrEmpty(this.OptionValue8))
            {
                optionCounter++;
                email.Message += "<strong>Option #" + optionCounter + ": </strong>" + this.OptionValue8 + "<br>";
            }

            if (!string.IsNullOrEmpty(this.OptionValue9))
            {
                optionCounter++;
                email.Message += "<strong>Option #" + optionCounter + ": </strong>" + this.OptionValue9 + "<br>";
            }

            if (!string.IsNullOrEmpty(this.OptionValue10))
            {
                optionCounter++;
                email.Message += "<strong>Option #" + optionCounter + ": </strong>" + this.OptionValue10 + "<br>";
            }

            if (!string.IsNullOrEmpty(this.OptionValue11))
            {
                optionCounter++;
                email.Message += "<strong>Option #" + optionCounter + ": </strong>" + this.OptionValue11 + "<br>";
            }

            if (!string.IsNullOrEmpty(this.OptionValue12))
            {
                optionCounter++;
                email.Message += "<strong>Option #" + optionCounter + ": </strong>" + this.OptionValue12 + "<br>";
            }

            email.CriticalMassMediaAppID = CreativeTesting.CriticalMassMediaAppID;
            email.Send();
            
        }        
        
        public class CreativeTestingOptionType
        {

    
            public int CreativeTestingOptionTypeID = 0;
             public string CreativeTestingOption = "";
             public string CreativeTestingDescription = "";
            public bool UploadFiles = false;
            public bool IsTextField = false;
             public string HeaderDescription = "";
            public int MaxOptions = 0;
            public int MinOptions = 0;
            
            public CreativeTestingOptionType()
            {

            }
            public CreativeTestingOptionType(int creativeTestingOptionTypeID)
            {
                DatabaseConnect data = new DatabaseConnect();
                DataTable dt = null;

                try
                {
                    
                    data.StoredProcedure = "CreativeTesting_Process";
                    data.AddParam("@Type", "creative-testing-option-type-information");
                    data.AddParam("@CreativeTestingOptionTypeID", creativeTestingOptionTypeID);
                    dt = data.GetData(true, "CreativeTestingOptionType()");

                    foreach (DataRow row in dt.Rows)
                    {
                        this.LoadRecord(row);
                        break;
                    }
                }
                catch (Exception ex)
                {

                    Log log = new Log("CreativeTestingOptionType", Functions.WebsiteRootLocation());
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
                    this.CreativeTestingOptionTypeID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "CreativeTestingOptionTypeID"));
                    this.UploadFiles = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "UploadFiles"));
                    this.CreativeTestingOption = DatabaseConnect.DataRowField(row, "CreativeTestingOption");
                    this.CreativeTestingDescription = DatabaseConnect.DataRowField(row, "CreativeTestingDescription");
                    this.IsTextField = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "IsTextField"));
                    this.HeaderDescription= DatabaseConnect.DataRowField(row, "HeaderDescription");
                    this.MinOptions = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "MinOptions"));
                    this.MaxOptions = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "MaxOptions"));

                }
                catch (Exception ex)
                {
                    Log log = new Log("CreativeTestingOptionType.LoadRecord", Functions.WebsiteRootLocation());
                    log.AddNote("Error", ex.Message);
                    log.sendEmail = true;
                    log.ErrorLog();
                    
                }
            }
            public static CreativeTestingOptionType[] List()
            {
                DatabaseConnect data = new DatabaseConnect();
                DataTable dt = null;
                CreativeTestingOptionType[] theList = null;

                int counter = 0;
                try
                {
                    
                    data.StoredProcedure = "CreativeTesting_Process";
                    data.AddParam("@Type", "creative-testing-option-type-list");
                    dt = data.GetData(true, "CreativeTestingOptionType.List()");
                    data.Dispose();
                    theList = new CreativeTestingOptionType[dt.Rows.Count];

                    foreach (DataRow row in dt.Rows)
                    {
                        theList[counter] = new CreativeTestingOptionType();
                        theList[counter].LoadRecord(row);
                        counter++;
                    }
                }
                catch (Exception ex)
                {
                    Log log = new Log("CreativeTestingOptionType.List", Functions.WebsiteRootLocation());
                    log.AddNote("Error", ex.Message);
                    log.sendEmail = true;
                    log.ErrorLog();
                    
                }
                finally
                {
                    dt.Dispose();
                }

                return theList;

            }
            public static DropDownData[] DropDownList(CreativeTestingOptionType[] list = null, string headerValue = "--Select an Option--")
            {
                if (list == null)
                {
                    list = CreativeTestingOptionType.List();
                }

                DropDownData[] dropDownList = new DropDownData[list.Length + 1];
                int recordCounter = 0;

                dropDownList[recordCounter] = new DropDownData();
                dropDownList[recordCounter].DropDownValue = "0";
                dropDownList[recordCounter].DropDownDescription = headerValue;
                recordCounter++;

                for (int counter=  0; counter < list.Length; counter++)
                {
                    CreativeTestingOptionType optionType = list[counter];

                    dropDownList[recordCounter] = new DropDownData();
                    dropDownList[recordCounter].DropDownValue = optionType.CreativeTestingOptionTypeID.ToString();
                    dropDownList[recordCounter].DropDownDescription = optionType.CreativeTestingOption;
                    recordCounter++;
                }
                return dropDownList;
            }
        }
        public static CreativeTesting[] List(bool showAll = false)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            CreativeTesting[] theList = null;

            int counter = 0;
            string localFunction = "CreativeTesting.List()";

            try
            {
                
                data.StoredProcedure = "CreativeTesting_Process";
                data.AddParam("@Type", "creative-testing-list");
                data.AddParam("@showAll", Functions.CBoolToNumber(showAll));
                dt = data.GetData(true, localFunction);
                data.Dispose();
                theList = new CreativeTesting[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    theList[counter] = new CreativeTesting();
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
            }

            return theList;

        }


        public static CreativeTesting[] AffectedByStation(int stationID = 0)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            CreativeTesting[] theList = null;
            int counter = 0;
            string localFunction = "CreativeTesting.AffectedByStation";
            try
            {
                data.StoredProcedure = "CreativeTesting_Process";
                data.AddParam("@type", "creative-testing-affected-by-station");
                data.AddParam("@StationID", stationID);
                dt = data.GetData(true, localFunction);
                theList = new CreativeTesting[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    theList[counter] = new CreativeTesting();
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
                data.Dispose();
                dt.Dispose();
            }

            return theList;
        }

        #endregion
    }
}
