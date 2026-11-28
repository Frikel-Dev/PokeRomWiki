using System.ComponentModel.DataAnnotations;

namespace PokeRomWiki.DataAccess.Entities
{
    public class PokemonEvolution
    {
        [Key]
        public int Id { get; set; }
        public int PokemonId { get; set; }
        public required Pokemon Pokemon { get; set; }
        public int EvolvesToPokemonId { get; set; }
        public required Pokemon EvolvesToPokemon { get; set; }
        public required string Method { get; set; }
        public string? Condition { get; set; }
    }
}
