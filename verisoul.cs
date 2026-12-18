using DocumentFormat.OpenXml.Wordprocessing;
using System;
using System.Collections.Generic;
using System.Diagnostics.Eventing.Reader;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Security.Authentication;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading.Tasks;
using static CMM.AudienceDefinition;
using static CMM.ResearchAnalystReport;

namespace CMM
{
    public class VerisoulCMM
    {
        public const string API_KEY_PRODUCTION = "ub1aWzqpuSrdP6m2xtdudEViGKEjtcqHSICfg93e";
        public const string API_KEY_SANDBOX = "PxW0iJYg5oBmUk7WzcQPCYNJAWiOVn0afzWUl2kU";

        public const string PROJECT_ID_PRODUCTION = "8a3da48c-1349-438c-a8ad-eab498c95199";
        public const string PROJECT_ID_SANDBOX = "f922d8d2-60f7-4499-84d6-45872c51e457";

        public const string API_URL_PRODUCTION = "https://api.prod.verisoul.ai";
        public const string API_URL_SANDBOX = "https://api.sandbox.verisoul.ai";

        public const string BUNDLE_JS_URL_PRODUCTION = "https://vs.research.fm/bundle.js";
        public const string BUNDLE_JS_URL_SANDBOX = "https://sandbox.vs.research.fm/bundle.js";

        public static string GetProjectID()
        {
            string productionID = "";
            bool isDev = CMM.Functions.DebugStatus();
            isDev = false;

            if (!isDev)
            {
                productionID = PROJECT_ID_PRODUCTION;
            }
            else
            {
                productionID = PROJECT_ID_SANDBOX;
            }

            return productionID;

        }
        public static string GetAPIKey()
        {
            string apiKeyID = "";
            bool isDev = CMM.Functions.DebugStatus();
            isDev = false;

            if (!isDev)
            {
                apiKeyID = API_KEY_PRODUCTION;
            }
            else
            {
                apiKeyID = API_KEY_SANDBOX;
            }

            return apiKeyID;
        }

        public static string GetAPUrl()
        {
            string apiURL = "";
            bool isDev = CMM.Functions.DebugStatus();
            isDev = false;

            if (!isDev)
            {
                apiURL = API_URL_PRODUCTION;
            }
            else
            {
                apiURL = API_URL_SANDBOX;
            }

            return apiURL;
        }
        public static string GetBundleJS()
        {
            string bundleJS_URL = "";
            bool isDev = CMM.Functions.DebugStatus();

            isDev = false;
            if (!isDev)
            {
                bundleJS_URL = BUNDLE_JS_URL_PRODUCTION;
            }
            else
            {
                bundleJS_URL = BUNDLE_JS_URL_SANDBOX;
            }

            return bundleJS_URL;
        }


        public static void UpdateUserSurveySessionID(int userSurveyID,  string sessionID)
        {
            CMM.UserSurvey.Update(userSurveyID, "VerisoulSessionID", sessionID);
        }

       public static async void GetDecision(CMM.UserSurvey userSurvey)
        {
            string apiKey = GetAPIKey();
            string getAPIUrl = GetAPUrl();

            //api key for sandbox
            var client = new VerisoulAuthenticateClient(apiKey: apiKey, baseUrl: getAPIUrl);
            var result = await client.AuthenticateAsync(
                sessionId: userSurvey.VerisoulSessionID,
                accountId: userSurvey.UserSurveyID.ToString(),
                groupID: userSurvey.ProjectID.ToString(),
                surveyPanelID: userSurvey.SurveyPanelID.ToString()
            );
            userSurvey.sessionAuthenticateResponse = result;

            
        }
        public static bool IsDuplicate(CMM.UserSurvey userSurvey)
        {
            return IsDuplicate(userSurvey.sessionAuthenticateResponse);
        }

