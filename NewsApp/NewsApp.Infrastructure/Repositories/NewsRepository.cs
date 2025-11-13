using Microsoft.EntityFrameworkCore;
using NewsApp.Application.Interfaces;
using NewsApp.Domain.Entities;
using NewsApp.Domain.Enums;
using NewsApp.Infrastructure.Persistence;

namespace NewsApp.Infrastructure.Repositories
{
    public class NewsRepository : INewsRepository
    {
        private readonly AppDbContext _db;
        public NewsRepository(AppDbContext db)
        {
            _db = db;
        }
        public async Task AddAsync(News news)
        {
            await _db.News.AddAsync(news);
            await _db.SaveChangesAsync();
        }

        public async Task DeleteAsync(Guid id)
        {
            var news = await _db.News.FirstOrDefaultAsync(n => n.Id == id);
            if (news is not null)
            {
                _db.News.Remove(news);
                await _db.SaveChangesAsync();
            }
        }

        public async Task<List<News>> GetAllAsync(AvailableLanguages? language = null)
        {
            var query = _db.News.Include(n => n.Translations).AsQueryable();

            var list = await query.ToListAsync();

            if (language.HasValue)
            {
                foreach (var news in list)
                {
                    news.Translations = news.Translations
                        .Where(t => t.Language == language.Value)
                        .ToList();
                }
            }

            return list;
        }

        public async Task<News?> GetByIdAsync(Guid id, AvailableLanguages? language = null)
        {
            var query = _db.News
                .Include(n => n.Translations)
                .AsQueryable();

            var news = await query.FirstOrDefaultAsync(n => n.Id == id);

            if (news != null && language.HasValue)
            {
                news.Translations = news.Translations
                    .Where(t => t.Language == language.Value)
                    .ToList();
            }

            return news;
        }

        public async Task UpdateAsync(Guid id, NewsTranslation newsTranslation)
        {
            var news = await _db.News
                .Include(n => n.Translations)
                .FirstOrDefaultAsync(n => n.Id == id);

            var existingTranslation = news?.Translations
                .FirstOrDefault(t => t.Language == newsTranslation.Language);

            if (existingTranslation != null)
            {
                existingTranslation.Title = newsTranslation.Title;
                existingTranslation.Subtitle = newsTranslation.Subtitle;
                existingTranslation.Content = newsTranslation.Content;
            }
            else
            {
                newsTranslation.NewsId = id;
                news?.Translations.Add(newsTranslation);
            }

            await _db.SaveChangesAsync();
        }
    }
}