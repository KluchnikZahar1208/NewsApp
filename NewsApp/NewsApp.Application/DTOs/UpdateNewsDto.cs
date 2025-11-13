using Microsoft.AspNetCore.Http;

namespace NewsApp.Application.DTOs
{
    public class UpdateNewsDto
    {
        public IFormFile? Image { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Subtitle { get; set; } = string.Empty;
        public string Text { get; set; } = string.Empty;
    }
}