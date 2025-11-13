using NewsApp.Domain.Entities;
using NewsApp.Domain.Enums;

namespace NewsApp.Application.Interfaces
{
    public interface INewsRepository
    {
        Task<List<News>> GetAllAsync(AvailableLanguages? language = null);
        Task<News?> GetByIdAsync(Guid id, AvailableLanguages? language = null);
        Task AddAsync(News news);
        Task UpdateAsync(Guid id, NewsTranslation newsTranslation);
        Task DeleteAsync(Guid id);

    }
}