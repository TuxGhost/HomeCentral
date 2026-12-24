using Home_Central.Data.Entities;
using Home_Central.Models;
using Home_Central.Services;
using HomeCentral.Data.Entities;
using HomeCentral.Dto;
using HomeCentral.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace Home_Central.Controllers
{
    public class HomeController : Controller
    {
        private readonly IConfiguration? config;
        private readonly ILogger<HomeController> _logger;
        private readonly IHomeService _homeService;
        private readonly IUrlService _urlServcie;

        public HomeController(ILogger<HomeController> logger,IHomeService homeService,IConfiguration config,IUrlService urlService)
        {
            _logger = logger;
            _homeService = homeService;
            _urlServcie = urlService;
            config = this.config!;
        }
/// <summary>
/// Index page
/// </summary>
/// <returns></returns>
        public async Task<IActionResult> Index()
        {
            HomePageModel hpm = new()
            {
                HomeTextTable = await _homeService.GetHomeTextsAsync() ?? [],
                LinkTable = (await _urlServcie.GetURLAsync()) ?? []
            };            
            return View(hpm);
        }
        [Authorize]
        public IActionResult NieuweText()
        {
            var value = new HomeTextModel();
            return View(value);        
        }
        [HttpPost]
        [Authorize]
        public async Task<IActionResult> SetNieuweText(HomeTextModel value)
        {
            if(ModelState.IsValid)
            {
                try
                {
                    HomeText hometext = new HomeText
                    {
                        Id = value.HomeText.Id,
                        Subject = value.HomeText.Subject,
                        Body = value.HomeText.Body,
                        IsActive = value.HomeText.IsActive
                    };
                    if (value.HomeText.Id == 0)
                        await _homeService.PostHomeText(hometext);
                    else
                        await _homeService.UpdateHomeText(hometext);
                    var nieuw = new HomeText();
                    return View(nameof(Index));
                }
                catch (Exception)
                {
                    return Problem();
                }
            }
            return View(nameof(NieuweText),value);            
        }
        [Authorize]
        public  IActionResult EditText(HomeText homeText)
        {                        
            return View(nameof(NieuweText),new HomeTextModel() { HomeText = homeText });
        }
        [Authorize]
        public IActionResult DeleteText(HomeText homeText)
        {
            return View(nameof(DeleteText),homeText);
        }
        [Authorize,HttpPost]
        public async Task<IActionResult> DeleteOldText(HomeText homeText)
        {
            if (ModelState.IsValid)
            {
                if(homeText.Id != 0)
                {
                    await _homeService.DeleteHomeText(homeText);
                }
            }
            return View(nameof(Index));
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
}