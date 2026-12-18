
using System.Data;

namespace CMM
{
    public class HookExchangeWebAPI
    {
        public int SID = 0; // the Hook Exchange Song ID
        public int Hxlid = 0; //the Hook Exchange Hook list ID
        public int Xmlid = 0; //the sequence number of the song in the hook list containing the new hook
        public int Hookid = 0; //the Hook Exchange unique ID for the new hook
         public string Station = ""; //the station that ordered the hook
        public string Filename = ""; //the filename of the hook
        public int MBSID = 0; //the Mediabase Song ID
        public string Uploaddate = ""; //the date the hook was added to Hook Exchange
        public string Orderdate = "";//the date the hook list was ordered
        public int OID = 0; // the Hook Exchange OrderID(different than hxlid since you can have hook lists that don’t get ordered)
        public string Link = "";  //the URL to the hook for the order – use the link to play the hook


        public HookExchangeWebAPI() { }

        public static string GetUserName()
        {
            return GlobalSettings.GetValue(115);
        }

        public static string GetPassword()
        {
            return GlobalSettings.GetValue(116);
        }

        public static HookExchangeWebAPI[] GetData(int numDays = 7)
        {
            DataSet dataSet = null;
            var webservice = new CMM.com.hookexchange.HXM();

            string login = GetUserName();
            string password = GetPassword();

            HookExchangeWebAPI[] songList = new HookExchangeWebAPI[0];

            dataSet = webservice.chkNewHooks(login, password, numDays);
            string finalXML = dataSet.GetXml();

            songList = new HookExchangeWebAPI[dataSet.Tables[0].Rows.Count];
            //loop through all the recrods ands add it to the SongInformation lsit
            for (int counter = 0; counter < dataSet.Tables[0].Rows.Count; counter++)
            {
                #region
                songList[counter] = new HookExchangeWebAPI();

                songList[counter].SID = Functions.cmm_cint(dataSet.Tables[0].Rows[counter]["SID"]);
                songList[counter].Hxlid = Functions.cmm_cint(dataSet.Tables[0].Rows[counter]["Hxlid"]);
                songList[counter].Xmlid = Functions.cmm_cint(dataSet.Tables[0].Rows[counter]["Xmlid"]);
                songList[counter].Hookid = Functions.cmm_cint(dataSet.Tables[0].Rows[counter]["Hookid"]);
                songList[counter].SID = Functions.cmm_cint(dataSet.Tables[0].Rows[counter]["SID"]);
                songList[counter].Station = Functions.cmm_cstr(dataSet.Tables[0].Rows[counter]["Station"]);
                songList[counter].Filename = Functions.cmm_cstr(dataSet.Tables[0].Rows[counter]["Filename"]);
                songList[counter].MBSID = Functions.cmm_cint(dataSet.Tables[0].Rows[counter]["MBSID"]);
                songList[counter].Uploaddate = Functions.cmm_cstr(dataSet.Tables[0].Rows[counter]["Uploaddate"]);
                songList[counter].Orderdate = Functions.cmm_cstr(dataSet.Tables[0].Rows[counter]["Orderdate"]);
                songList[counter].OID = Functions.cmm_cint(dataSet.Tables[0].Rows[counter]["OID"]);
                songList[counter].Link = Functions.cmm_cstr(dataSet.Tables[0].Rows[counter]["Link"]);
                #endregion
            }

            return songList;
        }

    }
}