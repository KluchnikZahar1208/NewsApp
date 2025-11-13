namespace NewsApp.Application.DTOs
{
    public class UpdateNewsTranslationDto
    {
        public Guid Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Subtitle { get; set; } = string.Empty;
        public string Text { get; set; } = string.Empty;
    }
}