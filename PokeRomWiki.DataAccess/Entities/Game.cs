using System.ComponentModel.DataAnnotations;

namespace PokeRomWiki.DataAccess.Entities
{
    public class Game
    {
        [Key]
        public int Id { get; set; }
        public required string Name { get; set; }
        public bool IsActive { get; set; }
        public ICollection<Pokedex> Pokedexes { get; set; } = new List<Pokedex>();
    }
}
