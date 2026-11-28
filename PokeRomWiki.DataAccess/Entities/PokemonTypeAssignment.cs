using System.ComponentModel.DataAnnotations;

namespace PokeRomWiki.DataAccess.Entities
{
    public class PokemonTypeAssignment
    {
        [Key]
        public int Id { get; set; }
        public int PokemonId { get; set; }
        public required Pokemon Pokemon { get; set; }
        public int PokemonTypeId { get; set; }
        public required PokemonType PokemonType { get; set; }
        public int Slot { get; set; }
    }
}
