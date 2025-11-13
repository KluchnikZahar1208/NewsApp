namespace NewsApp.Domain.Entities
{
    public class News
    {
        public Guid Id { get; set; }
        public string ImageUrl { get; set; } = string.Empty;
        public ICollection<NewsTranslation> Translations { get; set; } = new List<NewsTranslation>();
    }
}