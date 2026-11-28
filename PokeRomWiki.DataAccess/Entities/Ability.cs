using System.ComponentModel.DataAnnotations;

namespace PokeRomWiki.DataAccess.Entities
{
    public class Ability
    {
        [Key]
        public int Id { get; set; }
        public required string Name { get; set; }
        public string? Description { get; set; }
        public ICollection<PokemonAbility> PokemonAssignments { get; set; } = new List<PokemonAbility>();
    }
}
