using System;
using System.Data;

namespace CMM
{
    public class MScoreWebService
    {
        /****************************************************************************************************/
        public int ErrorCode = 7;
         public string ErrorMessage = "1";
        public string UserName = "";
         public string Password = "";
        /****************************************************************************************************/


        public MScoreWebService()
        {
            GlobalSettings mediaMonitorUserName = new GlobalSettings(245);
            GlobalSettings mediaMonitorPassword = new GlobalSettings(246);
            this.UserName = mediaMonitorUserName.GlobalSettingValue;
            this.Password = mediaMonitorPassword.GlobalSettingValue;
        }

        public static int GetMediabaseSongID(string titleID)
        {
            //---------------------------------------------------------------------------------
            //this funciton will call the MediaMonitor Service and download the most recent Station Log
            //---------------------------------------------------------------------------------

            MediaMonitorsWebService mediaMonitorsWebService = new MediaMonitorsWebService();
            int mediabaseSongID = 0;

            var webservice = new CMM.com.mediamonitors.dataMScore.MscoreWS();
            
            DataSet dataSet = webservice.GetMBSongID(mediaMonitorsWebService.UserName, mediaMonitorsWebService.Password, titleID);
            string xmlData = dataSet.GetXml();

            for (int tableCounter = 0; tableCounter < dataSet.Tables.Count; tableCounter++)
            {
                DataTable dataTable = dataSet.Tables[tableCounter];

                for (int rowCounter = 0; rowCounter < dataTable.Rows.Count; rowCounter++)
                {
                    DataRow dataRow = dataTable.Rows[rowCounter];

                    for (int columnCounter = 0; columnCounter < dataTable.Columns.Count; columnCounter++)
                    {
                        DataColumn dataColumn = dataTable.Columns[columnCounter];
                        if (dataColumn.ColumnName == "MBParentSongID")
                        {
                            mediabaseSongID = CMM.Functions.cmm_cint(dataRow.ItemArray[columnCounter]);
                            if (mediabaseSongID == 0)
                            {
                                mediabaseSongID = -1;
                            }
                            break;
                        }
                    }
                }
            }
            return mediabaseSongID;
        }
    }
}
