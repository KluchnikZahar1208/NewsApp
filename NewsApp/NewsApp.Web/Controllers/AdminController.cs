using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Localization;
using Microsoft.AspNetCore.Mvc;
using NewsApp.Application.DTOs;
using NewsApp.Application.Interfaces;
using NewsApp.Domain.Enums;

namespace NewsApp.Web.Controllers
{
    [Route("[controller]")]
    [Authorize(Roles = "Admin")]
    public class AdminController : Controller
    {
        private readonly INewsService _newsService;

        public AdminController(INewsService newsService)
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

        [HttpGet("Create")]
        public IActionResult Create() => View();

        [HttpPost("Create")]
        public async Task<IActionResult> Create(CreateNewsDto dto)
        {
            dto.Language = Thread.CurrentThread.CurrentUICulture.TwoLetterISOLanguageName;
            if (!ModelState.IsValid)
                return View(dto);

            await _newsService.AddNewsAsync(dto);
            return RedirectToAction(nameof(Index));
        }

        [HttpGet("Edit/{id:guid}")]
        public async Task<IActionResult> Edit(Guid id)
        {
            var translation = await _newsService.GetNewsTranslationByIdAsync(id);
            if (translation == null)
                return NotFound();

            var dto = new UpdateNewsTranslationDto
            {
                Id = translation.TranslationId,
                Title = translation.Title,
                Subtitle = translation.Subtitle,
                Text = translation.Text,
            };

            return View(dto);
        }

        [HttpPost("Edit/{id:guid}")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(UpdateNewsTranslationDto dto)
        {
            if (dto.Id != dto.Id)
                return BadRequest();

            if (!ModelState.IsValid)
                return View(dto);

            var success = await _newsService.UpdateNewsTranslationAsync(dto, Domain.Enums.AvailableLanguages.English);

            if (!success)
            {
                ModelState.AddModelError("", "Error updating translation");
                return View(dto);
            }

            return RedirectToAction("Index");
        }
        [HttpGet("Details/{id}")]
        public async Task<IActionResult> Details(Guid id)
        {
            var news = await _newsService.GetNewsTranslationByIdAsync(id);
            if (news == null) return NotFound();
            return View(news);
        }

        [HttpGet("Delete/{id}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            await _newsService.DeleteAsync(id);
            return RedirectToAction(nameof(Index));
        }
        [HttpGet("ChangeImage/{id:guid}")]
        public async Task<IActionResult> ChangeImage(Guid id)
        {
            var news = await _newsService.GetNewsByIdAsync(id);
            if (news is null)
                return NotFound();

            var dto = new ChangeNewsImageDto
            {
                Id = news.Id,
                ImageUrl = news.ImageUrl
            };

            return View(dto);
        }

        [HttpPost("ChangeImage/{id:guid}")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ChangeImage(Guid id, IFormFile newImage)
        {
            if (newImage == null)
            {
                ModelState.AddModelError("", "Please select a file.");
                return View();
            }

            var success = await _newsService.UpdateNewsImageAsync(id, newImage);
            if (!success)
            {
                ModelState.AddModelError("", "Error updating image.");
                return View();
            }

            TempData["SuccessMessage"] = "Photo successfully updated!";
            return RedirectToAction("Index");
        }
    }
}