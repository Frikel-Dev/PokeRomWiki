namespace PokeRomWiki.Portal.Models;

public sealed record KantoEvolutionMember(KantoPokemonRecord Pokemon, string? Requirement);

public sealed record KantoEvolutionFamily(IReadOnlyList<IReadOnlyList<KantoEvolutionMember>> Stages);

public static class KantoEvolutionCatalog
{
    private static readonly IReadOnlyDictionary<string, string> EvolutionRequirements = new Dictionary<string, string>(StringComparer.Ordinal)
    {
        ["ivysaur"] = "Nivel 16",
        ["venusaur"] = "Nivel 32",
        ["charmeleon"] = "Nivel 16",
        ["charizard"] = "Nivel 36",
        ["wartortle"] = "Nivel 16",
        ["blastoise"] = "Nivel 36",
        ["metapod"] = "Nivel 7",
        ["butterfree"] = "Nivel 10",
        ["kakuna"] = "Nivel 7",
        ["beedrill"] = "Nivel 10",
        ["pidgeotto"] = "Nivel 18",
        ["pidgeot"] = "Nivel 36",
        ["raticate"] = "Nivel 20",
        ["raichu"] = "Piedra Trueno",
        ["sandslash"] = "Nivel 22",
        ["nidorina"] = "Nivel 16",
        ["nidoqueen"] = "Piedra Lunar",
        ["nidorino"] = "Nivel 16",
        ["nidoking"] = "Piedra Lunar",
        ["clefable"] = "Piedra Lunar",
        ["ninetales"] = "Piedra Fuego",
        ["wigglytuff"] = "Piedra Lunar",
        ["golbat"] = "Nivel 22",
        ["gloom"] = "Nivel 21",
        ["vileplume"] = "Piedra Hoja",
        ["poliwhirl"] = "Nivel 25",
        ["poliwrath"] = "Piedra Agua",
        ["kadabra"] = "Nivel 16",
        ["alakazam"] = "Intercambio",
        ["machoke"] = "Nivel 28",
        ["machamp"] = "Intercambio",
        ["weepinbell"] = "Nivel 21",
        ["victreebel"] = "Piedra Hoja",
        ["graveler"] = "Nivel 25",
        ["golem"] = "Intercambio",
        ["rapidash"] = "Nivel 40",
        ["slowbro"] = "Nivel 37",
        ["dodrio"] = "Nivel 31",
        ["dewgong"] = "Nivel 34",
        ["muk"] = "Nivel 38",
        ["cloyster"] = "Piedra Agua",
        ["haunter"] = "Nivel 25",
        ["gengar"] = "Intercambio",
        ["hypno"] = "Nivel 26",
        ["kingler"] = "Nivel 28",
        ["electrode"] = "Nivel 30",
        ["exeggutor"] = "Piedra Hoja",
        ["marowak"] = "Nivel 28",
        ["weezing"] = "Nivel 35",
        ["rhydon"] = "Nivel 42",
        ["starmie"] = "Piedra Agua",
        ["gyarados"] = "Nivel 20",
        ["vaporeon"] = "Piedra Agua",
        ["jolteon"] = "Piedra Trueno",
        ["flareon"] = "Piedra Fuego",
        ["omastar"] = "Nivel 40",
        ["kabutops"] = "Nivel 40",
        ["dragonair"] = "Nivel 30",
        ["dragonite"] = "Nivel 55"
    };

