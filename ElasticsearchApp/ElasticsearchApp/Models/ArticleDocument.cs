namespace ElasticsearchApp.Models
{
    public class ArticleDocument
    {
        public int Id { get; set; }

        // Основное поле для полнотекстового поиска
        public string Name { get; set; } = string.Empty;
        public string Content { get; set; } = string.Empty;
    }
}
