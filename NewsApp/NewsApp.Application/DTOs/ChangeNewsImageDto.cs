namespace NewsApp.Application.DTOs
{
    public class ChangeNewsImageDto
    {
        public Guid Id { get; set; }
        public string ImageUrl { get; set; } = string.Empty;
    }
}