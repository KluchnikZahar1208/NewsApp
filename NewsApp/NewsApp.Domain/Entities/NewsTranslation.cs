using NewsApp.Domain.Enums;

namespace NewsApp.Domain.Entities
{
    public class NewsTranslation
    {
        public Guid Id { get; set; }
        public Guid NewsId { get; set; }
        public AvailableLanguages Language { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Subtitle { get; set; } = string.Empty;
        public string Content { get; set; } = string.Empty;
        public News News { get; set; } = null!;
    }
}