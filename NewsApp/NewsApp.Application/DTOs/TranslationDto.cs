namespace NewsApp.Application.DTOs
{
    public class TranslationDto
    {
        public Guid NewsId { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Subtitle { get; set; } = string.Empty;
        public string Content { get; set; } = string.Empty;
    }
}