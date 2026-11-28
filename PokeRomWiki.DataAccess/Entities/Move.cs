using System.ComponentModel.DataAnnotations;

namespace PokeRomWiki.DataAccess.Entities
{
    public class Move
    {
        [Key]
        public int Id { get; set; }
        public required string Name { get; set; }
        public string? Description { get; set; }
        public string? Category { get; set; }
        public int? Power { get; set; }
        public decimal? Accuracy { get; set; }
        public int? PP { get; set; }
        public int? PokemonTypeId { get; set; }
        public PokemonType? PokemonType { get; set; }
        public ICollection<PokemonMove> PokemonAssignments { get; set; } = new List<PokemonMove>();
    }
}
