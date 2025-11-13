namespace NewsApp.Web.Models
{
    public class NewsTranslationViewModel
    {
        public Guid Id { get; set; }
        public string Language { get; set; } = string.Empty;
        public string TranslatedTitle { get; set; } = string.Empty;
        public string TranslatedContent { get; set; } = string.Empty;
    }
}