using System.ComponentModel.DataAnnotations;

namespace PokeRomWiki.DataAccess.Entities
{
    public class Pokemon
    {
        [Key]
        public int Id { get; set; }
        public required string Name { get; set; }
        public int? PokedexNumber { get; set; }
        public string? Category { get; set; }
        public string? Description { get; set; }
        public decimal? HeightInMeters { get; set; }
        public decimal? WeightInKilograms { get; set; }
        public int? BaseExperience { get; set; }
        public int? CaptureRate { get; set; }
        public bool IsActive { get; set; }
        public int PokedexId { get; set; }
        public required Pokedex Pokedex { get; set; }
        public ICollection<PokemonTypeAssignment> Types { get; set; } = new List<PokemonTypeAssignment>();
        public ICollection<PokemonAbility> Abilities { get; set; } = new List<PokemonAbility>();
        public ICollection<PokemonMove> Moves { get; set; } = new List<PokemonMove>();
        public ICollection<PokemonImage> Images { get; set; } = new List<PokemonImage>();
        public PokemonStats? Stats { get; set; }
        public ICollection<PokemonEvolution> Evolutions { get; set; } = new List<PokemonEvolution>();
        public ICollection<PokemonEvolution> EvolvedFrom { get; set; } = new List<PokemonEvolution>();
    }
}
