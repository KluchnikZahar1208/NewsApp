using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Localization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using NewsApp.Application.DTOs;
using NewsApp.Application.Interfaces;
using NewsApp.Domain.Enums;

namespace NewsApp.Web.Controllers
{
    [Route("[controller]")]
    public class NewsController : Controller
    {
        private readonly INewsService _newsService;

        public NewsController(INewsService newsService)
        {
            _newsService = newsService;
        }

        [HttpGet("")]
        public async Task<IActionResult> Index()
        {
            var feature = HttpContext.Features.Get<IRequestCultureFeature>();
            var currentCulture = feature?.RequestCulture.Culture.TwoLetterISOLanguageName;

            var language = currentCulture switch
            {
                "ru" => AvailableLanguages.Russian,
                "en" => AvailableLanguages.English,
                _ => AvailableLanguages.English
            };
            var news = await _newsService.GetAllNewsAsync(language);
            return View(news);
        }

        [HttpGet("Details/{id}")]
        public async Task<IActionResult> Details(Guid id)
        {
            var news = await _newsService.GetNewsTranslationByIdAsync(id);
            if (news == null) return NotFound();
            return View(news);
        }
    }
}