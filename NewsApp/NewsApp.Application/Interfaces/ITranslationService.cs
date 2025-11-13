using NewsApp.Domain.Enums;

namespace NewsApp.Application.Interfaces
{
    public interface ITranslationService
    {
        Task<(string Title, string Subtitle, string Content)> TranslateWithOllamaAsync(
            string title,
            string subtitle,
            string text,
            AvailableLanguages targetLang);
    }
}