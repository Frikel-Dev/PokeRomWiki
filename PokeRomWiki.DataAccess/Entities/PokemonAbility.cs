using System.ComponentModel.DataAnnotations;

namespace PokeRomWiki.DataAccess.Entities
{
    public class PokemonAbility
    {
        [Key]
        public int Id { get; set; }
        public int PokemonId { get; set; }
        public required Pokemon Pokemon { get; set; }
        public int AbilityId { get; set; }
        public required Ability Ability { get; set; }
        public bool IsHidden { get; set; }
    }
}
