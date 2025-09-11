using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ShortURL.Entities
{
    [Table("urls")]
    public class SUrl
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("id")]
        public int Id { get; set; }

        [Column("url")]
        public required string Url { get; set; }

        [Column("short_code")]
        public required string ShortCode { get; set; }

        [Column("created_at")]
        public required DateTime CreatedAt { get; set; }

        [Column("updated_at")]
        public required DateTime UpdatedAt { get; set; }

        [Column("access_count")]
        public required int AccessCount { get; set; }
    }
}