        public static CMM.UserSurvey UpdateFinalStatus(CMM.UserSurvey userSurvey)
        {
            CMM.Project project = new Project();

            //if we don't have a final status, then let's see if we want to update the status
            if ((string.IsNullOrEmpty(userSurvey.FinalStatus)))
            {
                //let's get the decision
                CMM.VerisoulCMM.GetDecision(userSurvey);

                SessionAuthenticateResponse responseResult = userSurvey.sessionAuthenticateResponse;

                if (Functions.LowerCase(responseResult.Decision) == "fake")
                {
                    project = new Project(userSurvey.ProjectID);

                    userSurvey.SetFinalStatus(project, "NQVF");
                    userSurvey.Update("FinalStatusRedirect", 1);
                    CMM.SurveyPanel.Redirect(project, userSurvey);

                    //reload
                    userSurvey = new UserSurvey(userSurvey.UserSurveyID);
                }
                else
                {
                    bool isDuplicate = CMM.VerisoulCMM.IsDuplicate(userSurvey);
                    if (isDuplicate)
                    {
                        project = new Project(userSurvey.ProjectID);

                        userSurvey.SetFinalStatus(project, "NQVD");
                        CMM.SurveyPanel.Redirect(project, userSurvey);
                        userSurvey = new UserSurvey(userSurvey.UserSurveyID);

                    }
                }



            }

            return userSurvey;

        }
        public static bool IsDuplicate(SessionAuthenticateResponse response)
        {
            bool isDuplicate = false;

            for (int listCounter = 0; listCounter < response.Lists.Count; listCounter++)
            {
                string tempList = response.Lists[listCounter];
                if (!Functions.cmm_isNumeric(tempList))
                {
                    if (Functions.LowerCase(tempList) == "duplicate")
                    {
                        isDuplicate = true;
                    }
                }
            }
                                          
            return isDuplicate;
        }
        public static async void GetDecision(int userSurveyID, int projectID, string sessionID, string surveyPanel)
        {
            string apiKey = GetAPIKey();
            string getAPIUrl = GetAPUrl();

            //api key for sandbox
            var client = new VerisoulAuthenticateClient(apiKey: apiKey, baseUrl: getAPIUrl);
            var result = await client.AuthenticateAsync(
                sessionId: sessionID,
                accountId: userSurveyID.ToString(),
                groupID: projectID.ToString(),
                surveyPanelID: surveyPanel.ToString()
            );

            CMM.UserSurvey.Update(userSurveyID, "VerisoulResult", result.Decision);

            CMM.UserSurvey userSurvey = new CMM.UserSurvey(userSurveyID);


            //Console.WriteLine($"Decision: {result.Decision}, Bot score: {result.Bot}");
        }

        public static async void GetSessionDetails(string sessionID)
        {
            string apiKey = GetAPIKey();
            string getAPIUrl = GetAPUrl();

            //api key for sandbox
            var client = new VerisoulAuthenticateClient(apiKey: apiKey, baseUrl: getAPIUrl);
            var result = await client.AuthenticateSessionDetailsAsync(
                sessionId: sessionID
        
            );

            Console.WriteLine(result.ToString());

            //Console.WriteLine($"Decision: {result.Decision}, Bot score: {result.Bot}");
        }

    }

    public class VerisoulAuthenticateClient
    {
        private readonly HttpClient _httpClient;
        private readonly string _baseUrl;

        // Use "https://api.sandbox.verisoul.ai" for sandbox
        // or the production base URL for your environment.
        public VerisoulAuthenticateClient(string apiKey, string baseUrl = "https://api.sandbox.verisoul.ai")
        {
            _baseUrl = baseUrl.TrimEnd('/');

            _httpClient = new HttpClient(new HttpClientHandler { SslProtocols = SslProtocols.Tls12 });
            _httpClient.DefaultRequestHeaders.Add("x-api-key", apiKey);
            _httpClient.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
        }

