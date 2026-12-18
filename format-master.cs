using System;
using System.Collections.Generic;
using System.Linq;
using System.Data;

namespace CMM
{
    public class MasterFormat
    {

        /***********************************************************************************/
        private const int MasterTableID = 290;

        public int MasterFormatID = 0;
         public string MasterFormatName = "";
       
        public bool AllowLocalPerceptual = false;
        public string LocalPerceptualMontage = "";
        public int NationalMusicMinStations = 0;

         public string DateAdded = "";
        public string AddedBy = "";
         public string DateRemoved = "";
         public string RemovedBy = "";
        /***********************************************************************************/

        /***********************************************************************************/
        public MasterFormat()
        {

        }
        public MasterFormat(int masterFormatID)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;

            try
            {

                data.StoredProcedure = "Format_Process";
                data.AddParam("@Type", "master-format-information");
                data.AddParam("@MasterFormatID", masterFormatID);
                dt = data.GetData(true, "MasterFormat()");

                foreach (DataRow row in dt.Rows)
                {
                    this.LoadRecord(row);
                    break;
                }
            }
            catch (Exception ex)
            {

                Log log = new Log("MasterFormat.LoadData", Functions.WebsiteRootLocation());
                log.AddNote("Format", masterFormatID);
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
                this.MasterFormatID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "MasterFormatID"));
                this.MasterFormatName = DatabaseConnect.DataRowField(row, "MasterFormatName");
                this.DateAdded = DatabaseConnect.DataRowField(row, "DateAdded");
                this.AddedBy = DatabaseConnect.DataRowField(row, "AddedBy");
                this.DateRemoved = DatabaseConnect.DataRowField(row, "DateRemoved");
                this.RemovedBy = DatabaseConnect.DataRowField(row, "RemovedBy");
            }
            catch (Exception ex)
            {
                Log log = new Log("Format.LoadRecord", Functions.WebsiteRootLocation());
                log.AddNote("Error", ex.Message);
                log.sendEmail = true;
                log.ErrorLog();
                
            }
        }
        /***********************************************************************************/

        /***********************************************************************************/
        public void Update(string fieldName, object fieldValue, bool trackChanges = false)
        {
            CMM.Data.UpdateField(MasterFormat.MasterTableID, fieldName, this.MasterFormatID, fieldValue, trackChanges);
        }
        public static string Update(int masterFormatID, string fieldName, object fieldValue, bool trackChanges = false)
        {
            MasterFormat masterFormat = new MasterFormat(masterFormatID);
            masterFormat.Update(fieldName, fieldValue, trackChanges);
            return CMM.JSON.jsonWrite(true, "success");
        }
        public string Add()
        {
            DatabaseConnect data = new DatabaseConnect();

            if (string.IsNullOrEmpty(this.MasterFormatName))
            {
                return CMM.JSON.jsonWrite(false, "You need to enter a name for the format");
            }

            try
            {

                data.StoredProcedure = "Format_Process";
                data.AddParam("@Type", "master-format-add");
                data.AddParam("@MasterFormatName", this.MasterFormatName);
                data.AddParam("@UserName", Functions.CurrentUser());
                this.MasterFormatID = data.NewID(true);
            }
            catch (Exception ex)
            {
                return CMM.JSON.jsonWrite(false, "There was a problem: " + ex.Message);
            }
            finally
            {
                data.Dispose();
            }

            if (this.MasterFormatID > 0)
            {
                return CMM.JSON.jsonWrite(true, this.MasterFormatID.ToString());
            }
            else
            {
                return CMM.JSON.jsonWrite(false, "There was a problem Adding Format");
            }

        }
        public static string Remove(int masterFormatID)
        {
            CMM.MasterFormat masterFormat = new CMM.MasterFormat(masterFormatID);
            return masterFormat.Remove();
        }
         public string Remove()
        {
            DatabaseConnect data = new DatabaseConnect();

            if (this.MasterFormatID == 0)
            {
                return CMM.JSON.jsonWrite(false, "Can't remove this format");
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
        public static MasterFormat[] List()
        {

            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            MasterFormat[] theList = null;
            int counter = 0;

            try
            {

                data.StoredProcedure = "Format_Process";
                data.AddParam("@Type", "master-format-list");
                dt = data.GetData(true, "Format.List");
                theList = new MasterFormat[dt.Rows.Count];
                foreach (DataRow row in dt.Rows)
                {
                    theList[counter] = new MasterFormat();
                    theList[counter].LoadRecord(row);
                    counter++;
                }

            }
            catch (Exception ex)
            {

                Log log = new Log("Format.List", Functions.WebsiteRootLocation());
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
            CMM.MasterFormat[] theList = MasterFormat.List();
            CMM.DropDownData[] dropDownList = new CMM.DropDownData[theList.Length];

            for (int counter = 0; counter < theList.Length; counter++)
            {
                dropDownList[counter] = new DropDownData();
                dropDownList[counter].DropDownValue = theList[counter].MasterFormatID.ToString();
                dropDownList[counter].DropDownDescription = theList[counter].MasterFormatName;
            }

            return dropDownList;

        }
        public static DropDownData[] DropDown(MasterFormat[] theList = null, string headerText = "")
        {
            if (theList == null)
            {
                theList = MasterFormat.List();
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
                dropDownList[recordCounter].DropDownValue = theList[counter].MasterFormatID.ToString();
                dropDownList[recordCounter].DropDownDescription = theList[counter].MasterFormatName;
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
                caption = this.MasterFormatName;
            }

            link = Functions.WebsiteRootLocation() + "format-master/format-master-home.aspx?MasterFormatID=" + this.MasterFormatID ;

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

       
        public static Format[] FormatListByMasterFormat(int masterFormatID)
        {

            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            Format[] theList = null;
            int counter = 0;

            try
            {

                data.StoredProcedure = "Format_Process";
                data.AddParam("@Type", "master-format-format-list");
                data.AddParam("@MasterFormatID", masterFormatID);
                dt = data.GetData(true, "MasterFormat.FormatListByMasterFormat");
                theList = new Format[dt.Rows.Count];
                foreach (DataRow row in dt.Rows)
                {
                    theList[counter] = new Format();
                    theList[counter].LoadRecord(row);
                    counter++;
                }

            }
            catch (Exception ex)
            {

                Log log = new Log("Format.FormatListByMasterFormat", Functions.WebsiteRootLocation());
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
        public static Station[] StationtListByMasterFormat(int masterFormatID)
        {

            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            Station[] theList = null;
            int counter = 0;

            try
            {

                data.StoredProcedure = "Format_Process";
                data.AddParam("@Type", "master-format-station-list");
                data.AddParam("@MasterFormatID", masterFormatID);
                dt = data.GetData(true, "MasterFormat.FormatListByMasterFormat");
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

                Log log = new Log("Format.FormatListByMasterFormat", Functions.WebsiteRootLocation());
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

    }//Format
}
