using Microsoft.AspNetCore.Http;

namespace NewsApp.Application.DTOs
{
    public class CreateNewsDto
    {
        public string Title { get; set; } = string.Empty;
        public string Subtitle { get; set; } = string.Empty;
        public string Text { get; set; } = string.Empty;
        public string Language { get; set; } = string.Empty;
        public IFormFile? ImageFile { get; set; }
    }
}