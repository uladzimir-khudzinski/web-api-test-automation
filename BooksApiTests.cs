using NUnit.Framework;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System.Net;
using BooksTests.Configuration;
using BooksTests.ApiClients;
using BooksTests.Models;
using BooksTests.Helpers;

namespace BooksTests
{
    public class BooksApiTests
    {
        private TestConfiguration _config;
        private BooksApiClient _apiClient;
        private List<string> _createdBookIds;

        [OneTimeSetUp]
        public void OneTimeSetup()
        {
            Logger.Initialize();
            Logger.Log("=== Starting Test Suite ===");

            _config = TestConfiguration.LoadConfiguration();

            var token = AuthHelper.GetAccessToken(
                _config.AuthUrl!,
                _config.ClientId!,
                _config.ClientSecret!,
                _config.Scope!
            );

            _apiClient = new BooksApiClient(_config.BaseUrl!, token);
            _createdBookIds = new List<string>();
        }

        [SetUp]
        public void Setup()
        {
            Logger.Log($"--- Starting Test: {TestContext.CurrentContext.Test.Name} ---");
        }

        [TearDown]
        public void TearDown()
        {
            Logger.Log($"--- Finished Test: {TestContext.CurrentContext.Test.Name} ---");
        }

        [OneTimeTearDown]
        public void OneTimeTearDown()
        {
            foreach (var bookId in _createdBookIds)
            {
                try
                {
                    _apiClient.DeleteBook(bookId);
                    Logger.Log($"Cleaned up book: {bookId}");
                }
                catch
                {
                }
            }

            Logger.Log("=== Test Suite Completed ===");
        }

        [Test, Order(1)]
        public void CreateBook_ValidData_ReturnsCreated()
        {
            var bookRequest = new BookRequest
            {
                Title = "Test Book " + DateTime.Now.Ticks,
                Author = "Test Author",
                Isbn = "ISBN-" + DateTime.Now.Ticks,
                PublishedDate = DateTime.Now.ToString("yyyy-MM-ddTHH:mm:ssZ")
            };

            Logger.LogRequest("POST", "/Books", bookRequest);
            var response = _apiClient.CreateBook(bookRequest);
            Logger.LogResponse((int)response.StatusCode, response.Content!);

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.Created));
            Assert.That(response.Content, Is.Not.Null.Or.Empty);

            var book = JsonConvert.DeserializeObject<Book>(response.Content!);
            Assert.That(book, Is.Not.Null);
            Assert.That(book!.Title, Is.EqualTo(bookRequest.Title));
            Assert.That(book.Author, Is.EqualTo(bookRequest.Author));
            Assert.That(book.Isbn, Is.EqualTo(bookRequest.Isbn));

