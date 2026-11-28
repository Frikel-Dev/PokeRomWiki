namespace PokeRomWiki.Portal.Models;

public sealed record KantoPokemonRecord(int Number, string Name, string Slug, string PrimaryType, string? SecondaryType)
{
    public IEnumerable<string> Types => SecondaryType is { } secondaryType
        ? new[] { PrimaryType, secondaryType }
        : new[] { PrimaryType };
}

public static class KantoPokemonCatalog
{
    private static readonly string[] Names =
    [
        "Bulbasaur", "Ivysaur", "Venusaur", "Charmander", "Charmeleon", "Charizard",
        "Squirtle", "Wartortle", "Blastoise", "Caterpie", "Metapod", "Butterfree",
        "Weedle", "Kakuna", "Beedrill", "Pidgey", "Pidgeotto", "Pidgeot",
        "Rattata", "Raticate", "Spearow", "Fearow", "Ekans", "Arbok",
        "Pikachu", "Raichu", "Sandshrew", "Sandslash", "Nidoran♀", "Nidorina",
        "Nidoqueen", "Nidoran♂", "Nidorino", "Nidoking", "Clefairy", "Clefable",
        "Vulpix", "Ninetales", "Jigglypuff", "Wigglytuff", "Zubat", "Golbat",
        "Oddish", "Gloom", "Vileplume", "Paras", "Parasect", "Venonat",
        "Venomoth", "Diglett", "Dugtrio", "Meowth", "Persian", "Psyduck",
        "Golduck", "Mankey", "Primeape", "Growlithe", "Arcanine", "Poliwag",
        "Poliwhirl", "Poliwrath", "Abra", "Kadabra", "Alakazam", "Machop",
        "Machoke", "Machamp", "Bellsprout", "Weepinbell", "Victreebel", "Tentacool",
        "Tentacruel", "Geodude", "Graveler", "Golem", "Ponyta", "Rapidash",
        "Slowpoke", "Slowbro", "Magnemite", "Magneton", "Farfetch'd", "Doduo",
        "Dodrio", "Seel", "Dewgong", "Grimer", "Muk", "Shellder",
        "Cloyster", "Gastly", "Haunter", "Gengar", "Onix", "Drowzee",
        "Hypno", "Krabby", "Kingler", "Voltorb", "Electrode", "Exeggcute",
        "Exeggutor", "Cubone", "Marowak", "Hitmonlee", "Hitmonchan", "Lickitung",
        "Koffing", "Weezing", "Rhyhorn", "Rhydon", "Chansey", "Tangela",
        "Kangaskhan", "Horsea", "Seadra", "Goldeen", "Seaking", "Staryu",
        "Starmie", "Mr. Mime", "Scyther", "Jynx", "Electabuzz", "Magmar",
        "Pinsir", "Tauros", "Magikarp", "Gyarados", "Lapras", "Ditto",
        "Eevee", "Vaporeon", "Jolteon", "Flareon", "Porygon", "Omanyte",
        "Omastar", "Kabuto", "Kabutops", "Aerodactyl", "Snorlax", "Articuno",
        "Zapdos", "Moltres", "Dratini", "Dragonair", "Dragonite", "Mewtwo", "Mew"
    ];

