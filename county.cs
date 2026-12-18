using System;
using System.Data;
using System.Globalization;

namespace CMM
{
    public class CountySearch
    {

         public string MarketName = "";
         public string CountyName = "";
        public int CountyID = 0;

        private void LoadRecord(DataRow row)
        {
            try
            {
                this.MarketName = DatabaseConnect.DataRowField(row, "MarketName");
                this.CountyName = DatabaseConnect.DataRowField(row, "CountyName");
                this.CountyID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "CountyID"));
            }
            catch (Exception ex)
            {
                //*****************************************************
                
                //*****************************************************
                Log log = new Log("DataSource.LoadRecord", Functions.WebsiteRootLocation());
                log.AddNote("Error", ex.Message);
                log.sendEmail = true;
                log.ErrorLog();
                
            }
        }   

        public static CountySearch[] Search(string searchText)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            CountySearch[] countList = null;
            int counter = 0;

            try
            {
                
                data.StoredProcedure = "County_Process";
                data.AddParam("@Type", "county-search");
                data.AddParam("@SearchText", searchText);
                dt = data.GetData(true, "CountySearch.Search");
                countList = new CountySearch[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    countList[counter] = new CountySearch();
                    countList[counter].LoadRecord(row);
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

            return countList;

        }

    }
    public class County
    {
       
        public int CountyID = 0;
         public string CountyName = "";
        public int MarketID = 0;

        public County()
        {

        }

        public County(int countyID)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;

            try
            {
               
                data.StoredProcedure = "County_Process";
                data.AddParam("@Type", "county-information");
                data.AddParam("@CountyID", countyID);
                dt = data.GetData(true, "Function County.LoadData");

                foreach (DataRow row in dt.Rows)
                {
                    this.LoadRecord(row);
                    break;
                }
            }
            catch (Exception ex)
            {

                Log log = new Log("Survey.Load()", Functions.WebsiteRootLocation());
             //   log.AddNote("ProjectID", surveyID);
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
                this.CountyName = DatabaseConnect.DataRowField(row, "County");
                this.CountyID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "CountyID"));
                this.MarketID = Functions.cmm_cint(DatabaseConnect.DataRowField(row, "MarketID"));
            }
            catch (Exception ex)
            {
                
                Log log = new Log("County.LoadRecord", Functions.WebsiteRootLocation());
                log.AddNote("Error", ex.Message);
                log.sendEmail = true;
                log.ErrorLog();
                
            }
        }

        public static County[] Search(string searchText)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            County[] countyList = null;
            int counter = 0;
            int searchNumber = 0;

            if (Functions.cmm_isNumeric(searchText))
            {
                searchNumber = Functions.cmm_cint(searchText);
                searchText = "";
            }

            try
            {

                data.StoredProcedure = "County_Process";
                data.AddParam("@Type", "county-search");
                data.AddParam("@SearchText", searchText);
                data.AddParam("@SearchNumber", searchNumber);
                dt = data.GetData(true, "County.Search");
                countyList = new County[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    countyList[counter] = new County();
                    countyList[counter].LoadRecord(row);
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

            return countyList;

        }

        public static DropDownData[] DropDownListSearch(string searchText, string headerText = "", int findCountyID = 0)
        {
            CMM.DropDownData[] dropDownList = new CMM.DropDownData[0];

            CountySearch[] countyList = CountySearch.Search(searchText);

            int recordCounter = 0;
            if (countyList == null)
            {
                countyList = new CountySearch[0];
            }           

            if (!string.IsNullOrEmpty(headerText))
            {
                dropDownList = new CMM.DropDownData[countyList.Length + 1];
                dropDownList[recordCounter] = new DropDownData();
                dropDownList[recordCounter].DropDownValue = "0";
                dropDownList[recordCounter].DropDownDescription = headerText;
                recordCounter++;
            }
            else
            {
                dropDownList = new CMM.DropDownData[countyList.Length];
            }

            for (int counter = 0; counter < countyList.Length; counter++)
            {
                dropDownList[recordCounter] = new DropDownData();
                dropDownList[recordCounter].DropDownValue = countyList[counter].CountyID.ToString();
                dropDownList[recordCounter].DropDownDescription = countyList[counter].MarketName + ": " + countyList[counter].CountyName;
                recordCounter++;
            }

            if (findCountyID == 0)
            {
                return dropDownList;
            }

            bool foundCountyID = false;
            for (int counter = 0; counter < dropDownList.Length; counter++)
            {
                DropDownData option = dropDownList[counter];
                if (option.DropDownValue == dropDownList.ToString())
                {
                    foundCountyID = true;
                    break;
                }
            }

            //if the option is in the list return the list
            if (foundCountyID)
            {
                return dropDownList;
            }

            int listCounter = 0;

            DropDownData[] dropDownlistNew = new DropDownData[dropDownList.Length + 1];
            County county = new County(findCountyID);
            
            dropDownlistNew[listCounter] = new DropDownData();
            dropDownlistNew[listCounter].DropDownValue = county.CountyID.ToString();
            dropDownlistNew[listCounter].DropDownDescription = county.CountyName;
            listCounter++;

            for (int counter = 0; counter < dropDownList.Length; counter++)
            {
                DropDownData dropDownData = dropDownList[counter];

                dropDownlistNew[listCounter] = new DropDownData();
                dropDownlistNew[listCounter].DropDownValue = dropDownData.DropDownValue;
                dropDownlistNew[listCounter].DropDownDescription = dropDownData.DropDownDescription;
                listCounter++;
            }

            return dropDownlistNew;

        }
        public static DropDownData[] DropDownList(County[] countyList = null, string headerText = "")
        {
            int recordCounter = 0;
            if (countyList == null)
            {
                countyList = new County[0];
            }

            CMM.DropDownData[] dropDownList = null;

            if (!string.IsNullOrEmpty(headerText))
            {
                dropDownList = new CMM.DropDownData[countyList.Length + 1];
                dropDownList[recordCounter] = new DropDownData();
                dropDownList[recordCounter].DropDownValue = "0";
                dropDownList[recordCounter].DropDownDescription = headerText;
                recordCounter++;
            }
            else
            {
                dropDownList = new CMM.DropDownData[countyList.Length];
            }


            for (int counter = 0; counter < countyList.Length; counter++)
            {
                dropDownList[recordCounter] = new DropDownData();
                dropDownList[recordCounter].DropDownValue = countyList[counter].CountyID.ToString();
                dropDownList[recordCounter].DropDownDescription = countyList[counter].CountyName;
                recordCounter++;
            }

            return dropDownList;

        }
        public static County[] List(int marketID)
        {
            DatabaseConnect data = new DatabaseConnect();
            DataTable dt = null;
            County[] theList = null;
            int counter = 0;

            try
            {
               
                data.StoredProcedure = "County_Process";
                data.AddParam("@Type", "county-list");
                data.AddParam("@MarketID", marketID);
                dt = data.GetData(true, "County.List");
                theList = new County[dt.Rows.Count];

                foreach (DataRow row in dt.Rows)
                {
                    theList[counter] = new County();
                    theList[counter].LoadRecord(row);
                    counter++;
                }
            }
            catch (Exception ex)
            {
                Log log = new Log("County.List", Functions.WebsiteRootLocation());
                log.AddNote("Error", ex.Message);
                log.sendEmail = true;
                log.ErrorLog();
                
            }
            finally
            {
                data.Dispose();
            }

            return theList;
        }

        public string Link(string caption = "", bool newPage = false)
        {
            if (!string.IsNullOrEmpty(caption))
            {
                return CMM.Links.County(this.CountyID, caption, newPage);
            }
            else
            {
                return CMM.Links.County(this.CountyID, this.CountyName);
            }
        }
         public string TitleCase()
        {
            string tempCountyName = Functions.LowerCase(this.CountyName);
            
            // Creates a TextInfo based on the "en-US" culture.
            TextInfo titleCase = new CultureInfo("en-US", false).TextInfo;
            return titleCase.ToTitleCase(tempCountyName);

        }
    }
}