            _createdBookIds.Add(book.Id!);
        }

        [Test, Order(2)]
        public void CreateBook_DuplicateIsbn_ReturnsConflict()
        {
            var isbn = "DUPLICATE-ISBN-" + DateTime.Now.Ticks;

            var bookRequest = new BookRequest
            {
                Title = "First Book",
                Author = "Test Author",
                Isbn = isbn,
                PublishedDate = DateTime.Now.ToString("yyyy-MM-ddTHH:mm:ssZ")
            };

            Logger.LogRequest("POST", "/Books", bookRequest);
            var firstResponse = _apiClient.CreateBook(bookRequest);
            Logger.LogResponse((int)firstResponse.StatusCode, firstResponse.Content!);

            if (firstResponse.StatusCode == HttpStatusCode.Created)
            {
                var firstBook = JsonConvert.DeserializeObject<Book>(firstResponse.Content!);
                _createdBookIds.Add(firstBook!.Id!);
            }

            var duplicateRequest = new BookRequest
            {
                Title = "Second Book",
                Author = "Another Author",
                Isbn = isbn,
                PublishedDate = DateTime.Now.ToString("yyyy-MM-ddTHH:mm:ssZ")
            };

            Logger.LogRequest("POST", "/Books (duplicate)", duplicateRequest);
            var duplicateResponse = _apiClient.CreateBook(duplicateRequest);
            Logger.LogResponse((int)duplicateResponse.StatusCode, duplicateResponse.Content!);

            Assert.That(duplicateResponse.StatusCode, Is.EqualTo(HttpStatusCode.Conflict).Or.EqualTo(HttpStatusCode.BadRequest));
        }

        [Test, Order(3)]
        public void GetAllBooks_ReturnsOk()
        {
            Logger.LogRequest("GET", "/Books");
            var response = _apiClient.GetAllBooks();
            Logger.LogResponse((int)response.StatusCode, response.Content!);

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            Assert.That(response.Content, Is.Not.Null.Or.Empty);

            var books = JsonConvert.DeserializeObject<List<Book>>(response.Content!);
            Assert.That(books, Is.Not.Null);
        }

        [Test, Order(4)]
        public void GetAllBooks_ValidateResponseFormat()
        {
            Logger.LogRequest("GET", "/Books");
            var response = _apiClient.GetAllBooks();
            Logger.LogResponse((int)response.StatusCode, response.Content!);

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));

            var books = JsonConvert.DeserializeObject<List<Book>>(response.Content!);
            Assert.That(books, Is.Not.Null);

            if (books!.Count > 0)
            {
                var firstBook = books[0];
                Assert.That(firstBook.Title, Is.Not.Null);
                Assert.That(firstBook.Author, Is.Not.Null);
                Assert.That(firstBook.PublishedDate, Is.Not.Null);
            }
        }

        [Test, Order(5)]
        public void GetBookById_ValidId_ReturnsOk()
        {
            var bookRequest = new BookRequest
            {
                Title = "Book for Get Test",
                Author = "Test Author",
                Isbn = "ISBN-GET-" + DateTime.Now.Ticks,
                PublishedDate = DateTime.Now.ToString("yyyy-MM-ddTHH:mm:ssZ")
            };

            var createResponse = _apiClient.CreateBook(bookRequest);
            var createdBook = JsonConvert.DeserializeObject<Book>(createResponse.Content!);
            _createdBookIds.Add(createdBook!.Id!);

            Logger.LogRequest("GET", $"/Books/{createdBook.Id}");
            var response = _apiClient.GetBookById(createdBook.Id!);
            Logger.LogResponse((int)response.StatusCode, response.Content!);

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));

            var book = JsonConvert.DeserializeObject<Book>(response.Content!);
            Assert.That(book, Is.Not.Null);
            Assert.That(book!.Id, Is.EqualTo(createdBook.Id));
            Assert.That(book.Title, Is.EqualTo(bookRequest.Title));
        }

        [Test, Order(6)]
        public void GetBookById_NonExistentId_ReturnsNotFound()
        {
            var nonExistentId = Guid.NewGuid().ToString();

            Logger.LogRequest("GET", $"/Books/{nonExistentId}");
            var response = _apiClient.GetBookById(nonExistentId);
            Logger.LogResponse((int)response.StatusCode, response.Content!);

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.NotFound));
        }

        [Test, Order(7)]
        public void GetBookById_InvalidIdFormat_ReturnsBadRequest()
        {
            var invalidId = "invalid-id-123";

            Logger.LogRequest("GET", $"/Books/{invalidId}");
            var response = _apiClient.GetBookById(invalidId);
            Logger.LogResponse((int)response.StatusCode, response.Content!);

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.BadRequest).Or.EqualTo(HttpStatusCode.NotFound));
        }

        [Test, Order(8)]
        public void UpdateBook_ValidData_ReturnsNoContent()
        {
            var bookRequest = new BookRequest
            {
                Title = "Book to Update",
                Author = "Original Author",
                Isbn = "ISBN-UPDATE-" + DateTime.Now.Ticks,
                PublishedDate = DateTime.Now.ToString("yyyy-MM-ddTHH:mm:ssZ")
            };

            var createResponse = _apiClient.CreateBook(bookRequest);
            var createdBook = JsonConvert.DeserializeObject<Book>(createResponse.Content!);
            _createdBookIds.Add(createdBook!.Id!);

            var updateRequest = new BookRequest
            {
                Title = "Updated Book Title",
                Author = "Updated Author",
                Isbn = createdBook.Isbn,
                PublishedDate = DateTime.Now.ToString("yyyy-MM-ddTHH:mm:ssZ")
            };

            Logger.LogRequest("PUT", $"/Books/{createdBook.Id}", updateRequest);
            var response = _apiClient.UpdateBook(createdBook.Id!, updateRequest);
            Logger.LogResponse((int)response.StatusCode, response.Content!);

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.NoContent));
        }

        [Test, Order(9)]
        public void UpdateBook_ValidData_DataIsUpdated()
        {
            var bookRequest = new BookRequest
            {
                Title = "Book to Update and Verify",
                Author = "Original Author",
                Isbn = "ISBN-UPDATE-VERIFY-" + DateTime.Now.Ticks,
                PublishedDate = DateTime.Now.ToString("yyyy-MM-ddTHH:mm:ssZ")
            };

            var createResponse = _apiClient.CreateBook(bookRequest);
            var createdBook = JsonConvert.DeserializeObject<Book>(createResponse.Content!);
            _createdBookIds.Add(createdBook!.Id!);

            var updateRequest = new BookRequest
            {
                Title = "Verified Updated Title",
                Author = "Verified Updated Author",
                Isbn = createdBook.Isbn,
                PublishedDate = DateTime.Now.ToString("yyyy-MM-ddTHH:mm:ssZ")
            };

            _apiClient.UpdateBook(createdBook.Id!, updateRequest);

            var getResponse = _apiClient.GetBookById(createdBook.Id!);
            var updatedBook = JsonConvert.DeserializeObject<Book>(getResponse.Content!);

            Assert.That(updatedBook, Is.Not.Null);
            Assert.That(updatedBook!.Title, Is.EqualTo(updateRequest.Title));
            Assert.That(updatedBook.Author, Is.EqualTo(updateRequest.Author));
        }

        [Test, Order(10)]
        public void UpdateBook_NonExistentId_ReturnsNotFound()
        {
            var nonExistentId = Guid.NewGuid().ToString();
            var updateRequest = new BookRequest
            {
                Title = "Updated Title",
                Author = "Updated Author",
                Isbn = "ISBN-123",
                PublishedDate = DateTime.Now.ToString("yyyy-MM-ddTHH:mm:ssZ")
            };

            Logger.LogRequest("PUT", $"/Books/{nonExistentId}", updateRequest);
            var response = _apiClient.UpdateBook(nonExistentId, updateRequest);
            Logger.LogResponse((int)response.StatusCode, response.Content!);

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.NotFound));
        }

        [Test, Order(11)]
        public void UpdateBook_InvalidIdFormat_ReturnsBadRequest()
        {
            var invalidId = "invalid-id-format";
            var updateRequest = new BookRequest
            {
                Title = "Updated Title",
                Author = "Updated Author",
                Isbn = "ISBN-123",
                PublishedDate = DateTime.Now.ToString("yyyy-MM-ddTHH:mm:ssZ")
            };

            Logger.LogRequest("PUT", $"/Books/{invalidId}", updateRequest);
            var response = _apiClient.UpdateBook(invalidId, updateRequest);
            Logger.LogResponse((int)response.StatusCode, response.Content!);

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.BadRequest).Or.EqualTo(HttpStatusCode.NotFound));
        }

        [Test, Order(12)]
        public void DeleteBook_ValidId_ReturnsNoContent()
        {
            var bookRequest = new BookRequest
            {
                Title = "Book to Delete",
                Author = "Test Author",
                Isbn = "ISBN-DELETE-" + DateTime.Now.Ticks,
                PublishedDate = DateTime.Now.ToString("yyyy-MM-ddTHH:mm:ssZ")
            };

            var createResponse = _apiClient.CreateBook(bookRequest);
            var createdBook = JsonConvert.DeserializeObject<Book>(createResponse.Content!);

            Logger.LogRequest("DELETE", $"/Books/{createdBook!.Id}");
            var response = _apiClient.DeleteBook(createdBook.Id!);
            Logger.LogResponse((int)response.StatusCode, response.Content!);

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.NoContent));
        }

        [Test, Order(13)]
        public void DeleteBook_ValidId_BookIsDeleted()
        {
            var bookRequest = new BookRequest
            {
                Title = "Book to Delete and Verify",
                Author = "Test Author",
                Isbn = "ISBN-DELETE-VERIFY-" + DateTime.Now.Ticks,
                PublishedDate = DateTime.Now.ToString("yyyy-MM-ddTHH:mm:ssZ")
            };

            var createResponse = _apiClient.CreateBook(bookRequest);
            var createdBook = JsonConvert.DeserializeObject<Book>(createResponse.Content!);

            _apiClient.DeleteBook(createdBook!.Id!);

            var getResponse = _apiClient.GetBookById(createdBook.Id!);
            Assert.That(getResponse.StatusCode, Is.EqualTo(HttpStatusCode.NotFound));
        }

        [Test, Order(14)]
        public void DeleteBook_NonExistentId_ReturnsNotFound()
        {
            var nonExistentId = Guid.NewGuid().ToString();

            Logger.LogRequest("DELETE", $"/Books/{nonExistentId}");
            var response = _apiClient.DeleteBook(nonExistentId);
            Logger.LogResponse((int)response.StatusCode, response.Content!);

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.NotFound));
        }

        [Test, Order(15)]
        public void DeleteBook_InvalidIdFormat_ReturnsBadRequest()
        {
            var invalidId = "invalid-id-format";

            Logger.LogRequest("DELETE", $"/Books/{invalidId}");
            var response = _apiClient.DeleteBook(invalidId);
            Logger.LogResponse((int)response.StatusCode, response.Content!);

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.BadRequest).Or.EqualTo(HttpStatusCode.NotFound));
        }
    }
}
