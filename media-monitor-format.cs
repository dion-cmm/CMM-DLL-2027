using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;

namespace CMM
{
    public class MediaMonitorFormat
    {
        /*************************************************************************/
        public const int MasterTableID = 530;
        /*************************************************************************/

        /*************************************************************************/
        public int MediaMonitorFormatID = 0;
        public string MediaMonitorFormatName = "";
        public bool RunWeeklyReport = false;

        public bool MediaMonitorReportBuilt = false;
       //dion_delete public string MediaMonitorReportFileName = "";
        public bool MediaMonitorReportSent = false;
        public int PersonnelFileDownloadID = 0;

        public string DateAdded = "";
        public string DateRemoved = "";

        //for meter processing
        public bool ValidRecord = false;
        public MediaMonitorMeter.ShareTotals ShareTotal = new MediaMonitorMeter.ShareTotals();
        public MediaMonitorMeter.ShareTotals MonthlyShareTotal = new MediaMonitorMeter.ShareTotals();
        public double FormatAveragePanelist = 0;
        public double AvgPanelistsPercentage = 0;
        public int ShowOrder = 0;
        public MediaMonitorStation[] StationList = null;

        //for rendering 1.20.26
        public CMM.FieldDataRendering FieldDataRendering = null;

        /*************************************************************************/
        public MediaMonitorFormat()
        {
        }
        public MediaMonitorFormat(int mediaMonitorFormatID)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            string localFunction = "MediaMonitorFormat(int)";
            try
            {

                data.StoredProcedure = "MediaMonitorFormat_Process";
                data.AddParam("@Type", "media-monitor-format-information");
                data.AddParam("@MediaMonitorFormatID", mediaMonitorFormatID);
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
            string localFunction = "MediaMonitorFormat.LoadRecord(" + function + ")";
            try
            {
                this.MediaMonitorFormatID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "MediaMonitorFormatID", localFunction));
                this.MediaMonitorFormatName = DatabaseConnect.DataRowField(row, "MediaMonitorFormatName", localFunction);
                this.RunWeeklyReport = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "RunWeeklyReport", localFunction));
                this.MediaMonitorReportBuilt = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "MediaMonitorReportBuilt", localFunction));
           //dion_Delete    this.MediaMonitorReportFileName = DatabaseConnect.DataRowField(row, "MediaMonitorReportFileName", localFunction);
                this.MediaMonitorReportSent = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "MediaMonitorReportSent", localFunction));
                this.DateAdded = DatabaseConnect.DataRowField(row, "DateAdded", localFunction);
                this.DateRemoved = DatabaseConnect.DataRowField(row, "DateRemoved", localFunction);
                this.PersonnelFileDownloadID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "PersonnelFileDownloadID", localFunction));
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
            CMM.Data.UpdateField(MediaMonitorFormat.MasterTableID, fieldName, this.MediaMonitorFormatID, fieldValue);
        }
        public static void Update(int mediaMonitorFormatID, string fieldName, object fieldValue, bool trackChanges = false)
        {
            MediaMonitorFormat format = new MediaMonitorFormat(mediaMonitorFormatID);
            format.Update(fieldName, fieldValue, trackChanges);
        }
        public string Add()
        {
            DatabaseConnect data = new DatabaseConnect();

            try
            {

                data.StoredProcedure = "MediaMonitorFormat_Process";
                data.AddParam("@Type", "media-monitor-format-add");
                data.AddParam("@MediaMonitorFormatName", this.MediaMonitorFormatName);
                this.MediaMonitorFormatID = data.NewID(true);
            }
            catch (Exception ex)
            {
                return CMM.JSON.jsonWrite(false, "There was a problem: " + ex.Message);
            }
            finally
            {
                data.Dispose();
            }

            return CMM.JSON.jsonWrite(true, this.MediaMonitorFormatID.ToString());
        }
        public string Remove()
        {
            this.Update("DateRemoved", "getdate()");
            return CMM.JSON.jsonWrite(true, this.MediaMonitorFormatID.ToString());
        }
        public static string Remove(int mediaMonitorFormatID)
        {
            MediaMonitorFormat mediaMonitorFormat = new MediaMonitorFormat(mediaMonitorFormatID);
            return mediaMonitorFormat.Remove();
        }
        /*************************************************************************/

        /*************************************************************************/
       
        public MediaMonitorFormat DeepCopy()
        {
            MediaMonitorFormat mediaMonitorFormat = (MediaMonitorFormat)this.MemberwiseClone();
            return mediaMonitorFormat;
        }
        public string Link(string caption = "")
        {
            return "";
            
        }
        public static CMM.MediaMonitorFormat Find(MediaMonitorFormat[] formatList, int mediaMonitorFormatID)
        {
            CMM.MediaMonitorFormat format = new MediaMonitorFormat();
            format.MediaMonitorFormatName = "N/A";

            for (int counter = 0; counter < formatList.Length; counter++)
            {
                CMM.MediaMonitorFormat checkFormat = formatList[counter];
                if (checkFormat.MediaMonitorFormatID == mediaMonitorFormatID)
                {
                    return checkFormat;
                }
            }

            return format;
        }
        public static CMM.MediaMonitorFormat Find(MediaMonitorFormat[] formatList, string formatName)
        {
            CMM.MediaMonitorFormat format = new MediaMonitorFormat();
            format.MediaMonitorFormatName = "N/A";

            for (int counter = 0; counter < formatList.Length; counter++)
            {
                CMM.MediaMonitorFormat checkFormat = formatList[counter];
                if (checkFormat.MediaMonitorFormatName == formatName)
                {
                    return checkFormat;
                }
            }

            return format;
        }
        public string MediaMonitorDownloadLink(int downloadType = FileDownloadLog.DOWNLOAD_TYPE_ICON, string linkCaption = "icon")
        {
            string link = "";
            int personnelID = Functions.ConnectUserID();

            if (this.PersonnelFileDownloadID > 0)
            {
                CMM.FileDownloadLog fileDownloadLog = new CMM.FileDownloadLog(this.PersonnelFileDownloadID);
                link = fileDownloadLog.CreateDownloadLink(downloadType, linkCaption, personnelID);
            }

            return link;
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
                fieldID = AdminField.GetFieldID(CMM.MediaMonitorFormat.MasterTableID, fieldName, this.FieldDataRendering.AdminFieldList);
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
            string fieldValue = CMM.AdminField.GetRenderFieldValueDION(this, this.FieldDataRendering, this.MediaMonitorFormatID, fieldID);

            //***************************************************************
            // Return the value
            //***************************************************************
            return fieldValue;
        }
        #endregion
        //***************************************************************
        //***************************************************************
        public static MediaMonitorFormat[] List()
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            MediaMonitorFormat[] list = null;
            int counter = 0;
            string localFunction = "MediaMonitorFormat.List()";

            try
            {

                data.StoredProcedure = "MediaMonitorFormat_Process";
                data.AddParam("@Type", "media-monitor-format-list");
                dt = data.GetData(true, localFunction);
                list = new MediaMonitorFormat[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    list[counter] = new MediaMonitorFormat();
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
        public static DropDownData[] DropDownList(MediaMonitorFormat[] list = null, string headerText = "")
        {
            DropDownData[] dropDownList = null;
            int recordCounter = 0;
            if (list == null)
            {
                list = MediaMonitorFormat.List();
            }


            if (!string.IsNullOrEmpty(headerText))
            {
                dropDownList = new DropDownData[list.Length + 1];
                dropDownList[recordCounter] = new DropDownData();
                dropDownList[recordCounter].DropDownValue = "0";
                dropDownList[recordCounter].DropDownDescription = headerText;
                recordCounter++;
            }
            else
            {
                dropDownList = new DropDownData[list.Length];
            }


            for (int counter = 0; counter < list.Length; counter++)
            {
                MediaMonitorFormat mediaMonitorFormat = list[counter];
                dropDownList[recordCounter] = new DropDownData();
                dropDownList[recordCounter].DropDownValue = mediaMonitorFormat.MediaMonitorFormatID.ToString();
                dropDownList[recordCounter].DropDownDescription = mediaMonitorFormat.MediaMonitorFormatName;
                recordCounter++;
            }

            return dropDownList;

        }
       
     
        /*************************************************************************/
    }
}
