using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using FrontendMVC.ViewModels;
using Azure;
using System.Net.Http;
using FrontendMVC.Services;

namespace FrontendMVC.Controllers;

public class HomeController : Controller
{
    private readonly ILogger<HomeController> _logger;
    //private readonly HttpClient _HttpClient;
    private readonly HttpClientService _HttpClientService;
    public HomeController(ILogger<HomeController> logger,HttpClientService httpClientService)
    {
        _logger = logger;
        _HttpClientService = httpClientService;
    }


    [HttpGet]
    public IActionResult Index()
    {
        return View(new IndexViewModel());
    }

    [HttpPost]
    public async Task<IActionResult> Index(IndexViewModel indexViewModel)
    {
        //string result = await _HttpClientService.PostQueryGetReponse(indexViewModel.Query);
        if (string.IsNullOrWhiteSpace(indexViewModel.Query))
        {
            ModelState.AddModelError("Query", "Please enter a search term.");
            return View(indexViewModel);
        }

        // Simulate scraping / data fetch
        await Task.Delay(5000); // simulate delay

        indexViewModel.Results = new List<string>
        {
            $"Result 1 for '{indexViewModel.Query}'",
            $"Result 2 for '{indexViewModel.Query}'",
            $"Result 3 for '{indexViewModel.Query}'"
        };

        return View(indexViewModel);
    }


    public IActionResult Privacy()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}

