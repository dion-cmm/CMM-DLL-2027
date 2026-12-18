using System;
using System.Data;
using System.Linq;
using static CMM.FileDownloadLog;

namespace CMM
{
    public class AdminPages
    {
        /*************************************************************************/
        private const int MasterTableID = 130;
        /*************************************************************************/

        /*************************************************************************/
        public int PageID = 0;
        public int WebsiteType = 0;
         public string PageFile = "";
         public string PageTitle = "";
         public string HelpInformation = "";
        public int NumVisits = 0;
        public string LastVisitedDate = "";
        public int CriticalMassMediaAppID = 0;

        /*-------------------------------*/
         public string DateAdded = "";
        public string AddedBy = "";
         public string DateRemoved = "";
         public string RemovedBy = "";
        //***********************************************************

        //tracking fields
        public bool NewPage = false;
        public bool PageNotFound = false;


        //***********************************************************
        //Non-DB Field
        //***********************************************************
         public string PageParams = "";
        public string UserMenuItems = "";
        public bool ShowHidden = false;
        public bool ScrollMenu = true;

        //for rendering 1.20.26
        public CMM.FieldDataRendering FieldDataRendering = null;

        /*************************************************************************/

        /*************************************************************************/
        public AdminPages(int pageID)
        {
            this.Load(pageID);
        }
        public AdminPages(string pageFile, int websiteType)
        {
            Load(pageFile, websiteType);
        }
        public AdminPages()
        {
            string pageFile = Functions.ServerVariable("URL");
            Load(pageFile, 0);
        }
        private void Load(string pageFile, int websiteTypeID)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;

            try
            {

                data.StoredProcedure = "AdminPage_Process";
                data.AddParam("@Type", "admin-page-information-by-page");
                data.AddParam("@WebsiteType", websiteTypeID);
                data.AddParam("@PageFile", pageFile);
                dt = data.GetData(true, "Function AdminPages.LoadData");

                foreach (DataRow row in dt.Rows)
                {
                    this.LoadRecord(row);
                    break;
                }
            }
            catch (Exception ex)
            {
                Log log = new Log("AdminPages.LoadData", Functions.WebsiteRootLocation());
                log.AddNote("Page", pageFile);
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
        private void Load(int pageID)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;

            try
            {

                data.StoredProcedure = "AdminPage_Process";
                data.AddParam("@Type", "admin-page-information-by-pageid");
                data.AddParam("@PageID", pageID);
                dt = data.GetData(true, "AdminPages.Load(pageID)");

                foreach (DataRow row in dt.Rows)
                {
                    //*****************************************************
                    //call the function to load the data into the fields
                    //*****************************************************
                    this.LoadRecord(row);
                    break;
                }
            }
            catch (Exception ex)
            {
                Log log = new Log("AdminPages.Load(pageID)", Functions.WebsiteRootLocation());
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
        private void LoadRecord(DataRow row)
        {

            try
            {
                this.PageID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "PageID"));
                this.PageFile = DatabaseConnect.DataRowField(row, "PageFile");
                this.HelpInformation = DatabaseConnect.DataRowField(row, "HelpInformation");
                this.WebsiteType = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "WebsiteType"));

