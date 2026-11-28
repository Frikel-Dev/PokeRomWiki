namespace PokeRomWiki.Portal.Models;

public sealed record FeaturedProject(
    string Name,
    string Platform,
    string Genre,
    string Description,
    string[] Tags,
    string ArtClass,
    string ArtCaption,
    string IconName,
    string Index,
    string? CoverImage = null,
    string? Href = null);