        public async Task<SessionAuthenticateResponse> AuthenticateAsync(string sessionId, string accountId, string groupID, string surveyPanelID, bool includeLinkedAccounts = false)
        {

            try
            {
                List<string> surveyPanelList = new List<string>() { surveyPanelID };

                var requestBody = new SessionAuthenticateRequest
                {
                    SessionId = sessionId,
                    Account = new AccountPayload
                    {
                        Id = accountId,
                        Group = groupID,
                        Lists = surveyPanelList
                    }
                };

                var json = JsonSerializer.Serialize(requestBody, new JsonSerializerOptions
                {
                    DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
                });

                var url = $"{_baseUrl}/session/authenticate";
                if (includeLinkedAccounts)
                {
                    url += "?accounts_linked=true";
                }
                // ServicePointManager.SecurityProtocol = SecurityProtocolType.Ssl3 | SecurityProtocolType.Tls | SecurityProtocolType.Tls11 | SecurityProtocolType.Tls12;

                using var content = new StringContent(json, Encoding.UTF8, "application/json");
                using var response = _httpClient.PostAsync(url, content).Result;
                //using var response = await _httpClient.PostAsync(url, content).ConfigureAwait(false);
                var responseBody = await response.Content.ReadAsStringAsync();

                if (!response.IsSuccessStatusCode)
                {
                    // 400 responses come back as { statusCode, message }
                    throw new HttpRequestException(
                        $"Verisoul authenticate failed ({(int)response.StatusCode}): {responseBody}");
                }

                return JsonSerializer.Deserialize<SessionAuthenticateResponse>(responseBody)
                       ?? throw new InvalidOperationException("Empty response from Verisoul.");
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine($"Invalid URI: {ex.Message}");
            }
            catch (UriFormatException ex)
            {
                Console.WriteLine($"Malformed URI: {ex.Message}");
            }
            catch (TaskCanceledException ex)
            {
                if (ex.CancellationToken.IsCancellationRequested)
                {
                    Console.WriteLine("Request was explicitly canceled");
                }
                else
                {
                    Console.WriteLine("Request timed out");
                }
            }
            catch (HttpRequestException ex)
            {
                Console.WriteLine($"Network error: {ex.Message}");

                // Check inner exception for more details
                if (ex.InnerException != null)
                {
                    Console.WriteLine($"Inner exception: {ex.InnerException.Message}");
                }
            }

            SessionAuthenticateResponse badData = new SessionAuthenticateResponse();

            return badData; // JsonSerializer.Deserialize<SessionAuthenticateResponse>("");

        }

        public async Task<SessionDetailResponse> AuthenticateSessionDetailsAsync(string sessionId, bool includeLinkedAccounts = false)
        {

            try
            {

                var requestBody = new SessionAuthenticateRequest
                {
                    SessionId = sessionId,
                };

                var json = JsonSerializer.Serialize(requestBody, new JsonSerializerOptions
                {
                    DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
                });

                var url = $"{_baseUrl}/session/" + sessionId + "/";
                if (includeLinkedAccounts)
                {
                    url += "?accounts_linked=true";
                }
                // ServicePointManager.SecurityProtocol = SecurityProtocolType.Ssl3 | SecurityProtocolType.Tls | SecurityProtocolType.Tls11 | SecurityProtocolType.Tls12;

                using var content = new StringContent(json, Encoding.UTF8, "application/json");
                using var response = _httpClient.GetAsync(url).Result;
                //using var response = await _httpClient.PostAsync(url, content).ConfigureAwait(false);
                var responseBody = await response.Content.ReadAsStringAsync();

                if (!response.IsSuccessStatusCode)
                {
                    // 400 responses come back as { statusCode, message }
                    throw new HttpRequestException(
                        $"Verisoul authenticate failed ({(int)response.StatusCode}): {responseBody}");
                }

                return JsonSerializer.Deserialize<SessionDetailResponse>(responseBody)
                       ?? throw new InvalidOperationException("Empty response from Verisoul.");
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine($"Invalid URI: {ex.Message}");
            }
            catch (UriFormatException ex)
            {
                Console.WriteLine($"Malformed URI: {ex.Message}");
            }
            catch (TaskCanceledException ex)
            {
                if (ex.CancellationToken.IsCancellationRequested)
                {
                    Console.WriteLine("Request was explicitly canceled");
                }
                else
                {
                    Console.WriteLine("Request timed out");
                }
            }
            catch (HttpRequestException ex)
            {
                Console.WriteLine($"Network error: {ex.Message}");

                // Check inner exception for more details
                if (ex.InnerException != null)
                {
                    Console.WriteLine($"Inner exception: {ex.InnerException.Message}");
                }
            }

            return JsonSerializer.Deserialize<SessionDetailResponse>("");

        }


    }

    // ---- Request models ----

    public class SessionAuthenticateRequest
    {
        [JsonPropertyName("session_id")]
        public string SessionId { get; set; } = string.Empty;

        [JsonPropertyName("account")]
        public AccountPayload Account { get; set; } = new();
    }

    public class AccountPayload
    {
        [JsonPropertyName("id")]
        public string Id { get; set; } = string.Empty;

        [JsonPropertyName("email")]
        public string? Email { get; set; }

        [JsonPropertyName("metadata")]
        public Dictionary<string, object>? Metadata { get; set; }

        [JsonPropertyName("group")]
        public string? Group { get; set; }

