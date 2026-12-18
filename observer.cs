using System;
using System.Data;
namespace CMM
{
    public class Observer
    {

        #region
        public const int MasterTableID = 253;


        public int ObserverID = 0;
        public int SalesOrderID = 0;
        public int PersonnelID = 0;
         public string DateAdded = "";
        public string AddedBy = "";
         public string DateRemoved = "";
         public string RemovedBy = "";
        public int NumLogins = 0;
        public string LastLogin = "";

        public Observer() { }
        public Observer(int observerID)
        {
            string localFunction = "Observer()";
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;

            try
            {
                data.StoredProcedure = "Observer_Process";
                data.AddParam("@Type", "observer-information");
                data.AddParam("@ObserverID", observerID);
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
                this.ObserverID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "ObserverID"));
                this.SalesOrderID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "SalesOrderID"));
                this.PersonnelID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "PersonnelID"));
                this.DateAdded = DatabaseConnect.DataRowField(row, "DateAdded");
                this.AddedBy = DatabaseConnect.DataRowField(row, "AddedBy");
                this.DateRemoved = DatabaseConnect.DataRowField(row, "DateRemoved");
                this.RemovedBy = DatabaseConnect.DataRowField(row, "RemovedBy");
                this.NumLogins = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "NumLogins"));
                this.LastLogin = DatabaseConnect.DataRowField(row, "LastLogin");
            }
            catch (Exception ex)
            {
                Log log = new Log("Observer.LoadRecord", Functions.WebsiteRootLocation());
                log.AddNote("Error", ex.Message);
                log.sendEmail = true;
                log.ErrorLog();
                
            }
        }
     

        public static Observer[] List(int salesOrderID)
        {
            string localFunction = "Observer.List()";
            int numRows = 0;
            int counter = 0;
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            Observer[] theList = new Observer[0];

            try
            {

                data.StoredProcedure = "Observer_Process";
                data.AddParam("@Type", "observer-list");
                data.AddParam("@SalesOrderID", salesOrderID);
                dt = data.GetData(true, localFunction);
                numRows = dt.Rows.Count;
                theList = new Observer[numRows];
                foreach (DataRow row in dt.Rows)
                {
                    theList[counter] = new Observer();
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
      
        public void Update(string fieldName, object fieldValue, bool trackChanges = false)
        {
            CMM.Data.UpdateField(CMM.Observer.MasterTableID, fieldName, this.ObserverID, fieldValue, trackChanges);
        }
        public static string Update(int observerID, string fieldName, object fieldValue, bool trackChanges = false)
        {
            Observer observer = new Observer(observerID);
            observer.Update(fieldName, fieldValue, trackChanges);
            return CMM.JSON.jsonWrite(true, "success");
        }
        public string Add()
        {
            string localFunction = "Observer.Add()";
      
            if (this.PersonnelID == 0)
            {
                return CMM.JSON.jsonWrite(false, "Please select a name");
            }
            
            DatabaseConnect data = new DatabaseConnect();

            try
            {

                data.StoredProcedure = "Observer_Process";
                data.AddParam("@Type", "observer-add");
                data.AddParam("@SalesOrderID", this.SalesOrderID);
                data.AddParam("@PersonnelID", this.PersonnelID);
                this.ObserverID = data.NewID(true);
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

            return CMM.JSON.jsonWrite(true, "success");
            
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

        public static string UpdateLogin(int personnelID, int salesOrderID)
        {
            string localFunction = "Observer.UpdateLogin()";

            if ((personnelID == 0) || (salesOrderID == 0))
            {
                return CMM.JSON.jsonWrite(false, "Please select a name");
            }

            DatabaseConnect data = new DatabaseConnect();

            try
            {

                data.StoredProcedure = "Observer_Process";
                data.AddParam("@Type", "observer-update-login");
                data.AddParam("@SalesOrderID", salesOrderID);
                data.AddParam("@PersonnelID", personnelID);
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

            return CMM.JSON.jsonWrite(true, "success");

        }

        public static Observer[] AffectedByPersonnel(int personnelID = 0)
        {
            DatabaseConnect data = new DatabaseConnect();
            System.Data.DataTable dt = null;
            Observer[] theList = null;
            int counter = 0;
            string localFunction = "Observer.AffectedByPersonnel";
            try
            {
                data.StoredProcedure = "Observer_Process";
                data.AddParam("@type", "observer-affected-by-personnel");
                data.AddParam("@PersonnelID", personnelID);
                dt = data.GetData(true, localFunction);
                theList = new Observer[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    theList[counter] = new Observer();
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
                data.Dispose();
                dt.Dispose();
            }

            return theList;
        }
        #endregion
    }
}