    private static readonly IReadOnlyList<KantoEvolutionFamily> Families =
    [
        CreateFamily(("bulbasaur", 0), ("ivysaur", 1), ("venusaur", 2)),
        CreateFamily(("charmander", 0), ("charmeleon", 1), ("charizard", 2)),
        CreateFamily(("squirtle", 0), ("wartortle", 1), ("blastoise", 2)),
        CreateFamily(("caterpie", 0), ("metapod", 1), ("butterfree", 2)),
        CreateFamily(("weedle", 0), ("kakuna", 1), ("beedrill", 2)),
        CreateFamily(("pidgey", 0), ("pidgeotto", 1), ("pidgeot", 2)),
        CreateFamily(("rattata", 0), ("raticate", 1)),
        CreateFamily(("pikachu", 0), ("raichu", 1)),
        CreateFamily(("sandshrew", 0), ("sandslash", 1)),
        CreateFamily(("nidoran-f", 0), ("nidorina", 1), ("nidoqueen", 2)),
        CreateFamily(("nidoran-m", 0), ("nidorino", 1), ("nidoking", 2)),
        CreateFamily(("clefairy", 0), ("clefable", 1)),
        CreateFamily(("vulpix", 0), ("ninetales", 1)),
        CreateFamily(("jigglypuff", 0), ("wigglytuff", 1)),
        CreateFamily(("zubat", 0), ("golbat", 1)),
        CreateFamily(("oddish", 0), ("gloom", 1), ("vileplume", 2)),
        CreateFamily(("poliwag", 0), ("poliwhirl", 1), ("poliwrath", 2)),
        CreateFamily(("abra", 0), ("kadabra", 1), ("alakazam", 2)),
        CreateFamily(("machop", 0), ("machoke", 1), ("machamp", 2)),
        CreateFamily(("bellsprout", 0), ("weepinbell", 1), ("victreebel", 2)),
        CreateFamily(("geodude", 0), ("graveler", 1), ("golem", 2)),
        CreateFamily(("ponyta", 0), ("rapidash", 1)),
        CreateFamily(("slowpoke", 0), ("slowbro", 1)),
        CreateFamily(("doduo", 0), ("dodrio", 1)),
        CreateFamily(("seel", 0), ("dewgong", 1)),
        CreateFamily(("grimer", 0), ("muk", 1)),
        CreateFamily(("shellder", 0), ("cloyster", 1)),
        CreateFamily(("gastly", 0), ("haunter", 1), ("gengar", 2)),
        CreateFamily(("drowzee", 0), ("hypno", 1)),
        CreateFamily(("krabby", 0), ("kingler", 1)),
        CreateFamily(("voltorb", 0), ("electrode", 1)),
        CreateFamily(("exeggcute", 0), ("exeggutor", 1)),
        CreateFamily(("cubone", 0), ("marowak", 1)),
        CreateFamily(("koffing", 0), ("weezing", 1)),
        CreateFamily(("rhyhorn", 0), ("rhydon", 1)),
        CreateFamily(("staryu", 0), ("starmie", 1)),
        CreateFamily(("magikarp", 0), ("gyarados", 1)),
        CreateFamily(("eevee", 0), ("vaporeon", 1), ("jolteon", 1), ("flareon", 1)),
        CreateFamily(("omanyte", 0), ("omastar", 1)),
        CreateFamily(("kabuto", 0), ("kabutops", 1)),
        CreateFamily(("dratini", 0), ("dragonair", 1), ("dragonite", 2))
    ];

    public static KantoEvolutionFamily? FindForSlug(string slug) =>
        Families.FirstOrDefault(family =>
            family.Stages
                .SelectMany(stage => stage)
                .Any(member => string.Equals(member.Pokemon.Slug, slug, StringComparison.OrdinalIgnoreCase)));

    private static KantoEvolutionFamily CreateFamily(params (string Slug, int Stage)[] entries)
    {
        var stages = entries
            .GroupBy(entry => entry.Stage)
            .OrderBy(stage => stage.Key)
            .Select(stage => (IReadOnlyList<KantoEvolutionMember>)stage
                .Select(entry =>
                {
                    var pokemon = KantoPokemonCatalog.FindBySlug(entry.Slug)
                        ?? throw new InvalidOperationException($"Unknown Pokémon in evolution catalog: {entry.Slug}.");
                    var requirement = entry.Stage == 0 ? null : GetRequirement(entry.Slug);

                    return new KantoEvolutionMember(pokemon, requirement);
                })
                .ToArray())
            .ToArray();

        return new KantoEvolutionFamily(stages);
    }

    private static string GetRequirement(string slug) =>
        EvolutionRequirements.TryGetValue(slug, out var requirement)
            ? requirement
            : throw new InvalidOperationException($"Evolution requirement is missing for {slug}.");
}
