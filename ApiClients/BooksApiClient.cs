using RestSharp;
using Newtonsoft.Json;
using BooksTests.Models;
using System.Net;

namespace BooksTests.ApiClients
{
    public class BooksApiClient
    {
        private readonly RestClient _client;
        private readonly string _token;

        public BooksApiClient(string baseUrl, string token)
        {
            var options = new RestClientOptions(baseUrl);
            _client = new RestClient(options);
            _token = token;
        }

        public RestResponse CreateBook(BookRequest bookRequest)
        {
            var request = new RestRequest("/Books", Method.Post);
            request.AddHeader("Authorization", $"Bearer {_token}");
            request.AddJsonBody(bookRequest);
            return _client.Execute(request);
        }

        public RestResponse GetAllBooks()
        {
            var request = new RestRequest("/Books", Method.Get);
            request.AddHeader("Authorization", $"Bearer {_token}");
            return _client.Execute(request);
        }

        public RestResponse GetBookById(string bookId)
        {
            var request = new RestRequest($"/Books/{bookId}", Method.Get);
            request.AddHeader("Authorization", $"Bearer {_token}");
            return _client.Execute(request);
        }

        public RestResponse UpdateBook(string bookId, BookRequest bookRequest)
        {
            var request = new RestRequest($"/Books/{bookId}", Method.Put);
            request.AddHeader("Authorization", $"Bearer {_token}");
            request.AddJsonBody(bookRequest);
            return _client.Execute(request);
        }

        public RestResponse DeleteBook(string bookId)
        {
            var request = new RestRequest($"/Books/{bookId}", Method.Delete);
            request.AddHeader("Authorization", $"Bearer {_token}");
            return _client.Execute(request);
        }
    }
}