                this.NumVisits = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "NumVisits"));
                this.CriticalMassMediaAppID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "CriticalMassMediaAppID"));
                this.LastVisitedDate = DatabaseConnect.DataRowField(row, "LastVisitedDate");
                this.DateAdded = DatabaseConnect.DataRowField(row, "DateAdded");
                this.AddedBy = DatabaseConnect.DataRowField(row, "AddedBy");
                this.DateRemoved = DatabaseConnect.DataRowField(row, "DateRemoved");
                this.RemovedBy = DatabaseConnect.DataRowField(row, "RemovedBy");
                this.NewPage = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "NewPage"));
                this.PageTitle = DatabaseConnect.DataRowField(row, "PageTitle");
                this.PageNotFound = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "PageNotFound"));
            }
            catch (Exception ex)
            {
                Log log = new Log("AdminPages.LoadRecord", Functions.WebsiteRootLocation());
                log.AddNote("Error", ex.Message);
                log.sendEmail = true;
                log.ErrorLog();
                
            }
        }
        /*************************************************************************/
       
        /*************************************************************************/
        public void Update(string fieldName, object fieldValue, bool trackChanges = false)
        {
            CMM.Data.UpdateField(AdminPages.MasterTableID, fieldName, this.PageID, fieldValue);
        }
        public static void Update(int pageID, string fieldName, object fieldValue, bool trackChanges = false)
        {
            AdminPages page = new AdminPages(pageID);
            page.Update(fieldName, fieldValue, trackChanges);
        }
        public string Add()
        {
            DatabaseConnect data = new DatabaseConnect();

            if (string.IsNullOrEmpty(this.PageFile))
            {
                return CMM.JSON.jsonWrite(false, "You need to enter a page file");
            }

            try
            {

                data.StoredProcedure = "AdminPage_Process";
                data.AddParam("@Type", "admin-page-add");
                data.AddParam("@PageFile", this.PageFile);
                data.AddParam("@WebsiteType", this.WebsiteType);
                data.AddParam("@UserName", Functions.CurrentUser());
                this.PageID = data.NewID(true);
            }
            catch (Exception ex)
            {
                return CMM.JSON.jsonWrite(false, "There was a problem: " + ex.Message);
            }
            finally
            {
                data.Dispose();
            }

            if (this.PageID > 0)
            {
                //        this.Update("WebsiteType", this.WebsiteType);
                return CMM.JSON.jsonWrite(true, this.PageID.ToString());
            }
            else
            {
                return CMM.JSON.jsonWrite(false, "There was a problem Adding Page");
            }

        }
        public static string Remove(int pageID)
        {
            CMM.AdminPages page = new CMM.AdminPages(pageID);
            return page.Remove();
        }
         public string Remove()
        {
            DatabaseConnect data = new DatabaseConnect();

            if (this.PageID == 0)
            {
                return CMM.JSON.jsonWrite(false, "Can't remove this page");
            }

            if (string.IsNullOrEmpty(this.DateRemoved))
            {
                this.Update("DateRemoved", "getdate()");
                this.Update("RemovedBy", Functions.CurrentUser());
            }
            return CMM.JSON.jsonWrite(true, "success");
        }
        public string Update()
        {
            this.Update("PageFile", this.PageFile);
            this.Update("WebsiteType", this.WebsiteType);

            return CMM.JSON.jsonWrite(true, "success");
        }
        /*************************************************************************/

        /*************************************************************************/
        public string Link(string caption = "")
        {
            if (!string.IsNullOrEmpty(caption))
            {
                return CMM.Links.Page(this.PageID, caption);
            }
            else
            {
                return CMM.Links.Page(this.PageID, caption);
            }
        }
        public static AdminPages[] Search(string searchText)
        {
            CMM.AdminPages[] list = null;
            return list;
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
                fieldID = AdminField.GetFieldID(CMM.AdminPages.MasterTableID, fieldName, this.FieldDataRendering.AdminFieldList);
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
            string fieldValue = CMM.AdminField.GetRenderFieldValueDION(this, this.FieldDataRendering, this.PageID, fieldID);

            //***************************************************************
            // Return the value
            //***************************************************************
            return fieldValue;
        }
        #endregion
        //***************************************************************
        //***************************************************************
        public static AdminPages[] List(int websiteType = 0)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            AdminPages[] list = null;
            int counter = 0;

            try
            {

                data.StoredProcedure = "AdminPage_Process";
                data.AddParam("@Type", "admin-page-list");
                data.AddParam("@WebsiteType", websiteType);
                dt = data.GetData(true, "AdminPages.List");
                list = new AdminPages[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    //*****************************************************
                    //call the function to load the data into the fields
                    //*****************************************************
                    AdminPages page = new AdminPages();
                    page.LoadRecord(row);
                    list[counter] = page;
                    counter++;
                }
            }
            catch (Exception ex)
            {
                Log log = new Log("AdminPages.List", Functions.WebsiteRootLocation());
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
        public string FullLink()
        {

            string fullPage = Functions.WebsiteRootLocation() + this.PageFile;
            return fullPage;
        }
         public string PageExists()
        {
            try
            {

                string sitePath = System.Web.Hosting.HostingEnvironment.MapPath("~/");
                string fullPath = sitePath + this.PageFile;
                fullPath = Functions.cmm_replace(fullPath, "/", "\\");
                fullPath = Functions.cmm_replace(fullPath, "\\\\", "\\");

                string replaceWebsite = "";

                switch (this.WebsiteType)
                {
                    case AdminWebsite.WEBSITE_INTRANET:
                        replaceWebsite = "intranet.criticalmassmedia.com";
                        break;
                    case AdminWebsite.WEBSITE_CONNECT:
                        replaceWebsite = "connect.criticalmassmedia.com";
                        break;
                    case AdminWebsite.WEBSITE_PORTAL:
                        replaceWebsite = "portal.criticalmassmedia.com";
                        break;
                }

                if (!String.IsNullOrEmpty(replaceWebsite))
                {
                    fullPath = Functions.cmm_replace(fullPath, "intranet.criticalmassmedia.com", replaceWebsite);
                }

                if (Functions.FileExists(fullPath))
                {
                    return "Yes";
                }
                else

                {
                    return "No";
                }
            }
            catch
            {
                return "Error";
            }


        }
        public string Validate()
        {
            System.Net.WebClient wc = new System.Net.WebClient();
            string host = Functions.ServerVariable("HTTP_HOST");
            string fullPage = this.FullLink();


            try
            {
                byte[] raw = null;
                raw = wc.DownloadData(fullPage);
                string webData = System.Text.Encoding.UTF8.GetString(raw);
            }
            catch (Exception ex)
            {
                return ex.Message;
            }



            return "";
        }




        public static CMM.AdminPages InitializePage_DION_TEST(int pageID, int websiteType = AdminWebsite.WEBSITE_INTRANET)
        {
            string fullPage = "https://dev-blog.research.fm/login.aspx";
            string pageFile = "/login.aspx";
            string host = "dev-blog.research.fm";


            string websiteRootLocation = "https://dev-blog.research.fm/";



//            fullPage = Functions.cmm_replace(fullPage, "dev.criticalmassmedia.com/", "");
            fullPage = Functions.cmm_replace(fullPage, "pc_connect.criticalmassmedia.com/", "connect.criticalmassmedia.com/");
            pageFile = Functions.cmm_replace(pageFile, "pc_connect.criticalmassmedia.com/", "connect.criticalmassmedia.com/");

            if (CMM.Functions.cmm_stringExists(websiteRootLocation, "https://"))
            {
                fullPage = "https://" + host + pageFile;
            }

            CMM.AdminPages page = new CMM.AdminPages(fullPage, websiteType);

            if (page.PageID == 0)
            {

                websiteRootLocation = Functions.cmm_replace(websiteRootLocation, "www.", "");
                fullPage = Functions.cmm_replace(fullPage, websiteRootLocation, "");
                page = new CMM.AdminPages(fullPage, websiteType);
            }

            //*****************************************************
            //make sure we find the page id (if no page id) then it couldn't find it
            //*****************************************************
            if (page.PageID == 0)
            {

                Log log = new Log("AdminPages.InitializePage", Functions.WebsiteRootLocation());
                log.AddNote("Page", fullPage);
                log.AddNote("PageID", pageID);
                log.AddNote("pageFile-", pageFile);
                log.AddNote("websiteType", websiteType);
                log.AddNote("host", host);
                log.AddNote("Error", "isn't configured properly");
                log.sendEmail = true;
                log.ErrorLog();
                //
            }
            else
            {
            }


            return page;
        }

        public static CMM.AdminPages InitializePage(int pageID = 0, string pageParams = "", int websiteType = AdminWebsite.WEBSITE_INTRANET, int userID = 0)
        {
            string pageFile = Functions.ServerVariable("URL"); // /connect.criticalmassmedia.com/index.aspx
            string host = Functions.ServerVariable("HTTP_HOST"); //dev.criticalmassmedia.com
            string fullPage = "http://" + host + pageFile; // http://dev.criticalmassmedia.com/connect.criticalmassmedia.com/index.aspx
            string websiteRootLocation = Functions.WebsiteRootLocation(); //https://dev.criticalmassmedia.com/connect.criticalmassmedia.com/
            bool isMobile = Functions.FormDataBool("IsMobile");
            string queryString = Functions.ServerVariable("QUERY_STRING");


            //https://dev.criticalmassmedia.com/pc_connect.criticalmassmedia.com/my-station/my-station-index.aspx


            fullPage = Functions.cmm_replace(fullPage, "dev.criticalmassmedia.com/", "");
            fullPage = Functions.cmm_replace(fullPage, "pc_connect.criticalmassmedia.com/", "");

            if (CMM.Functions.cmm_stringExists(websiteRootLocation, "https://"))
            {
                fullPage = "https://" + host + pageFile;
            }

            CMM.AdminPages page = new CMM.AdminPages(fullPage, websiteType);

            if (page.PageID == 0)
            {

                websiteRootLocation = Functions.cmm_replace(websiteRootLocation, "www.", "");
                fullPage = Functions.cmm_replace(fullPage, websiteRootLocation, "");
                page = new CMM.AdminPages(fullPage, websiteType);
            }

            //*****************************************************
            //make sure we find the page id (if no page id) then it couldn't find it
            //*****************************************************
            if (page.PageID == 0)
            {

                Log log = new Log("AdminPages.InitializePage", Functions.WebsiteRootLocation());
                log.AddNote("Page", fullPage);
                log.AddNote("PageID", pageID);
                log.AddNote("pageFile-", pageFile);
                log.AddNote("websiteType", websiteType);
                log.AddNote("host", host);
                log.AddNote("queryString", queryString);
                log.AddNote("Error", "isn't configured properly");
                log.sendEmail = true;
                log.ErrorLog();
                //
            }
            else
            {
                //no do the initialize page
                page.InitializePage(pageParams, websiteType, userID, isMobile);
            }


            return page;
        }
        public void InitializePage(string pageParams, int websiteType, int userID = 0, bool isMobile = false)
        {
            //*****************************************************
            //this is generally called from the intranet to get
            //and log page activity
            //*****************************************************

            string userName = "";
            Personnel personnel = null;

            switch (websiteType)
            {
                case AdminWebsite.WEBSITE_INTRANET:
                    if (userID == 0)
                    {
                        userID = Functions.IntranetUserID();
                    }

                    personnel = new CMM.Personnel(userID);
                    userName = personnel.Name;
                    this.GetUserFavorites(userID);
                    break;
                case AdminWebsite.WEBSITE_CONNECT:
                    if (userID == 0)
                    {
                        userID = Functions.ConnectUserID();
                    }

                    personnel = new CMM.Personnel(userID);
                    userName = personnel.Name;
                    break;
                case AdminWebsite.WEBSITE_PORTAL:
                    if (userID == 0)
                    {
                        userID = Portal.GetUserID(false);
                    }
                    personnel = new CMM.Personnel(userID);
                    userName = personnel.Name;
                    break;
            }

            //*****************************************************
            //if we got this far, lets build the link
            //*****************************************************
            this.PageParams = pageParams;

            //*****************************************************
            //update the log
            //*****************************************************
            if (userID != Globals.USER_ADMIN)
            {
                //because of all the testing...don't track when I go to pages

                this.UpdateLog(pageParams, userID, userName);
                this.NumVisits++;
                this.Update("NumVisits", this.NumVisits);
                this.Update("LastVisitedDate", "getdate()");
                //this.Update("IsMobile", Functions.CBoolToNumber(isMobile));
            }


        }
        public void UpdateLog(string pageParms, int userID, string userName)
        {
            string pageName = Functions.cmm_left(Functions.ServerVariable("PATH_INFO"), 250);
            pageName = "https://" + Functions.ServerVariable("HTTP_HOST") + pageName;

            DatabaseConnect data = new DatabaseConnect();

            try
            {


                data.StoredProcedure = "Connect_PageTracker_Process";
                data.AddParam("@Type", "connect-pagetracker-log-add");
                data.AddParam("@personnelname", userName);
                data.AddParam("@pagename", pageName);
                data.AddParam("@pagevariables", pageParms);
                data.AddParam("@PageID", this.PageID);
                data.AddParam("@personnelid", userID);
                data.Execute();
            }
            catch
            { }
            finally
            {
                data.Dispose();
            }


        }
        public void GetUserFavorites(int userID = 0)
        {


            if (userID == 0)
            {
                userID = Functions.IntranetUserID();
            }
            if (userID == 0)
            {
                userID = Functions.ConnectUserID();


            }

            if (userID == 0)
            {
                return;
            }
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;

            try
            {

                data.StoredProcedure = "PersonnelFavorites_Process";
                data.AddParam("@Type", "page-favorite-menu-info");
                data.AddParam("@PersonnelID", userID);
                data.AddParam("@PageID", this.PageID);
                dt = data.GetData(true, "AdminPages.GetUserFavoritates");

                foreach (DataRow row in dt.Rows)
                {
                    this.ShowHidden = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "ShowHidden"));
                    this.ScrollMenu = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "ScrollMenu"));
                    this.UserMenuItems = DatabaseConnect.DataRowField(row, "MenuOrder");
                    break;
                }
            }
            catch
            {

            }
            finally
            {
                dt.Dispose();
                data.Dispose();
            }


        }

        public void GetUserFavoritesConnect(int userID = 0)
        {



            if (userID == 0)
            {
                userID = Functions.ConnectUserID();


            }

            if (userID == 0)
            {
                return;
            }
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;

            try
            {

                data.StoredProcedure = "PersonnelFavorites_Process";
                data.AddParam("@Type", "page-favorite-menu-info");
                data.AddParam("@PersonnelID", userID);
                data.AddParam("@PageID", this.PageID);
                dt = data.GetData(true, "AdminPages.GetUserFavoritates");

                foreach (DataRow row in dt.Rows)
                {
                    this.ShowHidden = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "ShowHidden"));
                    this.ScrollMenu = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "ScrollMenu"));
                    this.UserMenuItems = DatabaseConnect.DataRowField(row, "MenuOrder");
                    break;
                }
            }
            catch
            {

            }
            finally
            {
                dt.Dispose();
                data.Dispose();
            }


        }
        public static string GetUserFavoritesByPageID(int pageID = 0, int userID = 0)
        {
            if (userID == 0)
            {
                userID = Functions.IntranetUserID();
            }
            if (userID == 0)
            {
                userID = Functions.ConnectUserID();
            }
            if (userID == 0)
            {
                return "";
            }

            if (pageID == 0)
            {
                pageID = Functions.cmm_cint(Functions.FormData("PageID"));
            }
            if (pageID == 0)
            {
                return "";
            }

            CMM.AdminPages page = new CMM.AdminPages(pageID);
            page.GetUserFavorites(userID);

            return page.UserMenuItems;

        }

        public static string GetUserFavoritesByPageIDConnect(int pageID = 0, int userID = 0)
        {

            if (userID == 0)
            {
                userID = Functions.ConnectUserID();
            }
            if (userID == 0)
            {
                return "";
            }

            if (pageID == 0)
            {
                pageID = Functions.cmm_cint(Functions.FormData("PageID"));
            }
            if (pageID == 0)
            {
                return "";
            }

            CMM.AdminPages page = new CMM.AdminPages(pageID);
            page.GetUserFavoritesConnect(userID);

            return page.UserMenuItems;

        }
        public static string SaveUserFavorites(int pageID = 0, string newMenuItem = "")
        {
            string menuOptions = "";

            int userID = Functions.IntranetUserID();




            if (pageID == 0)
            {
                pageID = Functions.cmm_cint(Functions.FormData("PageID"));
            }

            if (string.IsNullOrEmpty(newMenuItem))
            {
                newMenuItem = Functions.FormData("MenuItem");
            }

            //if we don't have values, move on
            if ((pageID == 0) | (userID == 0) | (string.IsNullOrEmpty(newMenuItem)))
            {
                return CMM.JSON.jsonWrite(false, "Nothing To add");
            }

            CMM.AdminPages page = new CMM.AdminPages(pageID);
            page.GetUserFavorites(userID);

            menuOptions = page.UserMenuItems;
            if (!string.IsNullOrEmpty(menuOptions))
            {
                menuOptions += ",";
            }

            menuOptions += newMenuItem;

            AdminPages.UserSettings userSetting = new AdminPages.UserSettings(userID, pageID);

            if (userSetting.MenuOptionID == 0)
            {
                CMM.AdminPages.UserSettings.Add(pageID);
                userSetting = new AdminPages.UserSettings(userID, pageID);
            }
            userSetting.Update("MenuOrder", menuOptions);

            return CMM.JSON.jsonWrite(true, "success");

        }
        public static string SaveUserFavoritesConnect(int pageID = 0, string newMenuItem = "")
        {
            string menuOptions = "";

            int userID = Functions.ConnectUserID();




            if (pageID == 0)
            {
                pageID = Functions.cmm_cint(Functions.FormData("PageID"));
            }

            if (string.IsNullOrEmpty(newMenuItem))
            {
                newMenuItem = Functions.FormData("MenuItem");
            }

            //if we don't have values, move on
            if ((pageID == 0) | (userID == 0) | (string.IsNullOrEmpty(newMenuItem)))
            {
                return CMM.JSON.jsonWrite(false, "Nothing To add");
            }

            CMM.AdminPages page = new CMM.AdminPages(pageID);
            page.GetUserFavoritesConnect(userID);

            menuOptions = page.UserMenuItems;
            if (!string.IsNullOrEmpty(menuOptions))
            {
                menuOptions += ",";
            }

            menuOptions += newMenuItem;

            AdminPages.UserSettings userSetting = new AdminPages.UserSettings(userID, pageID);

            if (userSetting.MenuOptionID == 0)
            {
                CMM.AdminPages.UserSettings.Add(pageID);
                userSetting = new AdminPages.UserSettings(userID, pageID);
            }
            userSetting.Update("MenuOrder", menuOptions);

            return CMM.JSON.jsonWrite(true, "success");

        }
        public static string RemoveUserFavorites(int pageID = 0, string removeMenuItem = "")
        {
            string menuOptions = "";

            int userID = Functions.IntranetUserID();

            if (pageID == 0)
            {
                pageID = Functions.cmm_cint(Functions.FormData("PageID"));
            }

            if (string.IsNullOrEmpty(removeMenuItem))
            {
                removeMenuItem = Functions.FormData("MenuItem");
            }

            //if we don't have values, move on
            if ((pageID == 0) | (userID == 0) | (string.IsNullOrEmpty(removeMenuItem)))
            {
                return CMM.JSON.jsonWrite(false, "Nothing to remove");
            }

            CMM.AdminPages page = new CMM.AdminPages(pageID);

            AdminPages.UserSettings userSetting = new AdminPages.UserSettings(userID, pageID);
            menuOptions = userSetting.MenuOrder;
            string[] listMenuOptions = Functions.Split(menuOptions, ",");
            string newMenuOptions = "";

            for (int counter = 0; counter < listMenuOptions.Length; counter++)
            {
                string tempItem = listMenuOptions[counter];
                if (!string.IsNullOrEmpty(tempItem))
                {
                    //if we want to keep it
                    if (tempItem != removeMenuItem)
                    {
                        if (!string.IsNullOrEmpty(newMenuOptions))
                        {
                            newMenuOptions += ",";
                        }
                        newMenuOptions += tempItem;
                    }
                }
            }

            userSetting.Update("MenuOrder", newMenuOptions);
            return CMM.JSON.jsonWrite(true, "success");
        }

        public static string RemoveUserFavoritesConnect(int pageID = 0, string removeMenuItem = "")
        {
            string menuOptions = "";

            int userID = Functions.ConnectUserID();

            if (pageID == 0)
            {
                pageID = Functions.cmm_cint(Functions.FormData("PageID"));
            }

            if (string.IsNullOrEmpty(removeMenuItem))
            {
                removeMenuItem = Functions.FormData("MenuItem");
            }

            //if we don't have values, move on
            if ((pageID == 0) | (userID == 0) | (string.IsNullOrEmpty(removeMenuItem)))
            {
                return CMM.JSON.jsonWrite(false, "Nothing to remove");
            }

            CMM.AdminPages page = new CMM.AdminPages(pageID);

            AdminPages.UserSettings userSetting = new AdminPages.UserSettings(userID, pageID);
            menuOptions = userSetting.MenuOrder;
            string[] listMenuOptions = Functions.Split(menuOptions, ",");
            string newMenuOptions = "";

            for (int counter = 0; counter < listMenuOptions.Length; counter++)
            {
                string tempItem = listMenuOptions[counter];
                if (!string.IsNullOrEmpty(tempItem))
                {
                    //if we want to keep it
                    if (tempItem != removeMenuItem)
                    {
                        if (!string.IsNullOrEmpty(newMenuOptions))
                        {
                            newMenuOptions += ",";
                        }
                        newMenuOptions += tempItem;
                    }
                }
            }

            userSetting.Update("MenuOrder", newMenuOptions);
            return CMM.JSON.jsonWrite(true, "success");
        }
        public string BuildFavoriteOption(string menuItem = "", string location = "main", string onClick = "", string optionText = "", string specificUsersOnly = "")
        {
            string link = "";
            bool buildLink = false;
            int userID = Functions.IntranetUserID();

            if (string.IsNullOrEmpty(specificUsersOnly))
            {
                buildLink = true;
            }
            else
            {
                string[] userList = Functions.Split(specificUsersOnly, ",");
                for (int counter = 0; counter < userList.Length; counter++)
                {
                    int tempUserID = Functions.cmm_cint(userList[counter]);

                    if ((tempUserID > 0) & (tempUserID == userID))
                    {
                        buildLink = true;
                        break;
                    }
                }
            }

            if (buildLink)
            {
                switch (location)
                {
                    case "main":
                        link = "<li class=\"nav-item\" role=\"menuitem\" id=\"" + menuItem + "\"onMouseOver=\"menuOptions('main','" + menuItem + "','show');\" ";
                        link += "onMouseOut=\"menuOptions('main','" + menuItem + "', 'hide');\">";
                        link += "     <a class=\"nav-link nav-link-page pointer\"> ";
                        link += "          <span id=\"" + menuItem + "_Link\">";
                        link += "               <span onclick=\"" + onClick + "\">" + optionText + "</span>";
                        link += "          </span>";
                        link += "          <span id=\"" + menuItem + "_Items\">";
                        link += "               <span class=\"float-end bi bi-heart-fill\" id=\"" + menuItem + "_MakeFavorite\" style=\"display:none;\" onClick=\"menuOptions('" + location + "','" + menuItem + "', 'save');\"></span><span class=\"bi bi-eye-fill\" style=\"display: none;\"></span><span class=\"bi bi-eye-slash-fill\" title=\"hide from menu\" style=\"display: none;\"></span>";
                        link += "          </span>";
                        link += "     </a>";
                        link += "</li>";
                        break;
                    case "favorite":
                        link = "<li class=\"nav-item\" role=\"menuitem\" id=\"" + menuItem + "_Favorite\" onmouseover=\"menuOptions('favorite','" + menuItem + "', 'show');\" onmouseout=\"menuOptions('favorite','" + menuItem + "', 'hide');\">";
                        link += "<a class=\"nav-link nav-link-page pointer\"><span id=\"" + menuItem + "_FavoriteItems\"></span><span class=\"float-end bi bi-trash\" id=\"" + menuItem + "_RemoveFavorite\" style=\"display: none;\" onclick=\"menuOptions('favorite','" + menuItem + "', 'remove');\"></span></span></a></li>";
                        break;
                }
            }

            return link;
        }
        public string BuildFavoriteOptionConnect(string menuItem = "", string location = "main", string onClick = "", string optionText = "", string specificUsersOnly = "")
        {
            string link = "";
            bool buildLink = false;
            int userID = Functions.ConnectUserID();

            if (string.IsNullOrEmpty(specificUsersOnly))
            {
                buildLink = true;
            }
            else
            {
                string[] userList = Functions.Split(specificUsersOnly, ",");
                for (int counter = 0; counter < userList.Length; counter++)
                {
                    int tempUserID = Functions.cmm_cint(userList[counter]);

                    if ((tempUserID > 0) & (tempUserID == userID))
                    {
                        buildLink = true;
                        break;
                    }
                }
            }

            if (buildLink)
            {
                switch (location)
                {
                    case "main":
                        link = "<div class=\"d-grid gap-2\">";
                        link += "     <div class=\"menuItemSearch btn btn-cmm-app-link \" id=\"" + menuItem + "\" onclick=\"" + onClick + "\">" + optionText;
                        link += "     </div>";
                        link += "</div>";
                        break;
                    case "favorite":
                        link = "<div class=\"d-grid gap-2\">";
                        link += "     <span role=\"menuitem\" id=\"" + menuItem + "_Favorite\" onmouseover=\"menuOptions('favorite','" + menuItem + "', 'show');\" onmouseout=\"menuOptions('favorite','" + menuItem + "', 'hide');\">";
                        link += "     <a class=\"btn btn-cmm-white  \"><span id=\"" + menuItem + "_FavoriteItems\"></span><span class=\"float-end bi bi-trash\" id=\"" + menuItem + "_RemoveFavorite\" style=\"display: none;\" onclick=\"menuOptions('favorite','" + menuItem + "', 'remove', " + this.PageID + ");\"></span></span></a></li>";
                        link = "</div>";
                        break;
                }
            }

            return link;
        }

        public string BuildFavoriteOptionConnectV2(int criticalMassMediaAppID, string onClick = "")
        {
            string link = "";
            int userID = Functions.ConnectUserID();
            CMM.CriticalMassMediaApp cmmApp = new CriticalMassMediaApp(criticalMassMediaAppID);

            string toolTipOption = "";

            string appTitle = cmmApp.ConnectAppTitle;
            if (cmmApp.TestingMode)
            {
                appTitle += "<br>(TESTING MODE)";
            }
            link = "<div class=\"d-grid gap-2\">";
            link += "<div class=\"menuItemSearch btn btn-cmm-app-link  \"" +  toolTipOption + " id=\"cmmApp" + cmmApp.CriticalMassMediaAppID + "\" onclick=\"" + onClick + "\">" + appTitle;
            link += "</div>";
            link += "</div>";

            return link;
        }
        public static string BuildFavoriteOptionConnectV4(int criticalMassMediaAppID, bool allowFavorite = true)
        {
            string link = "";
            int userID = Functions.ConnectUserID();

            //Get the APPLICATION settings
            #region
            CMM.CriticalMassMediaApp cmmApp = new CriticalMassMediaApp(criticalMassMediaAppID);
            string webSite = cmmApp.RedirectWebPage;
            string appTitle = cmmApp.ConnectAppTitle;
            if (cmmApp.TestingMode)
            {
                appTitle += "<br>(TESTING MODE)";
            }
            #endregion

            //if it's a testing server, we want to put the "dev" in front
            #region
            bool testingServer = Functions.DebugStatus();
            if (testingServer)
            {
                webSite = Functions.cmm_replace(webSite, "https://connect.criticalmassmedia.com/", "https://dev.criticalmassmedia.com/connect.criticalmassmedia.com/");
                webSite = Functions.cmm_replace(webSite, "https://intranet.criticalmassmedia.com/", "https://dev.criticalmassmedia.com/intranet.criticalmassmedia.com/");
            }
            #endregion


            if (allowFavorite)
            {
                link = "<div onMouseOut=\"$('#show-favorite-app-" + criticalMassMediaAppID + "').hide()\">";
                link += "     <div class=\"app-center-div\" onMouseOver=\"$('#show-favorite-app-" + criticalMassMediaAppID + "').show();\">";
                link += "          <div class=\"d-grid gap-2\">";
                link += "               <div class=\"text-start cmm-app-favorite-link\" onMouseOver=\"$('#show-favorite-app-" + criticalMassMediaAppID + "').show();\" >";
                link += "                    <span id=\"show-favorite-app-" + criticalMassMediaAppID + "\" style=\"display: none\">";
                link += "                         <span class=\"bi bi-heart-fill pointer\" onClick=\"manageFavoriteApp(" + criticalMassMediaAppID + ", 'add-favorite');\">";
                link += "                         </span>";
                link += "                    </span>&nbsp;";
                link += "               </div>";
            }
            else
            {
                link = "<div onMouseOut=\"$('#show-delete-favorite-app-" + criticalMassMediaAppID + "').hide()\">";
                link += "     <div class=\"app-center-div\" onMouseOver=\"$('#show-delete-favorite-app-" + criticalMassMediaAppID + "').show();\">";
                link += "          <div class=\"d-grid gap-2\">";
                link += "               <div class=\"text-start cmm-app-delete-favorite-link\" onMouseOver=\"$('#show-delete-favorite-app-" + criticalMassMediaAppID + "').show();\" >";
                link += "                    <span id=\"show-delete-favorite-app-" + criticalMassMediaAppID + "\" style=\"display: none\">";
                link += "                         <span class=\"bi bi-heart-fill pointer\" onClick=\"manageFavoriteApp(" + criticalMassMediaAppID + ", 'remove-favorite');\">";
                link += "                         </span>";
                link += "                    </span>&nbsp;";
                link += "               </div>";
            }


           
            link += "               <div class=\"menuItemSearch btn btn-cmm-app-link\" id=\"cmmApp" + cmmApp.CriticalMassMediaAppID + "\" onclick=\"GoToLink('" + webSite + "')\">" + appTitle;
            link += "               </div>";
            link += "          </div>";
            link += "     </div>";
            link += "</div>";

            return link;
        }
        public string BuildFavoriteOptionConnectV3(int criticalMassMediaAppID, string onClick = "")
        {
            string link = "";
            int userID = Functions.ConnectUserID();
            bool testingServer = Functions.DebugStatus();

            CMM.CriticalMassMediaApp cmmApp = new CriticalMassMediaApp(criticalMassMediaAppID);
            string webSite = cmmApp.RedirectWebPage;

           


            string appTitle = cmmApp.ConnectAppTitle;
            if (cmmApp.TestingMode)
            {
                appTitle += "<br>(TESTING MODE)";
            }

            link = "<div onMouseOut=\"$('#show-favorite-app-" + criticalMassMediaAppID + "').hide()\">";
            link +=      "<div class=\"app-center-div\" onMouseOver=\"$('#show-favorite-app-" + criticalMassMediaAppID + "').show();\">";
            link +=           "<div class=\"d-grid gap-2\">";
            link +=                "<div class=\"text-start cmm-app-favorite-link\" onMouseOver=\"$('#show-favorite-app-" + criticalMassMediaAppID + "').show();\" >";
            link +=                     "<span id=\"show-favorite-app-" + criticalMassMediaAppID + "\" style=\"display: none\">";
            link +=                          "<span class=\"bi bi-heart-fill pointer\" onClick=\"addFavorite(" + criticalMassMediaAppID + ");\">";
            link +=                          "</span>";
            link +=                     "</span>&nbsp;";
            link +=                "</div>";
            link +=                "<div class=\"menuItemSearch btn btn-cmm-app-link\" id=\"cmmApp" + cmmApp.CriticalMassMediaAppID + "\" onclick=\"" + onClick + "\">" + appTitle;
            link +=                "</div>";
            link +=           "</div>";
            link +=       "</div>";
            link += "</div>";

            return link;
        }
        public string BuildFavoriteOptionConnectV3Big(int criticalMassMediaAppID, string onClick = "")
        {
            string link = "";
            int userID = Functions.ConnectUserID();
            CMM.CriticalMassMediaApp cmmApp = new CriticalMassMediaApp(criticalMassMediaAppID);

            string toolTipOption = "";

            string appTitle = cmmApp.ConnectAppTitle;
            if (cmmApp.TestingMode)
            {
                appTitle += "<br>(TESTING MODE)";
            }
            link = "<div class=\"d-grid gap-2\">";
            link += "<div class=\"menuItemSearch btn btn-cmm-app-link-v3\" id=\"cmmApp" + cmmApp.CriticalMassMediaAppID + "\" onclick=\"" + onClick + "\">" + appTitle;
            link += "</div>";
            link += "</div>";

            return link;
        }



        public static string BuildFavoriteOption(int pageID = 0, string menuItem = "", string location = "")
        {
            if (pageID == 0)
            {
                pageID = Functions.cmm_cint(Functions.FormData("PageID"));
            }
            if (pageID == 0)
            {
                return "";
            }

            if (string.IsNullOrEmpty(menuItem))
            {
                menuItem = Functions.FormData("MenuItem");
            }

            if (string.IsNullOrEmpty(location))
            {
                location = Functions.FormData("Location");
            }

            CMM.AdminPages page = new CMM.AdminPages(pageID);
            page.GetUserFavorites();


            return page.BuildFavoriteOption(menuItem, location);

        }
        public static string BuildFavoriteOptionConnect(int pageID = 0, string menuItem = "", string location = "")
        {
            if (pageID == 0)
            {
                pageID = Functions.cmm_cint(Functions.FormData("PageID"));
            }
            if (pageID == 0)
            {
                return "";
            }

            if (string.IsNullOrEmpty(menuItem))
            {
                menuItem = Functions.FormData("MenuItem");
            }

            if (string.IsNullOrEmpty(location))
            {
                location = Functions.FormData("Location");
            }

            CMM.AdminPages page = new CMM.AdminPages(pageID);
            page.GetUserFavoritesConnect();


            return page.BuildFavoriteOptionConnect(menuItem, location);

        }
        public static string SendFeedback()
        {
            CMM.Email email = new CMM.Email(CMM.Email.INTRANET, 0);
            CMM.AdminPages page = null;

            int pageID = Functions.cmm_cint(Functions.FormData("PageID"));
            page = new CMM.AdminPages(pageID);

            string message = "";

            email.To = CMM.Globals.MASTER_EMAIL;
            email.Subject = "Intranet Page Feedback";

            message = "<strong>PageID:</strong> " + pageID + "<br>";
            message += "<strong>Url:</strong> " + page.PageFile + "<br>";
            message += "<strong>From:</strong> " + Functions.CurrentUser() + "<br><br>";
            message += "<strong>Feedback:</strong> <br>" + Functions.cmm_text(Functions.FormData("Feedback"));
            email.Message = message;
            email.Send();

            return CMM.JSON.jsonWrite(true, "Email has been sent to " + Globals.USER_ADMIN_NAME + "...Press the X to close the pop up");
        }
        public string BuildSearchFavoriteMenuCard()
        {

            string menuPanel = "";

            menuPanel = "";
            menuPanel += "<input type=\"hidden\" id=\"PageID\" value=\"" + this.PageID + "\">";
            menuPanel += "<div class=\"card card-cmm\">";
            menuPanel += "     <div class=\"card-header text-center\">Page Favorites</div>";
            menuPanel += "     <div class=\"card-body\">";
            menuPanel += "          <ul class=\"nav flex-column\" id=\"favoritePanel\">";
            menuPanel += "          </ul>";
            menuPanel += "     </div>";
            menuPanel += "</div>";
            menuPanel += "<br>";

            return menuPanel;

        }
        public string WriteOutDocumentList(bool newSite = false)
        {
            AdminDocuments[] documentList = AdminDocuments.List();
            string documentWrite = "";

            for (int counter = 0; counter < documentList.Length; counter++)
            {
                AdminDocuments document = documentList[counter];

                documentWrite += this.BuildFavoriteOption("optionDocument" + document.DocumentID, "main", "GoToLink('" + CMM.Links.DocumentLink(document.FileName) + "', 'blank');", document.FileDescription);
            }

            return documentWrite;
        }
        public string WritePageTitle()
        {
            if (string.IsNullOrEmpty(this.PageTitle))
            {
                return "No Page Title. Contact " + Globals.USER_ADMIN_NAME + ".  PageID: " + this.PageID;
            }
            return this.PageTitle;
        }

        public string WritePageHeader(string stringFind = "", string stringReplace = "")
        {
            string pageHeader = "";

            string pageHeaderText = this.WritePageTitle();

            if (!string.IsNullOrEmpty(stringFind))
            {
                pageHeaderText = Functions.cmm_replace(pageHeaderText, stringFind, stringReplace);
            }

            pageHeader = "<div class=\"row\">";
            pageHeader += "<div class=\"col-12\">";
            pageHeader += "<div class=\"page-header\">" + pageHeaderText + "</div>";
            pageHeader += "<div class=\"page-information\">" + this.HelpInformation + "</div>";
            pageHeader += "</div>";
            pageHeader += "</div>";
            pageHeader += "<hr>";

            return pageHeader;

        }
        /*************************************************************************/


        public static void CleanUp()
        {
            int numMonths = Functions.cmm_cint(GlobalSettings.GetValue(248));

            DatabaseConnect data = new DatabaseConnect();
            try
            {

                data.StoredProcedure = "AdminPage_Process";
                data.AddParam("@Type", "admin-page-cleanup");
                data.AddParam("@NumMonths", numMonths);
                data.Execute();
            }
            catch
            {

            }
            finally
            {
                data.Dispose();
            }
        }

        public class UserSettings
        {
            private int MasterTableID = 114;

            public int MenuOptionID = 0;
            public int PersonnelID = 0;
            public int PageID = 0;
             public string MenuOrder = "";
             public string HideOptions = "";
            public bool ShowHidden = false;
            public bool ScrollMenu = false;

            public UserSettings() { }
            public UserSettings(int menuOptionID)
            {
                this.LoadByMenuOptionID(menuOptionID);
            }
            public UserSettings(int userID, int pageID)
            {
                this.Load(userID, pageID);
            }
            private void LoadByMenuOptionID(int menuOptionID)
            {
                DatabaseConnect data = new DatabaseConnect();
                DataTable dt = null;
                int userID = Functions.IntranetUserID();

                try
                {

                    data.StoredProcedure = "PersonnelFavorites_Process";
                    data.AddParam("@Type", "page-favorite-menu-info-by-menuoptionid");
                    data.AddParam("@MenuOptionID", menuOptionID);
                    dt = data.GetData(true, "AdminPages.Load(pageID)");
                    foreach (DataRow row in dt.Rows)
                    {
                        this.LoadRecord(row);
                        break;
                    }
                }
                catch (Exception ex)
                {
                    Log log = new Log("AdminPages.Load(pageID)", Functions.WebsiteRootLocation());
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
            private void Load(int userID, int pageID)
            {
                DatabaseConnect data = new DatabaseConnect();
                DataTable dt = null;

                try
                {

                    data.StoredProcedure = "PersonnelFavorites_Process";
                    data.AddParam("@Type", "page-favorite-menu-info");
                    data.AddParam("@PageID", pageID);
                    data.AddParam("@PersonnelID", userID);
                    dt = data.GetData(true, "AdminPages.Load(pageID)");
                    foreach (DataRow row in dt.Rows)
                    {
                        this.LoadRecord(row);
                        break;
                    }
                }
                catch (Exception ex)
                {
                    Log log = new Log("AdminPages.Load(pageID)", Functions.WebsiteRootLocation());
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
            private void LoadRecord(DataRow row)
            {

                try
                {
                    this.MenuOptionID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "MenuOptionID"));
                    this.PageID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "PageID"));
                    this.PersonnelID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "PersonnelID"));
                    this.MenuOrder = DatabaseConnect.DataRowField(row, "MenuOrder");
                    this.HideOptions = DatabaseConnect.DataRowField(row, "HideOptions");
                    this.ShowHidden = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "ShowHidden"));
                    this.ScrollMenu = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "ScrollMenu"));
                }
                catch (Exception ex)
                {
                    Log log = new Log("AdminPages.LoadRecord", Functions.WebsiteRootLocation());
                    log.AddNote("Error", ex.Message);
                    log.sendEmail = true;
                    log.ErrorLog();
                    
                }
            }

            //++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++             
            public void Update(string fieldName, object fieldValue, bool trackChanges = false)
            {
                CMM.Data.UpdateField(this.MasterTableID, fieldName, this.MenuOptionID, fieldValue);
            }
            public static void Update(int menuOptionID, string fieldName, object fieldValue, bool trackChanges = false)
            {
                AdminPages.UserSettings userSetting = new AdminPages.UserSettings(menuOptionID);
                userSetting.Update(fieldName, fieldValue, trackChanges);
            }
            public static void Update()
            {
                int userID = Functions.IntranetUserID();
                int pageID = Functions.cmm_cint(Functions.FormData("PageID"));
                string fieldName = Functions.FormData("FieldName");
                string fieldValue = Functions.FormData("FieldValue");

                AdminPages.UserSettings userSetting = new AdminPages.UserSettings(userID, pageID);
                if (userSetting.MenuOptionID == 0)
                {
                    AdminPages.UserSettings.Add(pageID);
                    userSetting = new AdminPages.UserSettings(userID, pageID);
                }

                userSetting.Update(fieldName, fieldValue);



            }
            public static void Add(int pageID)
            {
                DatabaseConnect data = new DatabaseConnect();
                int userID = Functions.IntranetUserID();
                try
                {

                    data.StoredProcedure = "PersonnelFavorites_Process";
                    data.AddParam("@Type", "page-add");
                    data.AddParam("@PersonnelID", userID);
                    data.AddParam("@PageID", pageID);
                    data.Execute();
                }
                catch
                {
                }
                finally
                {
                    data.Dispose();
                }
            }
        }

        public class VisitLog
        {

            public int PageLogID = 0;
            public int PersonnelID = 0;
            public int PageID = 0;
             public string Name = "";
             public string PageName = "";
             public string PageVariables = "";
            //*DELETE  public string PageFile = "";
            //*DELETE public stringUserAgent = "";
             public string PageDateTimeVisited = null;

            public bool ValidRecord = false;

            public VisitLog() { }
            public void LoadRecord(DataRow row, string function)
            {

                try
                {
                    this.PageLogID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "PageLogID", function));
                    this.PersonnelID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "PersonnelID", function));
                    this.PageID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "PageID", function));
                    this.Name = DatabaseConnect.DataRowField(row, "Name", function);
                    this.PageName = DatabaseConnect.DataRowField(row, "PageName", function);
                    this.PageVariables = DatabaseConnect.DataRowField(row, "PageVariables", function);
                    this.PageDateTimeVisited = DatabaseConnect.DataRowField(row, "PageDateTimeVisited", function);


                }
                catch (Exception ex)
                {
                    Log log = new Log(function, Functions.WebsiteRootLocation());
                    log.AddNote("Error", ex.Message);
                    log.sendEmail = true;
                    log.ErrorLog();
                    
                }
            }

            public static VisitLog[] PageVisitLog(int pageID)
            {
                DatabaseConnect data = new DatabaseConnect();
                DataTable dt = null;
                VisitLog[] theList = null;
                int counter = 0;
                string localFunction = "AdminPages.VisitLog.PageVisitLog";

                try
                {

                    data.StoredProcedure = "AdminPage_Process";
                    data.AddParam("@Type", "admin-page-views");
                    data.AddParam("@PageID", pageID);
                    dt = data.GetData(true, localFunction);
                    theList = new VisitLog[dt.Rows.Count];

                    foreach (DataRow row in dt.Rows)
                    {
                        theList[counter] = new VisitLog();
                        theList[counter].LoadRecord(row, localFunction);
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

                return theList;

            }


            public static VisitLog[] FilterNumberOfDays(VisitLog[] logList, int numDays)
            {
                if (numDays == 0)
                {
                    return logList;
                }

                string todaysDate = Functions.Today();

                for (int counter = 0; counter < logList.Length; counter++)
                {
                    VisitLog log = logList[counter];
                    log.ValidRecord = false;

                    int dateDiff = Functions.cmm_dateDiff(todaysDate, log.PageDateTimeVisited);
                    if (dateDiff <= numDays)
                    {
                        log.ValidRecord = true;
                    }
                }

                logList = Array.FindAll(logList, x => x.ValidRecord == true);
                return logList;
            }

            public static VisitLog[] FilterByUserID(VisitLog[] logList, int personnelID)
            {

                //create a seperate filter
                VisitLog[] filteredLogLlist = Array.FindAll(logList, x => x.PageLogID > 0);


                for (int counter = 0; counter < filteredLogLlist.Length; counter++)
                {
                    VisitLog log = filteredLogLlist[counter];
                    log.ValidRecord = false;

                    if (log.PersonnelID == personnelID)
                    {
                        log.ValidRecord = true;
                    }
                }

                filteredLogLlist = Array.FindAll(filteredLogLlist, x => x.ValidRecord == true);
                return filteredLogLlist;
            }

            public static string MostRecentDate(VisitLog[] visitLog, int personnelID)
            {
                string mostRecentDate = "";

                VisitLog[] filteredList = Array.FindAll(visitLog, x => x.PersonnelID == personnelID);

                filteredList = filteredList.OrderByDescending(a => a.PageLogID).ToList().ToArray();

                if (filteredList.Length > 0)
                {
                    mostRecentDate = filteredList[0].PageDateTimeVisited;
                }
                return mostRecentDate;
            }


        }

        public class SummaryVisitLog
        {
            public int PersonnelID = 0;
            public int NumVisits = 0;
            public string FirstVisit = "";
            public string LastVisit = "";

            public string Name = "";

            public SummaryVisitLog() { }
            public void LoadRecord(DataRow row, string function)
            {

                try
                {
                   
                    this.PersonnelID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "PersonnelID", function));
                    this.NumVisits = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "NumVisits", function));
                    this.FirstVisit = DatabaseConnect.DataRowField(row, "FirstVisit", function);
                    this.LastVisit = DatabaseConnect.DataRowField(row, "LastVisit", function);
                    this.Name = DatabaseConnect.DataRowField(row, "Name", function);
                }
                catch (Exception ex)
                {
                    Log log = new Log(function, Functions.WebsiteRootLocation());
                    log.AddNote("Error", ex.Message);
                    log.sendEmail = true;
                    log.ErrorLog();

                }
            }

            public static SummaryVisitLog[] PageVisitLog(int pageID, string startDate)
            {
                DatabaseConnect data = new DatabaseConnect();
                DataTable dt = null;
                SummaryVisitLog[] theList = null;
                int counter = 0;
                string localFunction = "AdminPages.SummaryVisitLog.PageVisitLog";

                try
                {

                    data.StoredProcedure = "AdminPage_Process";
                    data.AddParam("@Type", "admin-page-views-summary");
                    data.AddParam("@PageID", pageID);
                    data.AddParam("@StartDate", startDate);
                    dt = data.GetData(true, localFunction);
                    theList = new SummaryVisitLog[dt.Rows.Count];

                    foreach (DataRow row in dt.Rows)
                    {
                        theList[counter] = new SummaryVisitLog();
                        theList[counter].LoadRecord(row, localFunction);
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

                return theList;

            }
        }
    }
}
