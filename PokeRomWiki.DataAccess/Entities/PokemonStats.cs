using System.ComponentModel.DataAnnotations;

namespace PokeRomWiki.DataAccess.Entities
{
    public class PokemonStats
    {
        [Key]
        public int Id { get; set; }
        public int PokemonId { get; set; }
        public required Pokemon Pokemon { get; set; }
        public int HP { get; set; }
        public int Attack { get; set; }
        public int Defense { get; set; }
        public int SpecialAttack { get; set; }
        public int SpecialDefense { get; set; }
        public int Speed { get; set; }
    }
}