        [JsonPropertyName("lists")]
        public List<string>? Lists { get; set; }
    }

    // ---- Response models (trimmed to top-level fields; expand as needed) ----


    public class SessionDetailResponse
    {

        [JsonPropertyName("request_id")]
        public string? RequestId { get; set; }

        [JsonPropertyName("session_id")]
        public string? SessionId { get; set; }

        [JsonPropertyName("project_id")]
        public string? ProjectID { get; set; }

        [JsonPropertyName("risk_signals")]
        public SessionAuthenticateResponseRiskSignals RiskSignalsData { get; set; }

        [JsonPropertyName("risk_signal_scores")]
        public SessionAuthenticateResponseRiskSignalsScores RiskSignalsScoreData { get; set; }
    }
    public class SessionAuthenticateResponse
    {
        [JsonPropertyName("project_id")]
        public string? ProjectId { get; set; }

        [JsonPropertyName("session_id")]
        public string? SessionId { get; set; }

        [JsonPropertyName("account_id")]
        public string? AccountId { get; set; }

        [JsonPropertyName("request_id")]
        public string? RequestId { get; set; }

        [JsonPropertyName("decision")]
        public string? Decision { get; set; } // "Real" or "Fake"

        [JsonPropertyName("account_score")]
        public float AccountScore { get; set; }

        [JsonPropertyName("bot")]
        public float Bot { get; set; }

        [JsonPropertyName("multiple_accounts")]
        public float MultipleAccounts { get; set; }

        [JsonPropertyName("risk_signals")]
        public float RiskSignals { get; set; }

        [JsonPropertyName("accounts_linked")]
        public int AccountsLinked { get; set; }

        [JsonPropertyName("lists")]
        public List<string>? Lists { get; set; }

        [JsonPropertyName("session")]
        public SessionAuthenticateResponseSession SessionData { get; set; }

    }

    public class SessionAuthenticateResponseSession
    {
        [JsonPropertyName("source")]
        public string Source { get; set; }

        [JsonPropertyName("risk_signals")]
        public SessionAuthenticateResponseRiskSignals RiskSignalsData { get; set; }

        [JsonPropertyName("risk_signal_scores")]
        public SessionAuthenticateResponseRiskSignalsScores RiskSignalScoresData { get; set; }

    }



    public class SessionAuthenticateResponseRiskSignals
    {
        [JsonPropertyName("device_risk")]
        public bool DeviceRisk { get; set; }

        [JsonPropertyName("proxy")]
        public bool Proxy { get; set; }

        [JsonPropertyName("vpn")]
        public bool VPN { get; set; }

        [JsonPropertyName("tor")]
        public bool TOR { get; set; }

        [JsonPropertyName("spoofed_ip")]
        public bool SpoofedIP { get; set; }

        [JsonPropertyName("datacenter")]
        public bool DataCenter { get; set; }

        [JsonPropertyName("recent_fraud_ip")]
        public bool RecentFraudIP { get; set; }

        [JsonPropertyName("impossible_travel")]
        public bool ImpossibleTravel { get; set; }

        [JsonPropertyName("device_network_mismatch")]
        public bool DeviceNetworkMismatch { get; set; }

        [JsonPropertyName("location_spoofing")]
        public bool LocationSpoofing { get; set; }

        [JsonPropertyName("ip_reputation")]
        public bool IPReputation { get; set; }
    }

    public class SessionAuthenticateResponseRiskSignalsScores
    {
        [JsonPropertyName("device_risk")]
        public float DeviceRisk { get; set; }

        [JsonPropertyName("proxy")]
        public float Proxy { get; set; }

        [JsonPropertyName("vpn")]
        public float VPN { get; set; }

        [JsonPropertyName("tor")]
        public float TOR { get; set; }


        [JsonPropertyName("datacenter")]
        public float DataCenter { get; set; }

        [JsonPropertyName("recent_fraud_ip")]
        public float RecentFraudIP { get; set; }

        [JsonPropertyName("impossible_travel")]
        public float ImpossibleTravel { get; set; }

        [JsonPropertyName("device_network_mismatch")]
        public float DeviceNetworkMismatch { get; set; }

        [JsonPropertyName("location_spoofing")]
        public float LocationSpoofing { get; set; }

        [JsonPropertyName("ip_reputation")]
        public float IPReputation { get; set; }
    }

}
