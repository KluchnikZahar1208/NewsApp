using Microsoft.AspNetCore.Http;
using NewsApp.Application.DTOs;
using NewsApp.Application.Interfaces;
using NewsApp.Domain.Entities;
using NewsApp.Domain.Enums;

namespace NewsApp.Application.Services
{
    public class NewsService : INewsService
    {
        private readonly INewsRepository _repoNews;
        private readonly INewsTranslationRepository _repoTranslation;
        private readonly ITranslationService _translationService;

        public NewsService(
            INewsRepository repoNews,
            INewsTranslationRepository repoTranslation,
            ITranslationService translationService)
        {
            _repoNews = repoNews;
            _repoTranslation = repoTranslation;
            _translationService = translationService;
        }
        public async Task AddNewsAsync(CreateNewsDto dto)
        {
            if (dto == null)
                throw new ArgumentNullException(nameof(dto));
            
            var imageUrl = string.Empty;
            var newsId = Guid.NewGuid();

             try
            {
                if (dto.ImageFile is not null && dto.ImageFile.Length > 0)
                {
                    var uploadFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "images");
                    Directory.CreateDirectory(uploadFolder);

                    var fileName = newsId + Path.GetExtension(dto.ImageFile.FileName);
                    var filePath = Path.Combine(uploadFolder, fileName);

                    using var stream = new FileStream(filePath, FileMode.Create);
                    await dto.ImageFile.CopyToAsync(stream);

                    imageUrl = $"/images/{fileName}";
                }

                var langCode = dto.Language?.ToLowerInvariant() ?? "en";
                var originalLanguage = langCode switch
                {
                    "ru" => AvailableLanguages.Russian,
                    "en" => AvailableLanguages.English,
                    _ => AvailableLanguages.English
                };

                var translations = new List<NewsTranslation>
                {
                    new NewsTranslation
                    {
                        Id = Guid.NewGuid(),
                        Language = originalLanguage,
                        Title = dto.Title,
                        NewsId = newsId,
                        Subtitle = dto.Subtitle,
                        Content = dto.Text
                    }
                };

                foreach (var lang in Enum.GetValues<AvailableLanguages>())
                {
                    if (lang == originalLanguage)
                        continue;

                    var translated = await _translationService.TranslateWithOllamaAsync(dto.Title, dto.Subtitle, dto.Text, lang);
                    translations.Add(new NewsTranslation
                    {
                        Id = Guid.NewGuid(),
                        Language = lang,
                        Title = translated.Title,
                        NewsId = newsId,
                        Subtitle = translated.Subtitle,
                        Content = translated.Content
                    });
                }

                var news = new News
                {
                    Id = newsId,
                    ImageUrl = imageUrl,
                    Translations = translations
                };

                await _repoNews.AddAsync(news);
            }
            catch (IOException ex)
            {
                throw new IOException("Error saving news image.", ex);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Failed to add news.", ex);
            }
        }

        public async Task DeleteAsync(Guid id)
        {
            var news = await _repoNews.GetByIdAsync(id)
                ?? throw new KeyNotFoundException($"News with ID = {id} not found.");

            try
            {
                await _repoNews.DeleteAsync(news.Id);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Error deleting news.", ex);
            }
        }

        public async Task<IEnumerable<NewsDto>> GetAllNewsAsync(AvailableLanguages language)
        {
            var newsList = await _repoNews.GetAllAsync(language)
                ?? throw new InvalidOperationException("Failed to retrieve news list.");


            return newsList.Select(n =>
            {
                var translation = n.Translations.FirstOrDefault();
                return new NewsDto
                {
                    Id = n.Id,
                    TranslationId = translation?.Id ?? Guid.Empty,
                    ImageUrl = n.ImageUrl,
                    Title = translation?.Title ?? string.Empty,
                    Subtitle = translation?.Subtitle ?? string.Empty,
                    Text = translation?.Content ?? string.Empty,
                    Language = translation?.Language.ToString() ?? string.Empty
                };
            }).ToList();
        }

        public async Task<NewsDto?> GetNewsTranslationByIdAsync(Guid id)
        {
            var translation = await _repoTranslation.GetByIdAsync(id)
                ?? throw new KeyNotFoundException($"Translation with ID = {id} not found.");

            var news = await _repoNews.GetByIdAsync(translation.NewsId)
                ?? throw new KeyNotFoundException("Original news not found.");
            return new NewsDto
            {
                Id = news.Id,
                TranslationId = translation.Id,
                ImageUrl = news.ImageUrl,
                Title = translation?.Title ?? "",
                Subtitle = translation?.Subtitle ?? "",
                Text = translation?.Content ?? "",
                Language = translation?.Language.ToString() ?? "English"
            };
        }

        public async Task<bool> UpdateNewsTranslationAsync(UpdateNewsTranslationDto dto, AvailableLanguages language = AvailableLanguages.English)
        {
            if (dto == null)
                throw new ArgumentNullException(nameof(dto));

            var translation = await _repoTranslation.GetByIdAsync(dto.Id)
                ?? throw new KeyNotFoundException("Translation of this news item not found.");

            translation.Title = dto.Title;
            translation.Subtitle = dto.Subtitle;
            translation.Content = dto.Text;

            await _repoTranslation.UpdateAsync(translation);
            return true;
        }

        public async Task<bool> UpdateNewsImageAsync(Guid id, IFormFile newsImage)
        {
           var news = await _repoNews.GetByIdAsync(id);
            if (news is null || newsImage is null)
                return false;

            var oldImagePath = Path.Combine(
                Directory.GetCurrentDirectory(),
                "wwwroot",
                news.ImageUrl.TrimStart('/').Replace("/", Path.DirectorySeparatorChar.ToString())
            );

            try
            {
                if (File.Exists(oldImagePath))
                {
                    File.Delete(oldImagePath);
                }
                else
                {
                    var directory = Path.GetDirectoryName(oldImagePath);
                    if (!Directory.Exists(directory))
                        Directory.CreateDirectory(directory!);
                }

                using (var stream = new FileStream(oldImagePath, FileMode.Create))
                {
                    await newsImage.CopyToAsync(stream);
                }

                return true;
            }
            catch (IOException ex)
            {
                throw new IOException("Error updating news image.", ex);
            }
        }

        public async Task<NewsDto?> GetNewsByIdAsync(Guid id)
        {
           var news = await _repoNews.GetByIdAsync(id)
                ?? throw new KeyNotFoundException($"News with ID = {id} not found.");

            var translation = news.Translations
                ?.FirstOrDefault(t => t.Language == AvailableLanguages.English)
                ?? news.Translations?.FirstOrDefault();

            return new NewsDto
            {
                Id = news.Id,
                TranslationId = translation?.Id ?? Guid.Empty,
                ImageUrl = news.ImageUrl,
                Title = translation?.Title ?? string.Empty,
                Subtitle = translation?.Subtitle ?? string.Empty,
                Text = translation?.Content ?? string.Empty,
                Language = translation?.Language.ToString() ?? "Unknown"
            };
        }
    }
}