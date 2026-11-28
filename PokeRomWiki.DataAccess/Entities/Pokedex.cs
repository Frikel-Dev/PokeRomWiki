using System.ComponentModel.DataAnnotations;

namespace PokeRomWiki.DataAccess.Entities
{
    public class Pokedex
    {
        [Key]
        public int Id { get; set; }
        public required string Name { get; set; }
        public bool IsActive { get; set; }
        public int GameId { get; set; }
        public required Game Game { get; set; }
        public ICollection<Pokemon> Pokemons { get; set; } = new List<Pokemon>();
    }
}
