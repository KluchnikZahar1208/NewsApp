using Microsoft.EntityFrameworkCore;
using NewsApp.Application.Interfaces;
using NewsApp.Domain.Entities;
using NewsApp.Infrastructure.Persistence;

namespace NewsApp.Infrastructure.Repositories
{
    public class NewsTranslationRepository : INewsTranslationRepository
    {
        private readonly AppDbContext _db;

        public NewsTranslationRepository(AppDbContext db)
        {
            _db = db;
        }
        public async Task<NewsTranslation?> GetByIdAsync(Guid id)
        {
            return await _db.NewsTranslations
                .Include(t => t.News)
                .FirstOrDefaultAsync(t => t.Id == id);
        }

        public async Task UpdateAsync(NewsTranslation translation)
        {
            _db.NewsTranslations.Update(translation);
            await _db.SaveChangesAsync();
        }
    }
}