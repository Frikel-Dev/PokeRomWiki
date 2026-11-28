using System.ComponentModel.DataAnnotations;

namespace PokeRomWiki.DataAccess.Entities
{
    public class PokemonType
    {
        [Key]
        public int Id { get; set; }
        public required string Name { get; set; }
        public ICollection<PokemonTypeAssignment> PokemonAssignments { get; set; } = new List<PokemonTypeAssignment>();
        public ICollection<Move> Moves { get; set; } = new List<Move>();
    }
}
