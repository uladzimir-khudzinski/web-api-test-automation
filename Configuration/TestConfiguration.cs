using Microsoft.Extensions.Configuration;

namespace BooksTests.Configuration
{
    public class TestConfiguration
    {
        public string? BaseUrl { get; set; }
        public string? AuthUrl { get; set; }
        public string? ClientId { get; set; }
        public string? ClientSecret { get; set; }
        public string? Scope { get; set; }

        public static TestConfiguration LoadConfiguration()
        {
            var configuration = new ConfigurationBuilder()
                .SetBasePath(Directory.GetCurrentDirectory())
                .AddJsonFile("appsettings.json")
                .Build();

            return new TestConfiguration
            {
                BaseUrl = configuration["BaseUrl"],
                AuthUrl = configuration["AuthUrl"],
                ClientId = configuration["ClientId"],
                ClientSecret = configuration["ClientSecret"],
                Scope = configuration["Scope"]
            };
        }
    }
}
