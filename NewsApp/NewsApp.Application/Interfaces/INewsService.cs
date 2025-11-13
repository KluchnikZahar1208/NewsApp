using Microsoft.AspNetCore.Http;
using NewsApp.Application.DTOs;
using NewsApp.Domain.Enums;

namespace NewsApp.Application.Interfaces
{
    public interface INewsService
    {
        Task AddNewsAsync(CreateNewsDto dto);
        Task<bool> UpdateNewsTranslationAsync(UpdateNewsTranslationDto dto, AvailableLanguages language);
        Task DeleteAsync(Guid id);
        Task<NewsDto?> GetNewsTranslationByIdAsync(Guid id);
        Task<IEnumerable<NewsDto>> GetAllNewsAsync(AvailableLanguages language);

        Task<NewsDto?> GetNewsByIdAsync(Guid id);
        Task<bool> UpdateNewsImageAsync(Guid id, IFormFile newsImage);
    }
}