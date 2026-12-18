using System;
using System.Data;

namespace CMM
{
    public class MyIntranet
    {
        public const int MasterTableID = 22;
        

        // public string PageFile = "";
        public int FavoriteID = 0;
        public int PersonnelID = 0;
         public string PageUrl = "";
        public string LinkName = "";
        public string QueryString = "";
        public int PageID = 0;

        public MyIntranet(){  }
        public MyIntranet(int favoriteID = 0)
		{
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;

            try
            {
                
                data.StoredProcedure = "MyIntranet_Processes";
                data.AddParam("@Type", "myintranet-favorite-information");
                data.AddParam("@FavoriteID", favoriteID);
                dt = data.GetData(true, "MyIntranet");

                foreach (DataRow row in dt.Rows)
                {
                    this.LoadRecord(row);
                    break;
                }
            }
            catch (Exception ex)
            {
                Log log = new Log("MyIntranet()", Functions.WebsiteRootLocation());
                log.AddNote("FavoriteID", favoriteID);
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

        public void LoadRecord(DataRow row )
        {

            try
            {
               
                this.FavoriteID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "PersonnelFavoriteID"));
                this.PersonnelID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "PersonnelID"));
                this.PageID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "PageID"));
                //this.PageFile = DatabaseConnect.DataRowField(row, "PageFile");
                this.PageUrl = DatabaseConnect.DataRowField(row, "PageUrl");
                this.QueryString = DatabaseConnect.DataRowField(row, "QueryString");
                this.LinkName = DatabaseConnect.DataRowField(row, "LinkName");
            }
            catch (Exception ex)
            {
                //*****************************************************
                
                //*****************************************************
                Log log = new Log("MyIntranet.LoadRecord", Functions.WebsiteRootLocation());
                log.AddNote("Error", ex.Message);
                log.sendEmail = true;
                log.ErrorLog();
                
            }
        }
        public void Update(string fieldName, object fieldValue, bool trackChanges = false)
        {
            CMM.Data.UpdateField(MyIntranet.MasterTableID, fieldName, this.FavoriteID, fieldValue, trackChanges);
        }
        public static string Update(int favoriteID, string fieldName, object fieldValue, bool trackChanges = false)
        {
            MyIntranet favorite = new MyIntranet(favoriteID);
            favorite.Update(fieldName, fieldValue, trackChanges);
            return CMM.JSON.jsonWrite(true, "success");
        }
        
        public static string Remove(int favoriteID)
        {
            CMM.MyIntranet favorite = new CMM.MyIntranet(favoriteID);
            return favorite.Remove();
        }
         public string Remove()
        {
            DatabaseConnect data = new DatabaseConnect();

            if (this.FavoriteID == 0)
            {
                return CMM.JSON.jsonWrite(false, "Can't remove this favorite");
            }
            try
            {
                
                data.StoredProcedure = "MyIntranet_Processes";
                data.AddParam("@Type", "myintranet-favorite-remove");
                data.AddParam("@FavoriteID", this.FavoriteID);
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
        public string Add()
        {
            DatabaseConnect data = new DatabaseConnect();

            if (string.IsNullOrEmpty(this.LinkName))
            {
                return CMM.JSON.jsonWrite(false, "You need to enter a link name");
            }

            try
            {
                
                data.StoredProcedure = "MyIntranet_Processes";
                data.AddParam("@Type", "myintranet-favorite-add");
                data.AddParam("@PersonnelID", Functions.IntranetUserID());
                data.AddParam("@PageURL", this.PageUrl);
                data.AddParam("@FavoriteName", this.LinkName);
                data.AddParam("@PageID", this.PageID);
                data.AddParam("@FavoritePageParams", this.QueryString);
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
        public static MyIntranet[] List()
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            MyIntranet[] theList = new MyIntranet[0];
            int counter = 0;
            try
            {
                
                data.StoredProcedure = "MyIntranet_Processes";
                data.AddParam("@Type", "myintranet-favorite-list");
                data.AddParam("@PersonnelID", Functions.IntranetUserID());
                dt = data.GetData(true, "MyIntranet.List");
                theList = new MyIntranet[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    theList[counter] = new MyIntranet();
                    theList[counter].LoadRecord(row);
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
