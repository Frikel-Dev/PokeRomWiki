using System.ComponentModel.DataAnnotations;

namespace PokeRomWiki.DataAccess.Entities
{
    public class PokemonMove
    {
        [Key]
        public int Id { get; set; }
        public int PokemonId { get; set; }
        public required Pokemon Pokemon { get; set; }
        public int MoveId { get; set; }
        public required Move Move { get; set; }
        public required string LearnMethod { get; set; }
        public int? LevelLearned { get; set; }
    }
}
