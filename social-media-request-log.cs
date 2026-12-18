using System;
using System.Data;

namespace CMM
{
    public class SocialMediaRequest
    {
        /*************************************************************************/
        public const int MasterTableID = 330; //Table:  SocialMediaRequestLog
        /*************************************************************************/

        /*************************************************************************/
        public int SocialMediaRequestID = 0;
        public string SocialMediaRequestProjectName = ""; //FID: 5321
        public int StationID = 0; //FieldID 5322
        public string SocialMediaHandles = ""; //FID: 5323
        public int CompetitorStationID = 0; //FID: 5324
        public string CompetitorSocialMediaHandles = "";
        public string DateRequestCompleted = ""; //FID: 5327
        public string DateRequestDue = "";  //FID: 5326
        public string Notes = ""; //FID: 5328
        public int PriorityLevelID = 4; //low
        public string DateAdded = "";  //FID: 5396
        public string AddedBy = "";  //FID: 5397
        public string DateRemoved = "";  //FID: 5398
        public string RemovedBy = "";  //FID: 5399
        public string ClaimedBy = "";  //FID: 6113
        public string DateClaimed = "";  //FID: 6114

        /**************************************************************************/
        //for rendering 1.20.26
        /**************************************************************************/
        public CMM.FieldDataRendering FieldDataRendering = null;

        /*************************************************************************/

        /*************************************************************************/
        public SocialMediaRequest()
        {

        }
        public SocialMediaRequest(int socialMediaRequestID)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            string localFunction = "SocialMediaRequest(int)";

