namespace ShortURL.DTOs
{
    public class ShortURLDTO
    {
        public required string Url { get; set; }

        public required string ShortCode { get; set; }

        public required DateTime CreatedAt { get; set; }
        public required DateTime UpdatedAt { get; set; }

    }

}