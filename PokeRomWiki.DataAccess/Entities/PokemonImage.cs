using System.ComponentModel.DataAnnotations;

namespace PokeRomWiki.DataAccess.Entities
{
    public class PokemonImage
    {
        [Key]
        public int Id { get; set; }
        public int PokemonId { get; set; }
        public required Pokemon Pokemon { get; set; }
        public required string ImageUrl { get; set; }
        public string? AltText { get; set; }
        public string? ImageType { get; set; }
        public string? SourceUrl { get; set; }
        public string? Attribution { get; set; }
    }
}
