using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;

using System.IO;
using CMM.TallyService;
using static CMM.MediaMonitorLog.GenerateReport;
using static CMM.MediaMonitorLog;
using static CMM.Reports;

namespace CMM
{
    /****************************************************************************************************/
    public class TalentShow
    {
        /*************************************************************************/
        private const int CriticalMassMediaAppID = 202;
        /*************************************************************************/

        /*************************************************************************/
        public const int MasterTableID = 536;
        /*************************************************************************/

        /*************************************************************************/
        public int TalentShowID = 0;
        public string TalentShowName = "";
        public string DateAdded = "";
        public string AddedBy = "";
        public string DateRemoved = "";
        public string RemovedBy = "";
        public bool PullForTalentShowReport = false; //8657
        public bool CurrentShow = false; //this is used for Bulk Loadin

        /**************************************************************************/
        //for rendering 1.20.26
        /**************************************************************************/
        public CMM.FieldDataRendering FieldDataRendering = null;

        /*************************************************************************/

        /*************************************************************************/
        public TalentShow()
        {
        }
        public TalentShow(int talentShowID)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            string localFunction = "TalentShow(int)";
            try
            {

                data.StoredProcedure = "TalentShow_Process";
                data.AddParam("@Type", "talent-show-information");
                data.AddParam("@TalentShowID", talentShowID);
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
        private void LoadRecord(DataRow row, string function)
        {
            string localFunction = "TalentShow.LoadRecord(" + function + ")";
            try
            {
                this.TalentShowID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "TalentShowID", localFunction));
                this.TalentShowName = DatabaseConnect.DataRowField(row, "TalentShowName", localFunction);
                this.DateAdded = DatabaseConnect.DataRowField(row, "DateAdded", localFunction);
                this.AddedBy = DatabaseConnect.DataRowField(row, "AddedBy", localFunction);
                this.PullForTalentShowReport = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "PullForTalentShowReport", localFunction));
                this.CurrentShow = Functions.cmm_cbool(DatabaseConnect.DataRowField(row, "CurrentShow", localFunction));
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
            CMM.Data.UpdateField(TalentShow.MasterTableID, fieldName, this.TalentShowID, fieldValue);
        }
        public static void Update(int talentShowID, string fieldName, object fieldValue, bool trackChanges = false)
        {
            TalentShow talentShow = new TalentShow(talentShowID);
            talentShow.Update(fieldName, fieldValue, trackChanges);
        }
        public string Add()
        {
            DatabaseConnect data = new DatabaseConnect();

            try
            {
                data.StoredProcedure = "TalentShow_Process";
                data.AddParam("@Type", "talent-show-add");
                data.AddParam("@TalentShowName", this.TalentShowName);
                data.AddParam("@UserName", Functions.CurrentUser());
                this.TalentShowID = data.NewID(true);
            }
            catch (Exception ex)
            {
                return CMM.JSON.jsonWrite(false, "There was a problem: " + ex.Message);
            }
            finally
            {
                data.Dispose();
            }

            return CMM.JSON.jsonWrite(true, this.TalentShowID.ToString());
        }
        public string Remove()
        {
            this.Update("DateRemoved", "getdate()");
            this.Update("RemovedBy", Functions.CurrentUser());
            return CMM.JSON.jsonWrite(true, this.TalentShowID.ToString());
        }
        public static string Remove(int talentShowID)
        {
            TalentShow talentShow = new TalentShow(talentShowID);
            return talentShow.Remove();
        }
        /*************************************************************************/

        /*************************************************************************/
        public static CMM.TalentShow Find(TalentShow[] talentShowList, int talentShowID)
        {
            CMM.TalentShow talentShow = new TalentShow();
            talentShow.TalentShowName = "N/A";

            for (int counter = 0; counter < talentShowList.Length; counter++)
            {
                CMM.TalentShow checkTalentShow = talentShowList[counter];
                if (checkTalentShow.TalentShowID == talentShowID)
                {
                    return checkTalentShow;
                }
            }
            return talentShow;
        }
        public static CMM.TalentShow Find(TalentShow[] talentShowList, string talentShowName)
        {
            CMM.TalentShow talentShow = new TalentShow();
            talentShow.TalentShowName = "N/A";

            talentShowName = CMM.Functions.LowerCase(talentShowName);

            for (int counter = 0; counter < talentShowList.Length; counter++)
            {
                CMM.TalentShow checkTalentShow = talentShowList[counter];
                if (Functions.LowerCase(checkTalentShow.TalentShowName) == talentShowName)
                {
                    return checkTalentShow;
                }
            }
            return talentShow;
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
                fieldID = AdminField.GetFieldID(CMM.TalentShow.MasterTableID, fieldName, this.FieldDataRendering.AdminFieldList);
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
            string fieldValue = CMM.AdminField.GetRenderFieldValueDION(this, this.FieldDataRendering, this.TalentShowID, fieldID);

            //***************************************************************
            // Return the value
            //***************************************************************
            return fieldValue;
        }
        #endregion
        //***************************************************************
        //***************************************************************

        public static TalentShow[] List()
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            TalentShow[] list = null;
            int counter = 0;
            string localFunction = "TalentShow.List()";

            try
            {

                data.StoredProcedure = "TalentShow_Process";
                data.AddParam("@Type", "talent-show-list");
                dt = data.GetData(true, localFunction);
                list = new TalentShow[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    list[counter] = new TalentShow();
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
        public bool ShowRecord(int showType, string searchText = "")
        {
            bool showRecord = false;
            switch (showType)
            {
                case 1: //all
                    showRecord= true;
                    break;
                case 2: //pull 
                    if (this.PullForTalentShowReport)
                    {
                        showRecord = true;
                    };
                    break;
                case 3: //don't pull
                    if (!this.PullForTalentShowReport)
                    {
                        showRecord = true;
                    }
                    break;
                case 4: //non current
                    if (!this.CurrentShow)
                    {
                        showRecord = true;
                    }
                    break;
            }

            //only if we want to show it do we verify
            if ((showRecord) && (!string.IsNullOrEmpty(searchText)))
            {

                string lowerTalentName = Functions.LowerCase(this.TalentShowName);
                int location = Functions.FindStringLocation(lowerTalentName, searchText);
                if (location < 0)
                {
                    showRecord = false;
                }
            }

            return showRecord;
        }

        public string Link(string caption = "", bool newPage = false)
        {
            if (!string.IsNullOrEmpty(caption))
            {
                return CMM.Links.TalentShow(this.TalentShowID, caption, true, newPage);
            }
            else
            {
                return CMM.Links.TalentShow(this.TalentShowID, this.TalentShowName, true, newPage);
            }
        }
        public static TalentShow[] ListOfValidShows()
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            TalentShow[] list = null;
            int counter = 0;
            string localFunction = "TalentShow.List()";

            try
            {

                data.StoredProcedure = "TalentShow_Process";
                data.AddParam("@Type", "talent-show-list-valid-shows");
                dt = data.GetData(true, localFunction);
                list = new TalentShow[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    list[counter] = new TalentShow();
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
        public static TalentShow[] Search(string searchText)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            TalentShow[] talentShowList = null;
            int counter = 0;
            int searchNumber = 0;
            string localFunction = "TalentShow.Search()";

            if (Functions.cmm_isNumeric(searchText))
            {
                searchNumber = Functions.cmm_cint(searchText);
                searchText = "";
            }

            try
            {

                data.StoredProcedure = "TalentShow_Process";
                data.AddParam("@Type", "talent-show-search");
                data.AddParam("@SearchText", searchText);
                data.AddParam("@SearchNumber", searchNumber);
                dt = data.GetData(true, "Market.Search");
                talentShowList = new TalentShow[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    talentShowList[counter] = new TalentShow();
                    talentShowList[counter].LoadRecord(row, localFunction);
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

            return talentShowList;

        }

        public static DropDownData[] DropDownList(TalentShow[] list = null, string headerText = "")
        {
            DropDownData[] dropDownList = null;
            int recordCounter = 0;
            if (list == null)
            {
                list = TalentShow.List();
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
                TalentShow talentShow = list[counter];
                dropDownList[recordCounter] = new DropDownData();
                dropDownList[recordCounter].DropDownValue = talentShow.TalentShowID.ToString();
                dropDownList[recordCounter].DropDownDescription = talentShow.TalentShowName;
                recordCounter++;
            }

            return dropDownList;

        }
        /*************************************************************************/


        public class Excel
        {

            public static CMM.FileDownloadLog ExcelReport(int personnelID)
            {
                CMM.CriticalMassMediaApp cmmApp = new CriticalMassMediaApp(TalentShow.CriticalMassMediaAppID);
                CMM.TalentShow[] talentShowList = CMM.TalentShow.List();
                CMM.Personnel personnel = new Personnel(personnelID);

                string fileName = Globals.ClientSaveAsPath() + personnelID + "\\";
                Functions.DirectoryCreate(fileName);

                fileName += cmmApp.DownloadFileTypeFolder + "\\";
                Functions.DirectoryCreate(fileName);

                fileName += "Talent_Show_Report_" + Functions.DateTimeStamp() + ".xlsx";
                ResearchImplementationDayOfWeek[] reportList = ResearchImplementationDayOfWeek.List();

                /*Setup Excel File*/
                CMM.CMMExcel cmmExcel = new CMMExcel(fileName, false);


                #region
                int worksheetCounter = 0;
                int columnIndex = -1;

                cmmExcel.NewWorkSheet(worksheetCounter, "The List");

                columnIndex++;
                cmmExcel.WriteCellDataHeader(columnIndex, "Talent Show\nID", "ID");
                columnIndex++;
                cmmExcel.WriteCellDataHeader(columnIndex, "Talent Show\nName", "",300);
                columnIndex++;
                cmmExcel.WriteCellDataHeader(columnIndex, "Station", "Station", 125);
                columnIndex++;
                cmmExcel.WriteCellDataHeader(columnIndex, "Start\nTime", "");
                columnIndex++;
                cmmExcel.WriteCellDataHeader(columnIndex, "End\nTime", "");
                columnIndex++;
                cmmExcel.WriteCellDataHeader(columnIndex, "Mon", "center", 75);
                columnIndex++;
                cmmExcel.WriteCellDataHeader(columnIndex, "Tue", "center", 75);
                columnIndex++;
                cmmExcel.WriteCellDataHeader(columnIndex, "Wed", "center", 75);
                columnIndex++;
                cmmExcel.WriteCellDataHeader(columnIndex, "Thu", "center", 75);
                columnIndex++;
                cmmExcel.WriteCellDataHeader(columnIndex, "Fri", "center", 75);
                columnIndex++;
                cmmExcel.WriteCellDataHeader(columnIndex, "Sat", "center", 75);
                columnIndex++;
                cmmExcel.WriteCellDataHeader(columnIndex, "Sun", "center", 75);
                columnIndex++;
                cmmExcel.WriteCellDataHeader(columnIndex, "Pull\nRecord", "center", 75);
                columnIndex++;
                cmmExcel.WriteCellDataHeader(columnIndex, "Current\nRecord", "center", 75);

                int rowIndex = 0; ;
                for (int talentShowCounter = 0; talentShowCounter < talentShowList.Length; talentShowCounter++)
                {
                    TalentShow talentShow = talentShowList[talentShowCounter];
                    TalentShowSchedule[] scheduleList = TalentShowSchedule.List(talentShow.TalentShowID);

                    for (int scheduleCounter = 0; scheduleCounter < scheduleList.Length; scheduleCounter++)
                    {
                        TalentShowSchedule talentShowSchedule = scheduleList[scheduleCounter];
                        CMM.Station cmmStation = new Station(talentShowSchedule.StationID);

                        rowIndex++;
                        columnIndex = -1;

                        columnIndex++;
                        cmmExcel.WriteCellData(rowIndex, columnIndex, talentShow.TalentShowID, "center");

                        columnIndex++;
                        cmmExcel.WriteCellData(rowIndex, columnIndex, talentShow.TalentShowName);

                        columnIndex++;
                        cmmExcel.WriteCellData(rowIndex, columnIndex, cmmStation.StationName);

                        columnIndex++;
                        cmmExcel.WriteCellData(rowIndex, columnIndex, Functions.cmm_time(talentShowSchedule.StartTime));
                        cmmExcel.SetCellWidth(rowIndex, columnIndex, 75);
                        cmmExcel.CellAlignment(rowIndex, columnIndex, "center");

                        columnIndex++;
                        cmmExcel.WriteCellData(rowIndex, columnIndex, Functions.cmm_time(talentShowSchedule.EndTime));
                        cmmExcel.SetCellWidth(rowIndex, columnIndex, 75);
                        cmmExcel.CellAlignment(rowIndex, columnIndex, "center");

                        columnIndex++;
                        cmmExcel.WriteCellData(rowIndex, columnIndex, Functions.CBoolToText(talentShowSchedule.Monday));
                        cmmExcel.SetCellWidth(rowIndex, columnIndex, 75);
                        cmmExcel.CellAlignment(rowIndex, columnIndex, "center");

                        columnIndex++;
                        cmmExcel.WriteCellData(rowIndex, columnIndex, Functions.CBoolToText(talentShowSchedule.Tuesday));
                        cmmExcel.SetCellWidth(rowIndex, columnIndex, 75);
                        cmmExcel.CellAlignment(rowIndex, columnIndex, "center");

                        columnIndex++;
                        cmmExcel.WriteCellData(rowIndex, columnIndex, Functions.CBoolToText(talentShowSchedule.Wednesday));
                        cmmExcel.SetCellWidth(rowIndex, columnIndex, 75);
                        cmmExcel.CellAlignment(rowIndex, columnIndex, "center");

                        columnIndex++;
                        cmmExcel.WriteCellData(rowIndex, columnIndex, Functions.CBoolToText(talentShowSchedule.Thursday));
                        cmmExcel.SetCellWidth(rowIndex, columnIndex, 75);
                        cmmExcel.CellAlignment(rowIndex, columnIndex, "center");

                        columnIndex++;
                        cmmExcel.WriteCellData(rowIndex, columnIndex, Functions.CBoolToText(talentShowSchedule.Friday));
                        cmmExcel.SetCellWidth(rowIndex, columnIndex, 75);
                        cmmExcel.CellAlignment(rowIndex, columnIndex, "center");

                        columnIndex++;
                        cmmExcel.WriteCellData(rowIndex, columnIndex, Functions.CBoolToText(talentShowSchedule.Saturday));
                        cmmExcel.SetCellWidth(rowIndex, columnIndex, 75);
                        cmmExcel.CellAlignment(rowIndex, columnIndex, "center");

                        columnIndex++;
                        cmmExcel.WriteCellData(rowIndex, columnIndex, Functions.CBoolToText(talentShowSchedule.Sunday));
                        cmmExcel.SetCellWidth(rowIndex, columnIndex, 75);
                        cmmExcel.CellAlignment(rowIndex, columnIndex, "center");

                        columnIndex++;
                        cmmExcel.WriteCellData(rowIndex, columnIndex, Functions.CBoolToText(talentShow.PullForTalentShowReport));
                        cmmExcel.SetCellWidth(rowIndex, columnIndex, 75);
                        cmmExcel.CellAlignment(rowIndex, columnIndex, "center");
                        
                        columnIndex++;
                        cmmExcel.WriteCellData(rowIndex, columnIndex, Functions.CBoolToText(talentShow.CurrentShow));
                        cmmExcel.SetCellWidth(rowIndex, columnIndex, 75);
                        cmmExcel.CellAlignment(rowIndex, columnIndex, "center");
                    }

                }
                #endregion

                cmmExcel.Save();

                CMM.FileDownloadLog downloadLog = new CMM.FileDownloadLog();
                downloadLog = CMM.FileDownloadLog.Add(personnelID);

                downloadLog.CriticalMassMediaAppID = TalentShow.CriticalMassMediaAppID;
                downloadLog.Update("CriticalMassMediaAppID", downloadLog.CriticalMassMediaAppID);

                FileInfo fileInfo = new FileInfo(cmmExcel.SaveFileName);

                downloadLog.FileName = fileInfo.Name;
                downloadLog.Update("FileName", downloadLog.FileName);

                //send out the email
                CMM.Email email = new Email(Email.INTRANET, 222);
                email.To = personnel.Email;

                email.Message = Functions.cmm_replace(email.Message, "[NAME]", personnel.Name);
                email.Message = Functions.cmm_replace(email.Message, "[GET_REPORT]", downloadLog.CreateDownloadLink(FileDownloadLog.DOWNLOAD_TYPE_EMAIL, "Download Report"));
                email.Send();
                    
                return downloadLog;

            }
        }

        public class XMLReportData
        {
            public int TalentShowID = 0;
            public string TalentShowName = "";
            public bool PullForTalentReport = false;
            public bool CurrentRecord = false;

            public XMLReportData() { }
        }
        public class XMLReport
        {

            public bool ProcessSuccess = false;
            public string ProcessMessage = "";
            public TalentShow.XMLReportData[] TalentShowList = null;

            public XMLReport() { }


            public static string BuildReport()
            {
                CMM.Personnel personnel = new Personnel();
                CMM.TalentShow[] talentShowList = null;
                System.Xml.Serialization.XmlSerializer errorSerializer = null;
                string errorXML = "";

                //Get the record the we will want to 
                TalentShow.XMLReport xmlReport = new TalentShow.XMLReport();
                xmlReport.ProcessSuccess = true;

                //let's check if the app is turned off
                #region
                CMM.CriticalMassMediaApp cmmApp = new CriticalMassMediaApp(MediaMonitorsWebService.CriticalMassMediaAppID);
                if (cmmApp.TurnOffApplication)
                {
                    xmlReport.ProcessSuccess = false;
                    xmlReport.ProcessMessage = "System is currently Turned Off";

                    errorSerializer = new System.Xml.Serialization.XmlSerializer(xmlReport.GetType());
                    using (StringWriter textWriter = new StringWriter())
                    {
                        errorSerializer.Serialize(textWriter, xmlReport);
                        errorXML = textWriter.ToString();
                    }
                    return errorXML;
                }
                #endregion

                //if we have an issue, then return that
                if (!xmlReport.ProcessSuccess)
                {
                    errorSerializer = new System.Xml.Serialization.XmlSerializer(xmlReport.GetType());
                    errorXML = "";
                    using (StringWriter textWriter = new StringWriter())
                    {
                        errorSerializer.Serialize(textWriter, xmlReport);
                        errorXML = textWriter.ToString();
                    }
                    return errorXML;
                }

                //we need to load the logs
                talentShowList = TalentShow.List();

                //get rid of the records that we don't want to pull
                talentShowList = Array.FindAll(talentShowList, x => x.PullForTalentShowReport == true);

                xmlReport.TalentShowList = new XMLReportData[talentShowList.Length];
                for (int talentShowCounter = 0; talentShowCounter < talentShowList.Length; talentShowCounter++)
                {
                    TalentShow talentShow = talentShowList[talentShowCounter];
                    
                    xmlReport.TalentShowList[talentShowCounter] = new XMLReportData();
                    xmlReport.TalentShowList[talentShowCounter].TalentShowID = talentShow.TalentShowID;
                    xmlReport.TalentShowList[talentShowCounter].TalentShowName = talentShow.TalentShowName;
                }

                //if we have an issue, then return that
                if (!xmlReport.ProcessSuccess)
                {
                    errorSerializer = new System.Xml.Serialization.XmlSerializer(xmlReport.GetType());
                    using (StringWriter textWriter = new StringWriter())
                    {
                        errorSerializer.Serialize(textWriter, xmlReport);
                        errorXML = textWriter.ToString();
                    }
                    return errorXML;
                }

                string finalXML = "";

                //write out the data
                System.Xml.Serialization.XmlSerializer xmlSerializer = new System.Xml.Serialization.XmlSerializer(xmlReport.GetType());

                using (StringWriter textWriter = new StringWriter())
                {
                    xmlSerializer.Serialize(textWriter, xmlReport);
                    finalXML = textWriter.ToString();
                }


                return finalXML;
            }
        }
    }

}
