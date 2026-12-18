using System;
using System.Data;
namespace CMM
{
    public class ScreenNames
    {


        #region
        private int MasterTableID = 134;
        

        public int ScreenNameID = 0;
        public int ScreenNameGroupID = 0;
         public string ScreenName = "";
        public int ScreenGender = 0;
        public string AddedBy = "";
         public string DateAdded = "";
         public string DateRemoved = "";
         public string RemovedBy = "";
        public bool Retired = false;
      //  public stringImageFileName = "";


        //non-db
        public bool ScreenNameAvailable = true;

        public bool ValidRecord = false;
        #endregion
       
        #region

        public ScreenNames() {}
        public ScreenNames(int screenNameID)
        {
            string localFunction = "ScreenNames()";
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;

            try
            {
                
                data.StoredProcedure = "ScreenName_Process";
                data.AddParam("@Type", "screen-name-information");
                data.AddParam("@ScreenNameID", screenNameID);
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
        public ScreenNames(int screenNameGroupID, string screenName, int screenNameID)
        {
            string localFunction = "ScreenNames()";
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;

            try
            {
                
                data.StoredProcedure = "ScreenName_Process";
                data.AddParam("@Type", "screen-name-information-by-name");
                data.AddParam("@ScreenNameGroupID", screenNameGroupID);
                data.AddParam("@ScreenName", screenName);
                data.AddParam("@ScreenNameID", screenNameID);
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

        #endregion

        public void LoadRecord(DataRow row, string function)
        {

            try
            {

                this.ScreenNameID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "ScreenNameID", function));
                this.ScreenNameGroupID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "ScreenNameGroupID", function));
                this.ScreenName = DatabaseConnect.DataRowField(row, "ScreenName", function);
                this.ScreenGender = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "ScreenGender", function));
                this.AddedBy = DatabaseConnect.DataRowField(row, "AddedBy", function);
                this.DateAdded = DatabaseConnect.DataRowField(row, "DateAdded", function);
                this.DateRemoved = DatabaseConnect.DataRowField(row, "DateRemoved", function);
                this.RemovedBy = DatabaseConnect.DataRowField(row, "RemovedBy", function);
                this.Retired = CMM.Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "Retired", function));
            //    this.ImageFileName = DatabaseConnect.DataRowField(row, "ImageFileName", function);
            }
            catch (Exception ex)
            {
                Log log = new Log(function, Functions.WebsiteRootLocation());
                log.AddNote("Error", ex.Message);
                log.sendEmail = true;
                log.ErrorLog();
                
            }
        }
        public void Update(string fieldName, object fieldValue, bool trackChanges = false)
        {
            CMM.Data.UpdateField(this.MasterTableID, fieldName, this.ScreenNameID, fieldValue, trackChanges);
        }
        public static string Update(int screenNameID, string fieldName, object fieldValue, bool trackChanges = false)
        {
            ScreenNames screenNames = new ScreenNames(screenNameID);
            screenNames.Update(fieldName, fieldValue, trackChanges);
            return CMM.JSON.jsonWrite(true, "success");
        }
        
        public string Add()
        {
            if (this.ScreenNameGroupID == 0)
            {
                return CMM.JSON.jsonWrite(false, "Can't find A Group to add to");
            }

            if (string.IsNullOrEmpty(this.ScreenName))
            {
                return CMM.JSON.jsonWrite(false, "Please enter a screen name");

            }

            if (this.ScreenGender == 0)
            {
                return CMM.JSON.jsonWrite(false, "Please select a gender");

            }

            //split out by line
            string[] screenNameList = Functions.Split(this.ScreenName, "line");

            //loop through each one
            for (int counter = 0; counter < screenNameList.Length; counter++)
            {
                string screenName = CMM.Functions.cmm_cstr(screenNameList[counter]);

                //make sure there is a value
                if (!string.IsNullOrEmpty(screenName))
                {
                    ScreenNames checkScreenName = new ScreenNames(this.ScreenNameGroupID, screenName, this.ScreenNameID);

                    //only add it it doesn't exists
                    if (checkScreenName.ScreenNameID == 0)
                    {
                        DatabaseConnect data = new DatabaseConnect();

                        try
                        {

                            data.StoredProcedure = "ScreenName_Process";
                            data.AddParam("@Type", "screen-name-add");
                            data.AddParam("@UserName", Functions.CurrentUser());
                            this.ScreenNameID = data.NewID(true);
                        }
                        catch (Exception ex)
                        {
                            return CMM.JSON.jsonWrite(false, "There was a problem: " + ex.Message);
                        }
                        finally
                        {
                            data.Dispose();
                        }
                        if (this.ScreenNameID > 0)
                        {
                            this.Update("ScreenName", screenName);
                            this.Update("ScreenGender", this.ScreenGender);
                            this.Update("ScreenNameGroupID", this.ScreenNameGroupID);

                            
                        }
                    }
                }
            }
           
            return CMM.JSON.jsonWrite(true, "0");
            

        }
        public static string Remove(int screenNameID)
        {
            CMM.ScreenNames screenName = new CMM.ScreenNames(screenNameID);
            return screenName.Remove();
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
        public string Update()
        {
            if (string.IsNullOrEmpty(this.ScreenName))
            {
                return CMM.JSON.jsonWrite(false, "You need to enter a Screen Name");
            }

            ScreenNames checkScreenName = new ScreenNames(this.ScreenNameGroupID, this.ScreenName, this.ScreenNameID);
            if ((checkScreenName.ScreenNameID > 0) && (checkScreenName.ScreenNameID != this.ScreenNameID))
            {
                return CMM.JSON.jsonWrite(false, "That name already exists in this group");
            }


            this.Update("ScreenName", this.ScreenName);
            this.Update("ScreenGender", this.ScreenGender);
            this.Update("Retired", this.Retired);

            return CMM.JSON.jsonWrite(true, this.ScreenNameID.ToString());


        }
        public static ScreenNames Find(ScreenNames[] screenNameList, int screenNameID)
        {
            CMM.ScreenNames screenName = new ScreenNames();

            for (int counter = 0; counter < screenNameList.Length; counter++)
            {
                CMM.ScreenNames checkScreenName = screenNameList[counter];

                if (checkScreenName.ScreenNameID == screenNameID)
                {
                    return checkScreenName;
                }
            }

            return screenName;
        }
        public static ScreenNames[] ListAll()
        {
            string localFunction = "ScreenNames.ListAll()";
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            ScreenNames[] theList = null;
            int counter = 0;

            try
            {

                data.StoredProcedure = "ScreenName_Process";
                data.AddParam("@Type", "screen-name-list-all");
                dt = data.GetData(true, localFunction);
                theList = new ScreenNames[dt.Rows.Count];
                foreach (DataRow row in dt.Rows)
                {
                    theList[counter] = new ScreenNames();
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
        public static ScreenNames[] List(int screenNameGroupID)
        {
            string localFunction = "ScreenNames.List()";
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            ScreenNames[] theList = null;
            int counter = 0;

            try
            {
                
                data.StoredProcedure = "ScreenName_Process";
                data.AddParam("@Type", "screen-name-list");
                data.AddParam("@ScreenNameGroupID", screenNameGroupID);
                dt = data.GetData(true, localFunction);
                theList = new ScreenNames[dt.Rows.Count];
                foreach (DataRow row in dt.Rows)
                {
                    theList[counter] = new ScreenNames();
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
        public static ScreenNames[] List(int screenNameGroupID, int projectID)
        {
            ScreenNames[] screenNameList = List(screenNameGroupID);
            UserSurvey[] userSurveyList = FocusGroupPlatform.ListOfUsersForScreenNameValidation(projectID);

            for (int userCounter  = 0; userCounter < userSurveyList.Length; userCounter++)
            {
                UserSurvey userSurvey = userSurveyList[userCounter];
                for (int nameCounter = 0; nameCounter < screenNameList.Length; nameCounter++)
                {
                    ScreenNames screenName = screenNameList[nameCounter];
                    if (screenName.ScreenNameID == userSurvey.ScreenNameID)
                    {
                        screenName.ScreenNameAvailable = false;
                        break;
                    }
                }
            }
            return screenNameList;
        }
        public static DropDownData[] DropDownList(int screenNameGroupID)
        {
            CMM.ScreenNames[] screenNameList = ScreenNames.List(screenNameGroupID);
            CMM.DropDownData[] dropDownList = new CMM.DropDownData[screenNameList.Length];

            for (int counter = 0; counter < screenNameList.Length; counter++)
            {
                dropDownList[counter] = new DropDownData();
                dropDownList[counter].DropDownValue = screenNameList[counter].ScreenNameID.ToString();
                dropDownList[counter].DropDownDescription = screenNameList[counter].ScreenName;
            }

            return dropDownList;

        }

        

        public class Groups
        {
            #region
            private int MasterTableID = 135;
            
            public int ScreenNameGroupID = 0;
             public string ScreenNameGroupName = "";
            public bool DefaultGroup = false;
            public string AddedBy = "";
             public string DateAdded = "";
             public string DateRemoved = "";
             public string RemovedBy = "";
            #endregion

            #region

            public Groups() { }
            public Groups(int screenNameGroupID)
            {
                string localFunction = "ScreenNames.Groups()";
                DatabaseConnect data = new DatabaseConnect();
                DataTable dt = null;

                try
                {
                    
                    data.StoredProcedure = "ScreenName_Process";
                    data.AddParam("@Type", "screen-name-group-information");
                    data.AddParam("@ScreenNameGroupID", screenNameGroupID);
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
            public Groups(string groupName, int screenNameGroupID)
            {
                string localFunction = "ScreenNames.Groups()";
                DatabaseConnect data = new DatabaseConnect();
                DataTable dt = null;

                try
                {
                    
                    data.StoredProcedure = "ScreenName_Process";
                    data.AddParam("@Type", "screen-name-group-information-by-name");
                    data.AddParam("@ScreenNameGroupName", groupName);
                    data.AddParam("@ScreenNameGroupID", screenNameGroupID);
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

            #endregion

            public void LoadRecord(DataRow row, string function)
            {

                try
                {

                    this.ScreenNameGroupID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "ScreenNameGroupID", function));
                    this.ScreenNameGroupName = DatabaseConnect.DataRowField(row, "ScreenNameGroupName", function);
                    this.DefaultGroup = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "DefaultGroup", function));
                    this.AddedBy = DatabaseConnect.DataRowField(row, "AddedBy", function);
                    this.DateAdded = DatabaseConnect.DataRowField(row, "DateAdded", function);
                    this.DateRemoved = DatabaseConnect.DataRowField(row, "DateRemoved", function);
                    this.RemovedBy = DatabaseConnect.DataRowField(row, "RemovedBy", function);
                }
                catch (Exception ex)
                {
                    Log log = new Log(function, Functions.WebsiteRootLocation());
                    log.AddNote("Error", ex.Message);
                    log.sendEmail = true;
                    log.ErrorLog();
                    
                }
            }
            public void Update(string fieldName, object fieldValue, bool trackChanges = false)
            {
                CMM.Data.UpdateField(this.MasterTableID, fieldName, this.ScreenNameGroupID, fieldValue, trackChanges);
            }
            public static string Update(int screenNameGroupID, string fieldName, object fieldValue, bool trackChanges = false)
            {
                ScreenNames.Groups screenNameGroup = new ScreenNames.Groups(screenNameGroupID);
                screenNameGroup.Update(fieldName, fieldValue, trackChanges);
                return CMM.JSON.jsonWrite(true, "success");
            }
            
            
            public string Add()
            {

                if (string.IsNullOrEmpty(this.ScreenNameGroupName))
                {
                    return CMM.JSON.jsonWrite(false, "You need to enter a Group Name");
                }

                Groups checkGroup = new Groups(this.ScreenNameGroupName, this.ScreenNameGroupID);
                if (checkGroup.ScreenNameGroupID > 0)
                {
                    return CMM.JSON.jsonWrite(false, "That group already exists");
                }

                DatabaseConnect data = new DatabaseConnect();

                try
                {
                    
                    data.StoredProcedure = "ScreenName_Process";
                    data.AddParam("@Type", "screen-name-group-add");
                    data.AddParam("@UserName", Functions.CurrentUser());
                    this.ScreenNameGroupID = data.NewID(true);
                }
                catch (Exception ex)
                {
                    return CMM.JSON.jsonWrite(false, "There was a problem: " + ex.Message);
                }
                finally
                {
                    data.Dispose();
                }

                if (this.ScreenNameGroupID > 0)
                {
                    this.Update("ScreenNameGroupName", this.ScreenNameGroupName);
                    if (this.DefaultGroup)
                    {
                        this.MakeDefault();
                    }
                    return CMM.JSON.jsonWrite(true, this.ScreenNameGroupID.ToString());
                }
                else
                {
                    return CMM.JSON.jsonWrite(false, "There was a problem Adding Screen Name");
                }

            }
            public string Update()
            {
                if (string.IsNullOrEmpty(this.ScreenNameGroupName))
                {
                    return CMM.JSON.jsonWrite(false, "You need to enter a Group Name");
                }

                Groups checkGroup = new Groups(this.ScreenNameGroupName, this.ScreenNameGroupID);
                if ((checkGroup.ScreenNameGroupID > 0) && (checkGroup.ScreenNameGroupID != this.ScreenNameGroupID))
                {
                    return CMM.JSON.jsonWrite(false, "That group already exists");
                }


                this.Update("ScreenNameGroupName", this.ScreenNameGroupName);
                this.Update("DefaultGroup", Functions.CBoolToNumber(this.DefaultGroup));    //make it not the default, and then run the process below

                if (this.DefaultGroup)
                {
                    this.MakeDefault();
                }

                return CMM.JSON.jsonWrite(true, this.ScreenNameGroupID.ToString());
                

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
            public void MakeDefault()
            {
                Groups[] groupList = Groups.List();

                //loop through all groups, making them not the default
                for (int counter = 0; counter < groupList.Length; counter++)
                {
                    Groups group = groupList[counter];
                    group.Update("DefaultGroup", 0);    //false
                }

                //now make this one the dfrault
                this.Update("DefaultGroup", 1);    //true
            }
            public static Groups GetDefault()
            {
                Groups[] groupList = Groups.List();
                Groups defaultGroup = new Groups();

                //loop through all groups, making them not the default
                for (int counter = 0; counter < groupList.Length; counter++)
                {
                    Groups group = groupList[counter];
                    if (group.DefaultGroup)
                    {
                        defaultGroup = group;
                        break;
                    }
                }
                return defaultGroup;
            }
            public static ScreenNames.Groups[] List()
            {
                string localFunction = "ScreenNames.Groups.List()";
                DatabaseConnect data = new DatabaseConnect();
                DataTable dt = null;
                ScreenNames.Groups[] theList = null;
                int counter = 0;

                try
                {
                    
                    data.StoredProcedure = "ScreenName_Process";
                    data.AddParam("@Type", "screen-name-group-list");
                    dt = data.GetData(true, localFunction);
                    theList = new ScreenNames.Groups[dt.Rows.Count];
                    foreach (DataRow row in dt.Rows)
                    {
                        theList[counter] = new ScreenNames.Groups();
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
            public static DropDownData[] DropDownList()
            {
                CMM.ScreenNames.Groups[] screenNameList = ScreenNames.Groups.List();
                CMM.DropDownData[] dropDownList = new CMM.DropDownData[screenNameList.Length];

                for (int counter = 0; counter < screenNameList.Length; counter++)
                {
                    dropDownList[counter] = new DropDownData();
                    dropDownList[counter].DropDownValue = screenNameList[counter].ScreenNameGroupID.ToString();
                    dropDownList[counter].DropDownDescription = screenNameList[counter].ScreenNameGroupName;
                }

                return dropDownList;

            }
            public int NumNames()
            {
                ScreenNames[] nameList = ScreenNames.List(this.ScreenNameGroupID);
                return nameList.Length;
            }
        }
       


    }

    
}
