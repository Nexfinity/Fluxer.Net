namespace Fluxer.Net;

/// <summary>
/// A community badge, as listed in <see cref="PartialGuild.BadgeIds"/>.
/// </summary>
public interface IInstanceBadge
{
    /// <summary>
    /// The ID of the badge.
    /// </summary>
    ulong Id { get; }

    /// <summary>
    /// The name of the badge.
    /// </summary>
    string Name { get; }

    /// <summary>
    /// The text shown under the name when hovering over the badge.
    /// </summary>
    string? Description { get; }

    /// <summary>
    /// The URL of the badge image.
    /// </summary>
    string AssetUrl { get; }

    /// <summary>
    /// The link the badge opens, if any.
    /// </summary>
    string? Href { get; }

    /// <summary>
    /// The position of the badge in the catalog.
    /// </summary>
    int Position { get; }
}