    private static readonly IReadOnlyDictionary<string, string> TypesByName = new Dictionary<string, string>(StringComparer.Ordinal)
    {
        ["Bulbasaur"] = "Planta/Veneno", ["Ivysaur"] = "Planta/Veneno", ["Venusaur"] = "Planta/Veneno",
        ["Charmander"] = "Fuego", ["Charmeleon"] = "Fuego", ["Charizard"] = "Fuego/Volador",
        ["Squirtle"] = "Agua", ["Wartortle"] = "Agua", ["Blastoise"] = "Agua",
        ["Caterpie"] = "Bicho", ["Metapod"] = "Bicho", ["Butterfree"] = "Bicho/Volador",
        ["Weedle"] = "Bicho/Veneno", ["Kakuna"] = "Bicho/Veneno", ["Beedrill"] = "Bicho/Veneno",
        ["Pidgey"] = "Normal/Volador", ["Pidgeotto"] = "Normal/Volador", ["Pidgeot"] = "Normal/Volador",
        ["Rattata"] = "Normal", ["Raticate"] = "Normal", ["Spearow"] = "Normal/Volador",
        ["Fearow"] = "Normal/Volador", ["Ekans"] = "Veneno", ["Arbok"] = "Veneno",
        ["Pikachu"] = "Eléctrico", ["Raichu"] = "Eléctrico", ["Sandshrew"] = "Tierra",
        ["Sandslash"] = "Tierra", ["Nidoran♀"] = "Veneno", ["Nidorina"] = "Veneno",
        ["Nidoqueen"] = "Veneno/Tierra", ["Nidoran♂"] = "Veneno", ["Nidorino"] = "Veneno",
        ["Nidoking"] = "Veneno/Tierra", ["Clefairy"] = "Normal", ["Clefable"] = "Normal",
        ["Vulpix"] = "Fuego", ["Ninetales"] = "Fuego", ["Jigglypuff"] = "Normal",
        ["Wigglytuff"] = "Normal", ["Zubat"] = "Veneno/Volador", ["Golbat"] = "Veneno/Volador",
        ["Oddish"] = "Planta/Veneno", ["Gloom"] = "Planta/Veneno", ["Vileplume"] = "Planta/Veneno",
        ["Paras"] = "Bicho/Planta", ["Parasect"] = "Bicho/Planta", ["Venonat"] = "Bicho/Veneno",
        ["Venomoth"] = "Bicho/Veneno", ["Diglett"] = "Tierra", ["Dugtrio"] = "Tierra",
        ["Meowth"] = "Normal", ["Persian"] = "Normal", ["Psyduck"] = "Agua",
        ["Golduck"] = "Agua", ["Mankey"] = "Lucha", ["Primeape"] = "Lucha",
        ["Growlithe"] = "Fuego", ["Arcanine"] = "Fuego", ["Poliwag"] = "Agua",
        ["Poliwhirl"] = "Agua", ["Poliwrath"] = "Agua/Lucha", ["Abra"] = "Psíquico",
        ["Kadabra"] = "Psíquico", ["Alakazam"] = "Psíquico", ["Machop"] = "Lucha",
        ["Machoke"] = "Lucha", ["Machamp"] = "Lucha", ["Bellsprout"] = "Planta/Veneno",
        ["Weepinbell"] = "Planta/Veneno", ["Victreebel"] = "Planta/Veneno", ["Tentacool"] = "Agua/Veneno",
        ["Tentacruel"] = "Agua/Veneno", ["Geodude"] = "Roca/Tierra", ["Graveler"] = "Roca/Tierra",
        ["Golem"] = "Roca/Tierra", ["Ponyta"] = "Fuego", ["Rapidash"] = "Fuego",
        ["Slowpoke"] = "Agua/Psíquico", ["Slowbro"] = "Agua/Psíquico", ["Magnemite"] = "Eléctrico",
        ["Magneton"] = "Eléctrico", ["Farfetch'd"] = "Normal/Volador", ["Doduo"] = "Normal/Volador",
        ["Dodrio"] = "Normal/Volador", ["Seel"] = "Agua", ["Dewgong"] = "Agua/Hielo",
        ["Grimer"] = "Veneno", ["Muk"] = "Veneno", ["Shellder"] = "Agua",
        ["Cloyster"] = "Agua/Hielo", ["Gastly"] = "Fantasma/Veneno", ["Haunter"] = "Fantasma/Veneno",
        ["Gengar"] = "Fantasma/Veneno", ["Onix"] = "Roca/Tierra", ["Drowzee"] = "Psíquico",
        ["Hypno"] = "Psíquico", ["Krabby"] = "Agua", ["Kingler"] = "Agua",
        ["Voltorb"] = "Eléctrico", ["Electrode"] = "Eléctrico", ["Exeggcute"] = "Planta/Psíquico",
        ["Exeggutor"] = "Planta/Psíquico", ["Cubone"] = "Tierra", ["Marowak"] = "Tierra",
        ["Hitmonlee"] = "Lucha", ["Hitmonchan"] = "Lucha", ["Lickitung"] = "Normal",
        ["Koffing"] = "Veneno", ["Weezing"] = "Veneno", ["Rhyhorn"] = "Tierra/Roca",
        ["Rhydon"] = "Tierra/Roca", ["Chansey"] = "Normal", ["Tangela"] = "Planta",
        ["Kangaskhan"] = "Normal", ["Horsea"] = "Agua", ["Seadra"] = "Agua",
        ["Goldeen"] = "Agua", ["Seaking"] = "Agua", ["Staryu"] = "Agua",
        ["Starmie"] = "Agua/Psíquico", ["Mr. Mime"] = "Psíquico", ["Scyther"] = "Bicho/Volador",
        ["Jynx"] = "Hielo/Psíquico", ["Electabuzz"] = "Eléctrico", ["Magmar"] = "Fuego",
        ["Pinsir"] = "Bicho", ["Tauros"] = "Normal", ["Magikarp"] = "Agua",
        ["Gyarados"] = "Agua/Volador", ["Lapras"] = "Agua/Hielo", ["Ditto"] = "Normal",
        ["Eevee"] = "Normal", ["Vaporeon"] = "Agua", ["Jolteon"] = "Eléctrico",
        ["Flareon"] = "Fuego", ["Porygon"] = "Normal", ["Omanyte"] = "Roca/Agua",
        ["Omastar"] = "Roca/Agua", ["Kabuto"] = "Roca/Agua", ["Kabutops"] = "Roca/Agua",
        ["Aerodactyl"] = "Roca/Volador", ["Snorlax"] = "Normal", ["Articuno"] = "Hielo/Volador",
        ["Zapdos"] = "Eléctrico/Volador", ["Moltres"] = "Fuego/Volador", ["Dratini"] = "Dragón",
        ["Dragonair"] = "Dragón", ["Dragonite"] = "Dragón/Volador", ["Mewtwo"] = "Psíquico",
        ["Mew"] = "Psíquico"
    };

    public static IReadOnlyList<KantoPokemonRecord> All { get; } = CreateCatalog();

    public static KantoPokemonRecord? FindBySlug(string slug) =>
        All.FirstOrDefault(pokemon => string.Equals(pokemon.Slug, slug, StringComparison.OrdinalIgnoreCase));

    private static IReadOnlyList<KantoPokemonRecord> CreateCatalog()
    {
        var missingTypes = Names.Where(name => !TypesByName.ContainsKey(name)).ToArray();
        if (missingTypes.Length > 0)
        {
            throw new InvalidOperationException($"Kanto Pokémon are missing type data: {string.Join(", ", missingTypes)}.");
        }

        return Names.Select((name, index) =>
        {
            var types = TypesByName[name].Split('/');
            if (types.Length is < 1 or > 2)
            {
                throw new InvalidOperationException($"Invalid type data for {name}.");
            }

            return new KantoPokemonRecord(
                index + 1,
                name,
                CreateSlug(name),
                types[0],
                types.Length == 2 ? types[1] : null);
        }).ToArray();
    }

    private static string CreateSlug(string name) =>
        name.ToLowerInvariant()
            .Replace("♀", "-f")
            .Replace("♂", "-m")
            .Replace(".", string.Empty)
            .Replace("'", string.Empty)
            .Replace(" ", "-");
}
