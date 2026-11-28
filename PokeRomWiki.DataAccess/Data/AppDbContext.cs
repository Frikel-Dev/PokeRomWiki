using Microsoft.EntityFrameworkCore;
using PokeRomWiki.DataAccess.Entities;

namespace PokeRomWiki.DataAccess.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<User> Users { get; set; } = null!;
        public DbSet<Game> Games { get; set; } = null!;
        public DbSet<Pokedex> Pokedexes { get; set; } = null!;
        public DbSet<Pokemon> Pokemons { get; set; } = null!;
        public DbSet<PokemonType> PokemonTypes { get; set; } = null!;
        public DbSet<PokemonTypeAssignment> PokemonTypeAssignments { get; set; } = null!;
        public DbSet<Ability> Abilities { get; set; } = null!;
        public DbSet<PokemonAbility> PokemonAbilities { get; set; } = null!;
        public DbSet<Move> Moves { get; set; } = null!;
        public DbSet<PokemonMove> PokemonMoves { get; set; } = null!;
        public DbSet<PokemonImage> PokemonImages { get; set; } = null!;
        public DbSet<PokemonStats> PokemonStats { get; set; } = null!;
        public DbSet<PokemonEvolution> PokemonEvolutions { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<PokemonTypeAssignment>()
                .HasIndex(assignment => new { assignment.PokemonId, assignment.PokemonTypeId })
                .IsUnique();

            modelBuilder.Entity<PokemonTypeAssignment>()
                .HasIndex(assignment => new { assignment.PokemonId, assignment.Slot })
                .IsUnique();

            modelBuilder.Entity<PokemonAbility>()
                .HasIndex(assignment => new { assignment.PokemonId, assignment.AbilityId })
                .IsUnique();

            modelBuilder.Entity<PokemonMove>()
                .HasIndex(assignment => new { assignment.PokemonId, assignment.MoveId, assignment.LearnMethod })
                .IsUnique();

            modelBuilder.Entity<PokemonStats>()
                .HasIndex(stats => stats.PokemonId)
                .IsUnique();

            modelBuilder.Entity<PokemonEvolution>()
                .HasOne(evolution => evolution.Pokemon)
                .WithMany(pokemon => pokemon.Evolutions)
                .HasForeignKey(evolution => evolution.PokemonId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<PokemonEvolution>()
                .HasOne(evolution => evolution.EvolvesToPokemon)
                .WithMany(pokemon => pokemon.EvolvedFrom)
                .HasForeignKey(evolution => evolution.EvolvesToPokemonId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
