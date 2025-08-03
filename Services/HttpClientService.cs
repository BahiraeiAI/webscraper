using System;
using System.Net.Http;
using System.Text;

namespace FrontendMVC.Services
{
	public class HttpClientService
	{
        private readonly HttpClient _HttpClient;
        private readonly ILogger<HttpClientService> _ILogger;
        public HttpClientService(HttpClient httpClient, ILogger<HttpClientService> logger)
		{
			_HttpClient = httpClient;
            _ILogger = logger;
		}

        public async Task<string> PostQueryGetReponse(string query)
        {
            HttpContent httpContent = new StringContent(query, Encoding.UTF8, "text/plain");
            _ILogger.LogInformation($"this query was submitted {query}");
            HttpResponseMessage response = await _HttpClient.PostAsync("http://127.0.0.1:8000/set-query/", httpContent);
            response.EnsureSuccessStatusCode();
            return await response.Content.ReadAsStringAsync();
        }
    }
}

