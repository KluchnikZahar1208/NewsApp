namespace NewsApp.Application.DTOs
{
    public class NewsDto
    {
        public Guid Id { get; set; }
        public Guid TranslationId { get; set; }
        public string ImageUrl { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
        public string Subtitle { get; set; } = string.Empty;
        public string Text { get; set; } = string.Empty;
        public string Language { get; set; } = string.Empty;
    }
}