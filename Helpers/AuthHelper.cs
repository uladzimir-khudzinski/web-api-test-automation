using RestSharp;
using Newtonsoft.Json.Linq;
using System.Net;

namespace BooksTests.Helpers
{
    public class AuthHelper
    {
        public static string GetAccessToken(string authUrl, string clientId, string clientSecret, string scope)
        {
            var authClient = new RestClient(authUrl);
            var request = new RestRequest("", Method.Post);

            request.AddParameter("client_id", clientId);
            request.AddParameter("client_secret", clientSecret);
            request.AddParameter("scope", scope);
            request.AddParameter("grant_type", "client_credentials");

            var response = authClient.Execute(request);

            if (response.StatusCode != HttpStatusCode.OK)
            {
                throw new Exception($"Failed to get access token. Status: {response.StatusCode}");
            }

            if (response.Content == null)
            {
                throw new Exception("Response content is null");
            }

            var json = JObject.Parse(response.Content);
            var token = json["access_token"]?.ToString();

            if (token == null)
            {
                throw new Exception("Access token not found in response");
            }

            return token;
        }
    }
}
