

namespace CMM
{
    public class Links
    {

        public static string Link(string url, string caption = "", bool newPage = false, bool buttonStyle = false)
        {
            string link = "";
            string target = "";
            string buttonClass= "";
            link = url;

            if (string.IsNullOrEmpty(caption))
            {
                caption = url;
            }

            if (newPage)
            {
                target = " target='blank'";
            }

            if (buttonStyle)
            {
                buttonClass = " btn btn-cmm";
            }
            link = "<a href='" + link + "'" + target + buttonClass + "> " + caption + "</a>";

            return link;

        }
        public static string Amazon(int rewardID, string caption = "", bool showHREF = true, bool newPage = false)
        {
            string link = "";
            string target = "";

            if (caption == "")
            {
                AmazonReward amazon = new AmazonReward(rewardID);
                caption = amazon.RewardCode;
            }

            link = Functions.WebsiteRootLocation() + "rfm-amazon/amazon-index.aspx?RewardID=" + rewardID;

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
       
        public static string NationalMusic(int formatID, string caption = "", bool showHREF = true, bool newPage = false)
        {
            string link = "";
            string target = "";

            if (caption == "")
            {
                Format format = new Format(formatID);
                caption = format.FormatName;
            }

            link = Functions.WebsiteRootLocation() + "national-music/national-music-home.aspx?FormatID=" + formatID;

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
        public static string ConsolidatedReport(int reportID, string caption = "", bool showHREF = true, bool newPage = false)
        {
            string link = "";
            string target = "";

            if (caption == "")
            {
                CMM.ConsolidatedReport report = new CMM.ConsolidatedReport(reportID);
                caption = report.ReportName;
            }

            link = Functions.WebsiteRootLocation() + "consolidated-reports/consolidated-home.aspx?ReportID=" + reportID;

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
        public static string KnowledgeBase(int articleID, string caption = "", bool showHREF = true, bool newPage = false)
        {
            string link = "";
            string target = "";

            if (caption == "")
            {
                CMM.KnowledgeBase kb = new CMM.KnowledgeBase(articleID);
                caption = kb.Title;
            }

            link = Functions.WebsiteRootLocation() + "knowledgebase/kb-home.aspx?ArticleID=" + articleID;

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

        
        public static string CriticalMassMediaApp(int appID, string caption = "", bool showHREF = true, bool newPage = false)
        {
            string link = "";
            string target = "";

            if (caption == "")
            {
                CMM.CriticalMassMediaApp cmmApp = new CMM.CriticalMassMediaApp(appID);
                caption = cmmApp.AppName;
            }

            link = Functions.WebsiteRootLocation() + "criticalmassmedia-app/criticalmassmedia-app-home.aspx?CriticalMassMediaAppID=" + appID;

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
        public static string SalesOrder(int salesOrderID, string caption = "", bool showHREF = true, bool newPage = false)
        {
            string link = "";
            string target = "";

	        if (caption == "")
            {
                SalesOrder salesOrder = new SalesOrder(salesOrderID);
                caption = salesOrder.SalesOrderName;
            }

            link = Functions.WebsiteRootLocation() + "salesorder/salesorder-home.aspx?SalesOrderID=" + salesOrderID;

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


        public static string SportsLeague(int sportsLeagueID, string caption = "", bool showHREF = true, bool newPage = false)
        {
            string link = "";
            string target = "";

            if (string.IsNullOrEmpty(caption))
            {
                SportsLeague sportsLeague = new SportsLeague(sportsLeagueID);
                caption = sportsLeague.SportsLeagueName; ;
            }

            link = Functions.WebsiteRootLocation() + "sports-league/sports-league-home.aspx?SportsLeagueID=" + sportsLeagueID;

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

        public static string SportsTeam(int sportsTeamID, string caption = "", bool showHREF = true, bool newPage = false)
        {
            string link = "";
            string target = "";

            if (string.IsNullOrEmpty(caption))
            {
                SportsTeam sportsTeam = new SportsTeam(sportsTeamID);
                caption = sportsTeam.SportsTeamName; ;
            }

            link = Functions.WebsiteRootLocation() + "sports-team/sports-team-home.aspx?SportsTeamID=" + sportsTeamID;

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

        public static string Song(int songID, string caption = "", bool showHREF = true, bool newPage = false)
        {
            string link = "";
            string target = "";

            if (caption == "")
            {
                Song song = new Song(songID);
                caption = song.ArtistTitle() ;
            }

            link = Functions.WebsiteRootLocation() + "songs/song-home.aspx?SongID=" + songID;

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
        public static string HookExchange(string hookExchangeHook)
        {
            string link = "";

            if (!string.IsNullOrEmpty(hookExchangeHook))
            {
                link = "<a href=\"" + hookExchangeHook + "\" target=\"hook\"><span class=\"bi bi-music-note-beamed\">&nbsp;</a>";
            }
            
            else
            {
                link = "";
            }
           


            return link;

        }
        public static string Project(int projectID, string caption = "", bool showHREF = true, bool newPage = false, bool buttonStyle = false)
        {
            string link = "";
            string target = "";
            string buttonClass = "";

            if (string.IsNullOrEmpty(caption))
            {
                Project project = new Project(projectID);
                caption = project.ProjectNameFull;
            }

            link = Functions.WebsiteIntranet() + "salesorder/salesorder-home.aspx?ProjectID=" + projectID;

            if (buttonStyle)
            {
                buttonClass = "class=\"btn btn-cmm\"";
            }
            if (showHREF)
            {
                if (newPage)
                {
                    target = " target=\"_blank\"";
                }

                link = "<a href=\"" + link + "\"" + target + buttonClass + ">" + caption + "</a>";
            }

            return link;

        }

        public static string EmailTemplateVerbiage(int emailTemplateVerbiageID, string caption = "", bool showHREF = true, bool newPage = false)
        {
            string link = "";
            string target = "";

            if (string.IsNullOrEmpty(caption))
            {
                EmailTemplateVerbiage emailTemplateVerbiage = new EmailTemplateVerbiage(emailTemplateVerbiageID);
                caption = emailTemplateVerbiage.Description;
            }

            link = Functions.WebsiteRootLocation() + "email-templates/email-verbiage-home.aspx?DefaultTextID=" + emailTemplateVerbiageID;
         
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

        public static string TroubleTicketSystemType(int troubleTicketSystemTypeID, string caption = "", bool showHREF = true, bool newPage = false)
        {
            string link = "";
            string target = "";

            if (string.IsNullOrEmpty(caption))
            {
                TroubleTicketSystemType troubleTicketSystemType = new TroubleTicketSystemType(troubleTicketSystemTypeID);
                caption = troubleTicketSystemType.TroubleTicketSystemTypeName;
            }

            link = Functions.WebsiteRootLocation() + "trouble-ticket-system-type/trouble-ticket-system-type-home.aspx?TroubleTicketSystemTypeID=" + troubleTicketSystemTypeID;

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
        public static string TroubleTicketSystemIssue(int troubleTicketSystemIssueID, string caption = "", bool showHREF = true, bool newPage = false)
        {
            string link = "";
            string target = "";

            if (string.IsNullOrEmpty(caption))
            {
                TroubleTicketSystemIssue troubleTicketSystemIssue = new TroubleTicketSystemIssue(troubleTicketSystemIssueID);
                caption = troubleTicketSystemIssue.TroubleTicketSystemIssueShortName;
            }

            link = Functions.WebsiteRootLocation() + "trouble-ticket-system-issue/trouble-ticket-system-issue-home.aspx?TroubleTicketSystemIssueID=" + troubleTicketSystemIssueID;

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

        public static string HookSelector(int projectID, string caption = "", bool showHREF = true, bool newPage = false)
        {
            string link = "";
            string target = "";

            if (string.IsNullOrEmpty(caption))
            {
                Project project = new Project(projectID);
                caption = project.ProjectNameFull;
            }

            link = Functions.WebsiteRootLocation() + "hookselector/hookselector-home.aspx?ProjectID=" + projectID;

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
        public static string Market(int marketID, string caption = "", bool showHREF = true, bool newPage = false)
        {
            string link = "";
            string target = "";

            if (caption == "")
            {
                Market market = new Market(marketID);
                caption = market.MarketName;
            }

            link = Functions.WebsiteRootLocation() + "market/market-home.aspx?MarketID=" + marketID;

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
        public static string County(int countyID, string caption = "", bool showHREF = true, bool newPage = false)
        {
            string link = "";
            string target = "";

            if (caption == "")
            {
                County county = new County(countyID);
                caption = county.CountyName;
            }

            link = Functions.WebsiteRootLocation() + "county/county-home.aspx?CountyID=" + countyID;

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
        public static string ProjectType(int projectTypeID, string caption = "", bool showHREF = true, bool newPage = false)
        {
            string link = "";
            string target = "";

            if (caption == "")
            {
                ProjectType projectType = new ProjectType(projectTypeID);
                caption = projectType.ProjectTypeName;
            }

            link = Functions.WebsiteRootLocation() + "project-type/project-type-home.aspx?ProjectTypeID=" + projectTypeID;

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


        public static string Station(int stationID, string caption = "", bool showHREF = true, bool newPage = false)
        {
            string link = "";
            string target = "";

            if (caption == "")
            {
                Station station = new Station(stationID);
                caption = station.StationName;
            }

            link = Functions.WebsiteRootLocation() + "station/station-home.aspx?StationID=" + stationID;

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

        public static string TalentShow(int talentShowID, string caption = "", bool showHREF = true, bool newPage = false)
        {
            string link = "";
            string target = "";

            if (caption == "")
            {
                TalentShow talentShow = new TalentShow(talentShowID);
                caption = talentShow.TalentShowName;
            }

            link = Functions.WebsiteRootLocation() + "talent-show/talent-show-home.aspx?TalentShowID=" + talentShowID;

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

        public static string Personnel(int personnelID, string caption = "", bool showHREF = true, bool newPage = false)
        {
            string link = "";
            string target = "";

            if (string.IsNullOrEmpty(caption))
            {
                Personnel personnel = new Personnel(personnelID);
                caption = personnel.Name;
            }

            link = Functions.WebsiteRootLocation() + "personnel/personnel-home.aspx?PersonnelID=" + personnelID;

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
        public static string Owner(int ownerID, string caption = "", bool showHREF = true, bool newPage = false)
        {
            string link = "";
            string target = "";

            if (string.IsNullOrEmpty(caption))
            {
                Owner owner = new Owner(ownerID);
                caption = owner.OwnerName;
            }

            link = Functions.WebsiteRootLocation() + "owner/owner-home.aspx?OwnerID=" + ownerID;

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
        public static string Format(int formatID, string caption = "", bool showHREF = true, bool newPage = false)
        {
            string link = "";
            string target = "";

            if (string.IsNullOrEmpty(caption))
            {
                Format format = new Format(formatID);
                caption = format.FormatName;
            }

            link = Functions.WebsiteRootLocation() + "format/format-home.aspx?FormatID=" + formatID;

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
        public static string MarketDivision(int marketDivisionID, string caption = "", bool showHREF = true, bool newPage = false)
        {
            string link = "";
            string target = "";

            if (string.IsNullOrEmpty(caption))
            {
                MarketDivision marketDivision = new MarketDivision(marketDivisionID);
                caption = marketDivision.MarketDivisionName; ;
            }

            link = Functions.WebsiteRootLocation() + "market-division/market-division-home.aspx?MarketDivisionID=" + marketDivisionID;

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

        public static string MarketRegion(int marketRegionID, string caption = "", bool showHREF = true, bool newPage = false)
        {
            string link = "";
            string target = "";

            if (string.IsNullOrEmpty(caption))
            {
                MarketRegion marketRegion = new MarketRegion(marketRegionID);
                caption = marketRegion.MarketRegionName; ;
            }

            link = Functions.WebsiteRootLocation() + "market-region/market-region-home.aspx?MarketRegionID=" + marketRegionID;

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

        public static string MediabaseFormat(int mediabaseFormatID, string caption = "", bool showHREF = true, bool newPage = false)
        {
            string link = "";
            string target = "";

            if (string.IsNullOrEmpty(caption))
            {
                Mediabase.MediabaseFormat mediabaseFormat = new Mediabase.MediabaseFormat(mediabaseFormatID);
                caption = mediabaseFormat.MediabaseFormatName;
            }

            link = Functions.WebsiteRootLocation() + "mediabase-format/mediabase-format-home.aspx?MediabaseFormatID=" + mediabaseFormatID;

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
        public static string MediabaseMarket(int mediabaseMarketID, string caption = "", bool showHREF = true, bool newPage = false)
        {
            string link = "";
            string target = "";

            if (string.IsNullOrEmpty(caption))
            {
                MediabaseMarket mediabaseMarket = new MediabaseMarket(mediabaseMarketID);
                caption = mediabaseMarket.MediabaseMarketName;
            }

            link = Functions.WebsiteRootLocation() + "mediabase-market/mediabase-market-home.aspx?MediabaseMarketID=" + mediabaseMarketID;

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
        public static string MediaMonitorStation(int mediaMonitorLogStationID, string caption = "", bool showHREF = true, bool newPage = false)
        {
            string link = "";
            string target = "";

            if (string.IsNullOrEmpty(caption))
            {
                MediaMonitorStation mediaMonitorStation = new MediaMonitorStation(mediaMonitorLogStationID);
                caption = mediaMonitorStation.StationCalls;
            }

            link = Functions.WebsiteRootLocation() + "media-monitor-station/media-monitor-station-home.aspx?MediaMonitorLogStationID=" + mediaMonitorLogStationID;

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

        public static string MediabaseStation(int mediabaseStationID, string caption = "", bool showHREF = true, bool newPage = false)
        {
            string link = "";
            string target = "";

            if (string.IsNullOrEmpty(caption))
            {
                Mediabase.MediabaseStation mediabseStation = new Mediabase.MediabaseStation(mediabaseStationID);
                caption = mediabseStation.MediabaseStationName;
            }

            link = Functions.WebsiteRootLocation() + "mediabase-station/mediabase-station-home.aspx?MediabaseStationID=" + mediabaseStationID;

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
        public static string MediabaseOwner(int mediabaseOwnerID, string caption = "", bool showHREF = true, bool newPage = false)
        {
            string link = "";
            string target = "";

            if (string.IsNullOrEmpty(caption))
            {
                Mediabase.MediabaseOwner mediabaseOwner = new Mediabase.MediabaseOwner(mediabaseOwnerID);
                caption = mediabaseOwner.MediabaseOwnerName;
            }

            link = Functions.WebsiteRootLocation() + "mediabase-owner/mediabase-owner-home.aspx?MediabaseOwnert=ID=" + mediabaseOwnerID;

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
        public static string Breakout(int breakoutID, string caption = "", bool showHREF = true, bool newPage = false)
        {
            string link = "";
            string target = "";

            if (string.IsNullOrEmpty(caption))
            {
                Breakout breakout = new Breakout(breakoutID);
                caption = breakout.BreakoutName;
            }

            link = Functions.WebsiteRootLocation() + "breakout/breakout-home.aspx?BreakoutID=" + breakoutID;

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

        public static string SurveyPanel(int surveyPanelID, string caption = "", bool showHREF = true, bool newPage = false)
        {
            string link = "";
            string target = "";

            if (string.IsNullOrEmpty(caption))
            {
                SurveyPanel surveyPanel = new SurveyPanel(surveyPanelID);
                caption = surveyPanel.SurveyPanelName;
            }

            link = Functions.WebsiteRootLocation() + "surveypanel/surveypanel-home.aspx?SurveyPanelID=" + surveyPanelID;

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
        public static string Vendor(int vendorID, string caption = "", bool showHREF = true, bool newPage = false)
        {
            string link = "";
            string target = "";

            if (string.IsNullOrEmpty(caption))
            {
                Vendor vendor = new Vendor(vendorID);
                caption = vendor.VendorName;
            }

            link = Functions.WebsiteRootLocation() + "vendor/vendor-home.aspx?VendorID=" + vendorID;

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

        public static string RecordLabel(int recordLabelID, string caption = "", bool showHREF = true, bool newPage = false)
        {
            string link = "";
            string target = "";

            if (string.IsNullOrEmpty(caption))
            {
                RecordLabel recordLabel = new RecordLabel(recordLabelID);
                caption = recordLabel.RecordLabelName;
            }

            link = Functions.WebsiteRootLocation() + "record-label/record-label-home.aspx?RecordLabelID=" + recordLabelID;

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
        public static string RecordLabelGroup(int recordLabelGroupID, string caption = "", bool showHREF = true, bool newPage = false)
        {
            string link = "";
            string target = "";

            if (string.IsNullOrEmpty(caption))
            {
                RecordLabelGroup recordLabelGroup = new RecordLabelGroup(recordLabelGroupID);
                caption = recordLabelGroup.RecordLabelGroupName;
            }

            link = Functions.WebsiteRootLocation() + "record-label-group/record-label-group-home.aspx?RecordLabelGroupID=" + recordLabelGroupID;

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

        public static string Tempo(int tempoID, string caption = "", bool showHREF = true, bool newPage = false)
        {
            string link = "";
            string target = "";

            if (string.IsNullOrEmpty(caption))
            {
                Tempo tempo = new Tempo(tempoID);
                caption = tempo.TempoValue;
            }

            link = Functions.WebsiteRootLocation() + "tempo/tempo-home.aspx?TempoID=" + tempoID;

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

        public static string GSelectorDatabase(int gSelectorServerDatabaseID, string caption = "", bool showHREF = true, bool newPage = false)
        {
            string link = "";
            string target = "";

            if (string.IsNullOrEmpty(caption))
            {
                CMM.CMMGSelectorServerStation gSelectorStation = new CMMGSelectorServerStation(gSelectorServerDatabaseID, true);
                caption = gSelectorStation.GetFullName();
            }

            link = Functions.WebsiteRootLocation() + "gselector-station-database/gselector-station-database-home.aspx?GSelectorServerDatabaseID=" + gSelectorServerDatabaseID;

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

        public static string Genre(int genreID, string caption = "", bool showHREF = true, bool newPage = false)
        {
            string link = "";
            string target = "";

            if (string.IsNullOrEmpty(caption))
            {
                Genre genre = new Genre(genreID);
                caption = genre.GenreName;
            }

            link = Functions.WebsiteRootLocation() + "genre/genre-home.aspx?GenreID=" + genreID;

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

        public static string GenreBraod(int genreBroadID, string caption = "", bool showHREF = true, bool newPage = false)
        {
            string link = "";
            string target = "";

            if (string.IsNullOrEmpty(caption))
            {
                GenreBroad genreBroad = new GenreBroad(genreBroadID);
                caption = genreBroad.GenreBroadName;
            }

            link = Functions.WebsiteRootLocation() + "genre-broad/genre-broad-home.aspx?GenreBroadID=" + genreBroadID;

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

        public static string EraType(int eraTypeID, string caption = "", bool showHREF = true, bool newPage = false)
        {
            string link = "";
            string target = "";

            if (string.IsNullOrEmpty(caption))
            {
                EraType eraType = new EraType(eraTypeID);
                caption = eraType.EraTypeName;
            }

            link = Functions.WebsiteRootLocation() + "era-type/era-type-home.aspx?EraTypeID=" + eraTypeID;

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

        public static string SurveyQuestion(int surveyQuestionID, string caption = "", bool showHREF = true, bool newPage = false)
        {
            string link = "";
            string target = "";

            if (caption == "")
            {
                SurveyQuestion surveyQuestion = new SurveyQuestion(surveyQuestionID);
                caption = surveyQuestion.StoreQuestion;
            }

            link = Functions.WebsiteRootLocation() + "surveyquestion/index.aspx?SurveyQuestionID=" + surveyQuestionID;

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
        public static string SurveyPanelSurveyLink(int surveyPanelID, int surveyID, string surveyPanelName = "")
        {
            string link = "";

            if (string.IsNullOrEmpty(surveyPanelName))
            {
                if (surveyPanelID == 0)
                {
                    surveyPanelName = "All Survey Panels";
                }
                
            }

            link = "<a href=\"" + Functions.WebsiteRootLocation() +  "surveypanel/surveypanel.aspx?SurveyID=" + surveyID + "&SurveyPanelID=" + surveyPanelID + "\">" + surveyPanelName + "</a>";
            return link;

        }
        public static string User(int userID, string caption = "", bool showHREF = true, bool newPage = false)
        {
            string link = "";
            string target = "";

            if (userID == 0)
            {
                link = "N/A";
            }

            if ((string.IsNullOrEmpty(caption)) & (userID > 0))
            {
              //  User user = new User(userID);
              //  caption = user.Email;
            }


            link = Functions.WebsiteRootLocation() + "user/user-home.aspx?UserID=" + userID;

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
        public static string UserSurvey(int userSurveyID, string caption = "", bool showHREF = true, bool newPage = false)
        {
            string link = "";
            string target = "";

            if (caption == "")
            {
                UserSurvey userSurvey = new UserSurvey(userSurveyID);
                caption = userSurvey.UserSurveyID.ToString();
            }

            link = Functions.WebsiteRootLocation() + "usersurvey/usersurvey-home.aspx?UserSurveyID=" + userSurveyID;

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
        public static string Page(int pageID, string caption = "", bool showHREF = true, bool newPage = false)
        {
            string link = "";
            string target = "";

            if (caption == "")
            {
                caption = pageID.ToString();
            }

            link = Functions.WebsiteRootLocation() + "admin/admin-page-home.aspx?PageID=" + pageID;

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
    

        public static string DocumentImageLink(string fileName, string folder = "")
        {
            string urlPage = DocumentLink(fileName, folder);

            string imageLink = "";

            imageLink = "<img class='img-fluid' src='" + urlPage + "'>";
            
            return imageLink;
        }
        public static string DocumentAudioLink(string fileName, string folder = "")
        {
            string urlPage = DocumentLink(fileName, folder);

            string audioLink = "";

            audioLink = "<audio webkit-playsinline=\"true\" playsinline=\"true\">" +
                            "<source id=\"mp3_src\" src=\"" + urlPage + "\" type=\"audio/mpeg\">"  +                                      
                        "</audio>";

            return audioLink;
        }
        public static string DocumentVideoLink(string fileName, string folder = "")
        {
            string urlPage = DocumentLink(fileName, folder);

            string videoLink = "";

            videoLink = "<video webkit-playsinline=\"true\" playsinline=\"true\">" +
                           "<source src=\"" + urlPage + "\" type=\"video/mp4\">" +
                       "</video>";

            return videoLink;
        }
        public static string DocumentPDFLink(string fileName, string folder = "")
        {
            string urlPage = DocumentLink(fileName, folder);

            string pdfLink = "";

            pdfLink = "<a class='pointer' target=\"_blank\" href=\"" + urlPage + "\"><img src='" + Functions.WebsiteRootLocation() + "images/icon-pdf.png'></a>";
            pdfLink = Functions.cmm_replace(pdfLink, "\\", "/");


            return pdfLink;
        }

        public static string DocumentDocumentLink(string fileName, string folder = "")
        {
            string urlPage = DocumentLink(fileName, folder);

            string fileLink = "";

            fileLink = "<a class='pointer' target=\"_blank\" href=\"" + urlPage + "\"><img src='" + Functions.WebsiteRootLocation() + "images/icon_download.png'></img></a>";
            fileLink = Functions.cmm_replace(fileLink, "\\", "/");


            return fileLink;
        }
        public static string DocumentLink(string fileName, string folder = "")
        {
            string urlPage = "";
	
            if (string.IsNullOrEmpty(folder))
            {
                urlPage = Functions.WebsiteRootLocation() + "vd-Documents/" + fileName;
            }
            else
            {
                urlPage = Functions.WebsiteRootLocation() + "vd-Documents/" + folder + "/" + fileName;
            }
            urlPage = Functions.cmm_replace(urlPage, "\\","/");
	
           return urlPage;
        }
        public static string PDFLink(string fullPath)
        {
            string urlPage = "";
            urlPage = "<a class='pointer' target=\"_blank\" href=\"" + fullPath + "\"><img src='" + Functions.WebsiteRootLocation() + "images//icon-pdf.png'><//a>";
            urlPage = Functions.cmm_replace(urlPage, "\\", "/");
            return urlPage;
        }


        public static string NielsenFormat(int nielsenFormatID, string caption = "", bool showHREF = true, bool newPage = false)
        {
            string link = "";
            string target = "";

            if (string.IsNullOrEmpty(caption))
            {
                NielsenFormat nielsenFormat = new NielsenFormat(nielsenFormatID);
                caption = nielsenFormat.NielsenFormatName;
            }

            link = Functions.WebsiteRootLocation() + "nielsen-format/nielsen-format-home.aspx?NielsenFormatID=" + nielsenFormatID;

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
        public static string NielsenMarket(int nielsenMarketID, string caption = "", bool showHREF = true, bool newPage = false)
        {
            string link = "";
            string target = "";

            if (string.IsNullOrEmpty(caption))
            {
                NielsenMarket nielsenMarket = new NielsenMarket(nielsenMarketID);
                caption = nielsenMarket.NielsenMarketName;
            }

            link = Functions.WebsiteRootLocation() + "nielsen-market/nielsen-market-home.aspx?NielsenMarketID=" + nielsenMarketID;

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

        public static string ActOneFormat(int actOneFormatID, string caption = "", bool showHREF = true, bool newPage = false)
        {
            string link = "";
            string target = "";

            if (string.IsNullOrEmpty(caption))
            {
                ActOneFormat format = new ActOneFormat(actOneFormatID);
                caption = format.ActOneFormatName;
            }

            link = Functions.WebsiteRootLocation() + "actone-format/actone-format-home.aspx?ActOneFormatID=" + actOneFormatID;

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
        public static string ActOneMarket(int actOneMarketID, string caption = "", bool showHREF = true, bool newPage = false)
        {
            string link = "";
            string target = "";

            if (string.IsNullOrEmpty(caption))
            {
                ActOneMarket market = new ActOneMarket(actOneMarketID);
                caption = market.ActOneMarketName;
            }

            link = Functions.WebsiteRootLocation() + "actone-market/actone-market-home.aspx?ActOneMarketID=" + actOneMarketID;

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

        public static string BIAFormat(int biaFormatID, string caption = "", bool showHREF = true, bool newPage = false)
        {
            string link = "";
            string target = "";

            if (string.IsNullOrEmpty(caption))
            {
                BIAFormat format = new BIAFormat(biaFormatID);
                caption = format.BIAFormatName;
            }

            link = Functions.WebsiteRootLocation() + "bia-format/bia-format-home.aspx?BIAFormatID=" + biaFormatID;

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
        public static string BIAMarket(int biaMarketID, string caption = "", bool showHREF = true, bool newPage = false)
        {
            string link = "";
            string target = "";

            if (string.IsNullOrEmpty(caption))
            {
                ActOneMarket market = new ActOneMarket(biaMarketID);
                caption = market.ActOneMarketName;
            }

            link = Functions.WebsiteRootLocation() + "bia-market/bia-market-home.aspx?BIAMarketID=" + biaMarketID;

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

        public static string AdminColor(int colorID, string caption = "", bool showHREF = true, bool newPage = false)
        {
            string link = "";
            string target = "";

            if (string.IsNullOrEmpty(caption))
            {
                AdminColor adminColor  = new AdminColor(colorID);
                caption = adminColor.ColorName;
            }

            link = Functions.WebsiteRootLocation() + "admin/color/color-home.aspx?ColorID=" + colorID;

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
        public static string AdminDocumentStyle(int adminDocumentStyleID, string caption = "", bool showHREF = true, bool newPage = false)
        {
            string link = "";
            string target = "";

            if (string.IsNullOrEmpty(caption))
            {
                AdminDocumentStyle adminDocumentStyle = new AdminDocumentStyle(adminDocumentStyleID);
                caption = adminDocumentStyle.AdminDocumentStyleName;
            }

            link = Functions.WebsiteRootLocation() + "admin/document-style/document-style-home.aspx?AdminDocumentStyleID=" + adminDocumentStyleID;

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

        public static string TapScanFormat(int tapScanFormatID, string caption = "", bool showHREF = true, bool newPage = false)
        {
            string link = "";
            string target = "";

            if (string.IsNullOrEmpty(caption))
            {
                TapScanFormat format = new TapScanFormat(tapScanFormatID);
                caption = format.TapScanFormatName;
            }

            link = Functions.WebsiteRootLocation() + "tapscan-format/tapscan-format-home.aspx?TapScanFormatID=" + tapScanFormatID;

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
        public static string TapScanMarket(int tapScanMarketID, string caption = "", bool showHREF = true, bool newPage = false)
        {
            string link = "";
            string target = "";

            if (string.IsNullOrEmpty(caption))
            {
                TapScanMarket market = new TapScanMarket(tapScanMarketID);
                caption = market.TapScanMarketName;
            }

            link = Functions.WebsiteRootLocation() + "tapscan-market/tapscan-market-home.aspx?TapScanMarketID=" + tapScanMarketID;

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

        public static string IHeartMediaFormat(int iHeartMediaFormatID, string caption = "", bool showHREF = true, bool newPage = false)
        {
            string link = "";
            string target = "";

            if (string.IsNullOrEmpty(caption))
            {
                IHeartMediaFormat format = new IHeartMediaFormat(iHeartMediaFormatID);
                caption = format.IHeartMediaFormatName;
            }

            link = Functions.WebsiteRootLocation() + "iheartmedia-format/iheartmedia-format-home.aspx?iHeartMediaFormatID=" + iHeartMediaFormatID;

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
        public static string IHeartMediaMarket(int iHeartMediaMarketID, string caption = "", bool showHREF = true, bool newPage = false)
        {
            string link = "";
            string target = "";

            if (string.IsNullOrEmpty(caption))
            {
                TapScanMarket market = new TapScanMarket(iHeartMediaMarketID);
                caption = market.TapScanMarketName;
            }

            link = Functions.WebsiteRootLocation() + "iheartmedia-market/iheartmedia-market-home.aspx?iHeartMediaMarketID=" + iHeartMediaMarketID;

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

        public static string TritonMarket(int tritonMarketID, string caption = "", bool showHREF = true, bool newPage = false)
        {
            string link = "";
            string target = "";

            if (string.IsNullOrEmpty(caption))
            {
                TritonMarket market = new TritonMarket(tritonMarketID);
                caption = market.TritonMarketName;
            }

            link = Functions.WebsiteRootLocation() + "triton-market/triton-market-home.aspx?TritonMarketID=" + tritonMarketID;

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
        public static string TritonFormat(int tritonFormatID, string caption = "", bool showHREF = true, bool newPage = false)
        {
            string link = "";
            string target = "";

            if (string.IsNullOrEmpty(caption))
            {
                TritonFormat format = new TritonFormat(tritonFormatID);
                caption = format.TritonFormatName;
            }

            link = Functions.WebsiteRootLocation() + "triton-format/triton-format-home.aspx?TritonFormatID=" + tritonFormatID;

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
    }
}
