namespace NewsApp.Web.Models
{
    public class NewsViewModel
    {
        public Guid Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Content { get; set; } = string.Empty;
        public string Language { get; set; } = string.Empty;
        public List<NewsTranslationViewModel> Translations { get; set; } = new();
    }
}