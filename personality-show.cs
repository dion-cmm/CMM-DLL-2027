using System;
using System.Collections.Generic;
using System.Linq;
using System.Data;

namespace CMM
{

    public class PersonalityShow
    {

        #region
        public const int MasterTableID = 528;


        public int PersonalityShowID = 0;
        public string PersonalityShowName = "";
        public string AddedBy = "";
        public string DateAdded = null;
        public string RemovedBy = "";
        public string DateRemoved = null;


        public bool ValidRecord = false;
        #endregion

        #region

        public PersonalityShow()
        {

        }
        public PersonalityShow(int personalityShowID, bool showRecord = false)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            string localFunction = "PersonalityShow()";
            try
            {

                data.StoredProcedure = "PersonalityShow_Process";
                data.AddParam("@Type", "personality-show-inPersonalityShowion");
                data.AddParam("@PersonalityShowID", personalityShowID);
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
                log.AddNote("PersonalityShow", PersonalityShowID);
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
            string localFunction = "PersonalityShow.LoadRecord(" + function + ")";
            try
            {
                this.PersonalityShowID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "PersonalityShowID", localFunction));
                this.PersonalityShowName = DatabaseConnect.DataRowField(row, "PersonalityShowName", localFunction);
                this.DateAdded = Functions.cmm_date(DatabaseConnect.DataRowField(row, "DateAdded", localFunction));
                this.AddedBy = DatabaseConnect.DataRowField(row, "AddedBy", localFunction);
            }
            catch (Exception ex)
            {
                Log log = new Log(localFunction, Functions.WebsiteRootLocation());
                log.AddNote("Error", ex.Message);
                log.sendEmail = true;
                log.ErrorLog();

            }
        }
        public void Update(string fieldName, object fieldValue, bool trackChanges = false)
        {
            CMM.Data.UpdateField(PersonalityShow.MasterTableID, fieldName, this.PersonalityShowID, fieldValue, trackChanges);
        }
        public static string Update(int personalityShowID, string fieldName, object fieldValue, bool trackChanges = false)
        {
            PersonalityShow personalityShow = new PersonalityShow(personalityShowID);
            personalityShow.Update(fieldName, fieldValue, trackChanges);
            return CMM.JSON.jsonWrite(true, "success");
        }
        public string Add()
        {
            DatabaseConnect data = new DatabaseConnect();

            if (string.IsNullOrEmpty(this.PersonalityShowName))
            {
                return CMM.JSON.jsonWrite(false, "You need to enter a name for the record");
            }

            try
            {

                data.StoredProcedure = "PersonalityShow_Process";
                data.AddParam("@Type", "personality-show-add");
                data.AddParam("@PersonalityShow", this.PersonalityShowName);
                data.AddParam("@UserName", Functions.CurrentUser());
                this.PersonalityShowID = data.NewID(true);
            }
            catch (Exception ex)
            {
                return CMM.JSON.jsonWrite(false, "There was a problem: " + ex.Message);
            }
            finally
            {
                data.Dispose();
            }

            if (this.PersonalityShowID > 0)
            {
                return CMM.JSON.jsonWrite(true, this.PersonalityShowID.ToString());
            }
            else
            {
                return CMM.JSON.jsonWrite(false, "There was a problem Adding PersonalityShow");
            }

        }
        public static string Remove(int personalityShowID)
        {
            CMM.PersonalityShow personalityShow = new CMM.PersonalityShow(personalityShowID);
            return personalityShow.Remove();
        }
        public string Remove()
        {
            DatabaseConnect data = new DatabaseConnect();

            if (this.PersonalityShowID == 0)
            {
                return CMM.JSON.jsonWrite(false, "Can't remove this record");
            }
            try
            {

                data.StoredProcedure = "PersonalityShow_Process";
                data.AddParam("@Type", "personality-show-remove");
                data.AddParam("@PersonalityShowID", this.PersonalityShowID);
                data.AddParam("@UserName", Functions.CurrentUser());
                data.Execute(true);
            }
            catch (Exception ex)
            {
                return CMM.JSON.jsonWrite(false, "There was a problem: " + ex.Message);
            }
            finally
            {
                data.Dispose();
            }

            
            return CMM.JSON.jsonWrite(true, "success");
        }
        public static PersonalityShow[] List()
        {

            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            PersonalityShow[] theList = null;
            int counter = 0;
            string localFunction = "PersonalityShow.List()";
            try
            {

                data.StoredProcedure = "PersonalityShow_Process";
                data.AddParam("@Type", "personality-show-list");
                dt = data.GetData(true, "PersonalityShow.List");
                theList = new PersonalityShow[dt.Rows.Count];
                foreach (DataRow row in dt.Rows)
                {
                    theList[counter] = new PersonalityShow();
                    theList[counter].LoadRecord(row, localFunction);
                    counter++;
                }

            }
            catch (Exception ex)
            {

                Log log = new Log("PersonalityShow.List", Functions.WebsiteRootLocation());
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
        

        #endregion

    }//PersonalityShow


    public class PersonalityShowMarket
    {

        /***********************************************************************************/
        private const int MasterTableID = 290;

        public int PersonalityShowMarketID = 0;
        public string PersonalityShowMarketName = "";

        public bool AllowLocalPerceptual = false;
        public string LocalPerceptualMontage = "";
        public int NationalMusicMinStations = 0;

        public string DateAdded = "";
        public string AddedBy = "";
        public string DateRemoved = "";
        public string RemovedBy = "";
        /***********************************************************************************/

        /***********************************************************************************/
        public PersonalityShowMarket()
        {

        }
        public PersonalityShowMarket(int PersonalityShowMarketID)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;

            try
            {

                data.StoredProcedure = "PersonalityShow_Process";
                data.AddParam("@Type", "master-PersonalityShow-inPersonalityShowion");
                data.AddParam("@PersonalityShowMarketID", PersonalityShowMarketID);
                dt = data.GetData(true, "PersonalityShowMarket()");

                foreach (DataRow row in dt.Rows)
                {
                    this.LoadRecord(row);
                    break;
                }
            }
            catch (Exception ex)
            {

                Log log = new Log("PersonalityShowMarket.LoadData", Functions.WebsiteRootLocation());
                log.AddNote("PersonalityShow", PersonalityShowMarketID);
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
                this.PersonalityShowMarketID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "PersonalityShowMarketID"));
                this.PersonalityShowMarketName = DatabaseConnect.DataRowField(row, "PersonalityShowMarketName");
                this.DateAdded = DatabaseConnect.DataRowField(row, "DateAdded");
                this.AddedBy = DatabaseConnect.DataRowField(row, "AddedBy");
                this.DateRemoved = DatabaseConnect.DataRowField(row, "DateRemoved");
                this.RemovedBy = DatabaseConnect.DataRowField(row, "RemovedBy");
            }
            catch (Exception ex)
            {
                Log log = new Log("PersonalityShow.LoadRecord", Functions.WebsiteRootLocation());
                log.AddNote("Error", ex.Message);
                log.sendEmail = true;
                log.ErrorLog();

            }
        }
        /***********************************************************************************/

        /***********************************************************************************/
        public void Update(string fieldName, object fieldValue, bool trackChanges = false)
        {
            CMM.Data.UpdateField(PersonalityShowMarket.MasterTableID, fieldName, this.PersonalityShowMarketID, fieldValue, trackChanges);
        }
        public static string Update(int PersonalityShowMarketID, string fieldName, object fieldValue, bool trackChanges = false)
        {
            PersonalityShowMarket PersonalityShowMarket = new PersonalityShowMarket(PersonalityShowMarketID);
            PersonalityShowMarket.Update(fieldName, fieldValue, trackChanges);
            return CMM.JSON.jsonWrite(true, "success");
        }
        public string Add()
        {
            DatabaseConnect data = new DatabaseConnect();

            if (string.IsNullOrEmpty(this.PersonalityShowMarketName))
            {
                return CMM.JSON.jsonWrite(false, "You need to enter a name for the PersonalityShow");
            }

            try
            {

                data.StoredProcedure = "PersonalityShow_Process";
                data.AddParam("@Type", "master-PersonalityShow-add");
                data.AddParam("@PersonalityShowMarketName", this.PersonalityShowMarketName);
                data.AddParam("@UserName", Functions.CurrentUser());
                this.PersonalityShowMarketID = data.NewID(true);
            }
            catch (Exception ex)
            {
                return CMM.JSON.jsonWrite(false, "There was a problem: " + ex.Message);
            }
            finally
            {
                data.Dispose();
            }

            if (this.PersonalityShowMarketID > 0)
            {
                return CMM.JSON.jsonWrite(true, this.PersonalityShowMarketID.ToString());
            }
            else
            {
                return CMM.JSON.jsonWrite(false, "There was a problem Adding PersonalityShow");
            }

        }
        public static string Remove(int PersonalityShowMarketID)
        {
            CMM.PersonalityShowMarket PersonalityShowMarket = new CMM.PersonalityShowMarket(PersonalityShowMarketID);
            return PersonalityShowMarket.Remove();
        }
        public string Remove()
        {
            DatabaseConnect data = new DatabaseConnect();

            if (this.PersonalityShowMarketID == 0)
            {
                return CMM.JSON.jsonWrite(false, "Can't remove this PersonalityShow");
            }

            if (string.IsNullOrEmpty(this.DateRemoved))
            {
                this.Update("DateRemoved", "getdate()");
                this.Update("RemovedBy", Functions.CurrentUser());

            }

            return CMM.JSON.jsonWrite(true, "success");
        }
        /***********************************************************************************/

        /***********************************************************************************/
        public static PersonalityShowMarket[] List()
        {

            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            PersonalityShowMarket[] theList = null;
            int counter = 0;

            try
            {

                data.StoredProcedure = "PersonalityShow_Process";
                data.AddParam("@Type", "master-PersonalityShow-list");
                dt = data.GetData(true, "PersonalityShow.List");
                theList = new PersonalityShowMarket[dt.Rows.Count];
                foreach (DataRow row in dt.Rows)
                {
                    theList[counter] = new PersonalityShowMarket();
                    theList[counter].LoadRecord(row);
                    counter++;
                }

            }
            catch (Exception ex)
            {

                Log log = new Log("PersonalityShow.List", Functions.WebsiteRootLocation());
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
        public static DropDownData[] DropDownList()
        {
            CMM.PersonalityShowMarket[] theList = PersonalityShowMarket.List();
            CMM.DropDownData[] dropDownList = new CMM.DropDownData[theList.Length];

            for (int counter = 0; counter < theList.Length; counter++)
            {
                dropDownList[counter] = new DropDownData();
                dropDownList[counter].DropDownValue = theList[counter].PersonalityShowMarketID.ToString();
                dropDownList[counter].DropDownDescription = theList[counter].PersonalityShowMarketName;
            }

            return dropDownList;

        }
        public static DropDownData[] DropDown(PersonalityShowMarket[] theList = null, string headerText = "")
        {
            if (theList == null)
            {
                theList = PersonalityShowMarket.List();
            }
            DropDownData[] dropDownList = null;
            int recordCounter = 0;

            if (!string.IsNullOrEmpty(headerText))
            {
                dropDownList = new DropDownData[theList.Length + 1];
                recordCounter = 0;
                dropDownList[recordCounter] = new DropDownData();
                dropDownList[recordCounter].DropDownValue = "0";
                dropDownList[recordCounter].DropDownDescription = headerText;
                recordCounter++;
            }
            else
            {
                dropDownList = new DropDownData[theList.Length];
                recordCounter = 0;
            }

            for (int counter = 0; counter < theList.Length; counter++)
            {
                dropDownList[recordCounter] = new DropDownData();
                dropDownList[recordCounter].DropDownValue = theList[counter].PersonalityShowMarketID.ToString();
                dropDownList[recordCounter].DropDownDescription = theList[counter].PersonalityShowMarketName;
                recordCounter++;
            }

            return dropDownList;

        }
        /***********************************************************************************/

        /***********************************************************************************/
        public string Link(string caption = "", bool showHREF = true, bool newPage = false)
        {
            string link = "";
            string target = "";

            if (string.IsNullOrEmpty(caption))
            {
                caption = this.PersonalityShowMarketName;
            }

            link = Functions.WebsiteRootLocation() + "PersonalityShow-master/PersonalityShow-master-home.aspx?PersonalityShowMarketID=" + this.PersonalityShowMarketID;

            if (showHREF)
            {
                if (newPage)
                {
                    target = " target=\"_blank\"";
                }

                link = "<a href=\"" + link + "\"" + target + ">" + caption + "</a>";
            }

            return link;
        }
        public static PersonalityShow[] PersonalityShowListByPersonalityShowMarket(int PersonalityShowMarketID)
        {

            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            PersonalityShow[] theList = null;
            int counter = 0;
            string localFunction = "PersonalityShow.Something()";
            try
            {

                data.StoredProcedure = "PersonalityShow_Process";
                data.AddParam("@Type", "master-PersonalityShow-PersonalityShow-list");
                data.AddParam("@PersonalityShowMarketID", PersonalityShowMarketID);
                dt = data.GetData(true, localFunction);
                theList = new PersonalityShow[dt.Rows.Count];
                foreach (DataRow row in dt.Rows)
                {
                    theList[counter] = new PersonalityShow();
                    theList[counter].LoadRecord(row, localFunction);
                    counter++;
                }

            }
            catch (Exception ex)
            {

                Log log = new Log("PersonalityShow.PersonalityShowListByPersonalityShowMarket", Functions.WebsiteRootLocation());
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
        public static Station[] StationtListByPersonalityShowMarket(int PersonalityShowMarketID)
        {

            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            Station[] theList = null;
            int counter = 0;

            try
            {

                data.StoredProcedure = "PersonalityShow_Process";
                data.AddParam("@Type", "master-PersonalityShow-station-list");
                data.AddParam("@PersonalityShowMarketID", PersonalityShowMarketID);
                dt = data.GetData(true, "PersonalityShowMarket.PersonalityShowListByPersonalityShowMarket");
                theList = new Station[dt.Rows.Count];
                foreach (DataRow row in dt.Rows)
                {
                    theList[counter] = new Station();
                    theList[counter].LoadRecord(row);
                    counter++;
                }

            }
            catch (Exception ex)
            {

                Log log = new Log("PersonalityShow.PersonalityShowListByPersonalityShowMarket", Functions.WebsiteRootLocation());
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
        /***********************************************************************************/

    }//PersonalityShow
}