            try
            {

                data.StoredProcedure = "SocialMediaRequest_Process";
                data.AddParam("@Type", "social-media-request-information");
                data.AddParam("@SocialMediaRequestID", socialMediaRequestID);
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
            string localFunction = "SocialMediaRequestLog.LoadRecord(" + function + ")";
            try
            {
                this.SocialMediaRequestID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "SocialMediaRequestID", function));
                this.SocialMediaRequestProjectName = DatabaseConnect.DataRowField(row, "SocialMediaRequestProjectName", function);
                this.StationID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "StationID", function));
                this.SocialMediaHandles = DatabaseConnect.DataRowField(row, "SocialMediaHandles", function);
                this.CompetitorStationID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "CompetitorStationID", function));
                this.CompetitorSocialMediaHandles = DatabaseConnect.DataRowField(row, "CompetitorSocialMediaHandles", function);
                this.DateRequestCompleted = DatabaseConnect.DataRowField(row, "DateRequestCompleted", function);
                this.DateRequestDue = DatabaseConnect.DataRowField(row, "DateRequestDue", function);
                this.Notes = DatabaseConnect.DataRowField(row, "Notes", function);
                this.DateAdded = DatabaseConnect.DataRowField(row, "DateAdded", function);
                this.AddedBy = DatabaseConnect.DataRowField(row, "AddedBy", function);
                this.DateRemoved = DatabaseConnect.DataRowField(row, "DateRemoved", function);
                this.RemovedBy = DatabaseConnect.DataRowField(row, "RemovedBy", function);
                this.ClaimedBy = DatabaseConnect.DataRowField(row, "ClaimedBy", function);
                this.DateClaimed = DatabaseConnect.DataRowField(row, "DateClaimed", function);
                this.PriorityLevelID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "PriorityLevelID", function));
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
            CMM.Data.UpdateField(SocialMediaRequest.MasterTableID, fieldName, this.SocialMediaRequestID, fieldValue);
        }
        public static void Update(int socialMediaRequestID, string fieldName, object fieldValue, bool trackChanges = false)
        {
            SocialMediaRequest socialMediaRequest = new SocialMediaRequest(socialMediaRequestID);
            socialMediaRequest.Update(fieldName, fieldValue, trackChanges);
        }
        public string Add(bool validateData = true, bool sendEmail = true)
        {
            DatabaseConnect data = new DatabaseConnect();

            if ((string.IsNullOrEmpty(this.SocialMediaRequestProjectName)) && (validateData))
            {
                return CMM.JSON.jsonWrite(false, "Enter a Project Name");
            }
            if ((this.StationID == 0) && (validateData))
            {
                return CMM.JSON.jsonWrite(false, "Select a Station");
            }
            if ((this.CompetitorStationID == 0) && (validateData))
            {
                return CMM.JSON.jsonWrite(false, "Select a Competitor Station");
            }
            if ((string.IsNullOrEmpty(Functions.cmm_date(this.DateRequestDue))) && (validateData))
            {
                return CMM.JSON.jsonWrite(false, "Enter a Due Date");
            }

            try
            {

                data.StoredProcedure = "SocialMediaRequest_Process";
                data.AddParam("@Type", "social-media-request-add");
                data.AddParam("@SocialMediaRequestProjectName", this.SocialMediaRequestProjectName);
                data.AddParam("@UserName", Functions.CurrentUser());
                this.SocialMediaRequestID = data.NewID(true);
            }
            catch (Exception ex)
            {
                return CMM.JSON.jsonWrite(false, "There was a problem: " + ex.Message);
            }
            finally
            {
                data.Dispose();
            }

            if (this.SocialMediaRequestID > 0)
            {

                this.Update("StationID", this.StationID);
                this.Update("CompetitorStationID", this.CompetitorStationID);
                this.Update("DateRequestDue", this.DateRequestDue);
                this.Update("PriorityLevelID", this.PriorityLevelID);

                //send the added email
                if (sendEmail)
                {
                    SendEmail(this.SocialMediaRequestID, "Added");
                }

                return CMM.JSON.jsonWrite(true, this.SocialMediaRequestID.ToString());
            }
            else
            {
                return CMM.JSON.jsonWrite(false, "There was a problem Adding Social Media Request");
            }

        }
        public static string Remove(int socialMediaRequestID)
        {
            CMM.SocialMediaRequest SocialMediaRequest = new CMM.SocialMediaRequest(socialMediaRequestID);
            return SocialMediaRequest.Remove();
        }
        public string Remove()
        {

            if (this.SocialMediaRequestID == 0)
            {
                return CMM.JSON.jsonWrite(false, "Can't remove this Social Media Request");
            }

            this.Update("DateRemoved", "getdate()");
            this.Update("RemovedBy", Functions.CurrentUser());

            return CMM.JSON.jsonWrite(true, "success");
        }
        public static void MarkClaimed(int socialMediaRequestID, int personnelID = 0)
        {
            if (personnelID == 0)
            {
                personnelID = Functions.IntranetUserID();
            }

            CMM.Personnel personnel = new Personnel(personnelID);
            CMM.SocialMediaRequest socialMediaRequest = new SocialMediaRequest(socialMediaRequestID);
            socialMediaRequest.Update("DateClaimed", "getdate()");
            socialMediaRequest.Update("ClaimedBy", personnel.Name);
        }
        /*************************************************************************/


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
                fieldID = AdminField.GetFieldID(CMM.SocialMediaRequest.MasterTableID, fieldName, this.FieldDataRendering.AdminFieldList);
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
            string fieldValue = CMM.AdminField.GetRenderFieldValueDION(this, this.FieldDataRendering, this.SocialMediaRequestID, fieldID);

            //***************************************************************
            // Return the value
            //***************************************************************
            return fieldValue;
        }
        #endregion
        //***************************************************************
        //***************************************************************
        /*************************************************************************/
        public static SocialMediaRequest[] List(bool showAll = true)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            SocialMediaRequest[] list = null;
            int counter = 0;
            string localFunction = "SocialMediaRequest.List";
            try
            {

                data.StoredProcedure = "SocialMediaRequest_Process";
                data.AddParam("@Type", "social-media-request-list");
                data.AddParam("@ShowAll", Functions.CBoolToNumber(showAll));
                dt = data.GetData(true, localFunction);
                list = new SocialMediaRequest[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    SocialMediaRequest socialMediaRequest = new SocialMediaRequest();
                    socialMediaRequest.LoadRecord(row, localFunction);
                    list[counter] = socialMediaRequest;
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
        public static string Link(int socialMediaRequestID)
        {
            string link = CMM.Functions.WebsiteIntranet() + "social-media-request/social-media-request-home.aspx?SocialMediaRequestID=" + socialMediaRequestID;
            return link;
        }
        public static void SendEmail(int socialMediaRequestID, string emailType, int personnelID = 0)
        {
            string messageDetails = "";

            SocialMediaRequest socialMediaRequest = new SocialMediaRequest(socialMediaRequestID);
            Station station = new Station(socialMediaRequest.StationID);
            Station competitorStation = new Station(socialMediaRequest.CompetitorStationID);
            PriorityLevel priorityLevel = new PriorityLevel(socialMediaRequest.PriorityLevelID);
            string link = Link(socialMediaRequestID);

            CMM.Email email = new Email(CMM.Email.INTRANET, 137);

            if (personnelID == 0)
            {
                email.EmailRequestID = 153;
            }
            else
            {
                Personnel personnel = new Personnel(personnelID);
                email.To = personnel.Email;
            }
            email.Subject = Functions.cmm_replace(email.Subject, "[TYPE]", emailType);
            email.Subject = Functions.cmm_replace(email.Subject, "[PROJECT_NAME]", socialMediaRequest.SocialMediaRequestProjectName);

            email.Message = Functions.cmm_replace(email.Message, "[TYPE]", emailType);
            email.Message = Functions.cmm_replace(email.Message, "[PROJECT_NAME]", socialMediaRequest.SocialMediaRequestProjectName);

            messageDetails += "<br><strong>Priority Level: </strong>" + priorityLevel.PriorityLevelFullName;
            messageDetails += "<br><strong>Project Name: </strong>" + socialMediaRequest.SocialMediaRequestProjectName;
            messageDetails += "<hr>";
            messageDetails += "<strong>Station: </strong>" + station.StationName;
            messageDetails += "<br><strong>Station Handles: </strong><br>" + Functions.cmm_text(socialMediaRequest.SocialMediaHandles);
            messageDetails += "<hr>";
            messageDetails += "<strong>Competitor: </strong>" + competitorStation.StationName;
            messageDetails += "<br><strong>Competitor Handles: </strong><br>" + Functions.cmm_text(socialMediaRequest.CompetitorSocialMediaHandles);
            messageDetails += "<hr>";
            messageDetails += "<strong>Requested By: </strong>" + socialMediaRequest.AddedBy;
            messageDetails += "<br><strong>Requested Date: </strong>" + CMM.Functions.cmm_date(socialMediaRequest.DateAdded);
            messageDetails += "<hr>";
            messageDetails += "<strong>Requested Due Date: </strong>" + CMM.Functions.cmm_date(socialMediaRequest.DateRequestDue);
            messageDetails += "<hr>";
            messageDetails += "<strong>Notes (CMM Only): </strong><br>" + Functions.cmm_text(socialMediaRequest.Notes);
            messageDetails += "<hr>";
            email.Message = Functions.cmm_replace(email.Message, "[DETAILS]", messageDetails);
            email.Message = Functions.cmm_replace(email.Message, "[LINK]", link);
            email.Send();






        }
        /*************************************************************************/
    }
}
