using System;
using System.Data;
namespace CMM
{
    public class IHeartTrendReportRequestType
    {

        /*************************************************************************/
        /* VARIABLES */
        /*************************************************************************/
        #region

        /*************************************************************************/
        public const int IHEART_TRENDS_PDF_REQUEST_TYPE_NUM_OPTIONS = 3;
        public const int IHEART_TRENDS_PDF_REQUEST_TYPE_NO_REPORTS = 0;
        public const int IHEART_TRENDS_PDF_REQUEST_TYPE_STANDARD_REPORTS = 1;
        public const int IHEART_TRENDS_PDF_REQUEST_TYPE_CUSTOM_REPORTS = 2;
        /*************************************************************************/


        public int IHeartTrendPDFRequestTypeID = 0;
        public string IHeartTrendPDFRequestTypeName = "";
        #endregion

        #region

        public IHeartTrendReportRequestType()
        {

        }
        public IHeartTrendReportRequestType(int iHeartTrendsReportSubTypeID)
        {

           switch (iHeartTrendsReportSubTypeID)
            {
                case IHEART_TRENDS_PDF_REQUEST_TYPE_NO_REPORTS:
                    this.IHeartTrendPDFRequestTypeID = IHEART_TRENDS_PDF_REQUEST_TYPE_NO_REPORTS;
                    this.IHeartTrendPDFRequestTypeName = "No Report Delivery";
                    break;
                case IHEART_TRENDS_PDF_REQUEST_TYPE_STANDARD_REPORTS:
                    this.IHeartTrendPDFRequestTypeID = IHEART_TRENDS_PDF_REQUEST_TYPE_STANDARD_REPORTS;
                    this.IHeartTrendPDFRequestTypeName = "Standard Reports";
                    break;
                case IHEART_TRENDS_PDF_REQUEST_TYPE_CUSTOM_REPORTS:
                    this.IHeartTrendPDFRequestTypeID = IHEART_TRENDS_PDF_REQUEST_TYPE_CUSTOM_REPORTS;
                    this.IHeartTrendPDFRequestTypeName = "Custom Report Delivery";
                    break;

            }
        }
        #endregion


        #region       
     
        public static IHeartTrendReportRequestType[] List()
        {

            IHeartTrendReportRequestType[] list = new IHeartTrendReportRequestType[IHEART_TRENDS_PDF_REQUEST_TYPE_NUM_OPTIONS];

            for (int counter = 0; counter < list.Length; counter++)
            {
                list[counter] = new IHeartTrendReportRequestType(counter);
            }
           

            return list;

        }

        public static DropDownData[] DropDownList()
        {

            IHeartTrendReportRequestType[] theList = IHeartTrendReportRequestType.List();
            int rowCounter = -1;

            DropDownData[] dropDownList = new CMM.DropDownData[theList.Length];

            for (int counter = 0; counter < theList.Length; counter++)
            {
                rowCounter++;
                dropDownList[rowCounter] = new CMM.DropDownData();
                dropDownList[rowCounter].DropDownValue = theList[counter].IHeartTrendPDFRequestTypeID.ToString();
                dropDownList[rowCounter].DropDownDescription = theList[counter].IHeartTrendPDFRequestTypeName;
            }

            return dropDownList;

        }
        #endregion

    } //class 
}   //namespcae CMM