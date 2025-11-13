using NewsApp.Domain.Entities;

namespace NewsApp.Application.Interfaces
{
    public interface INewsTranslationRepository
    {
        Task<NewsTranslation> GetByIdAsync(Guid id);
        Task UpdateAsync(NewsTranslation translation);
    }
}