using System.Reflection;
using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics;

/// <summary>
/// Central registry of every per-pair conversion logic script in <c>AnyConvert.Engines.ConvertLogics</c>.
/// Scripts are discovered lazily from the assembly so there is no manual list to maintain.
/// </summary>
public static class ConvertLogicsRegistry
{
    private static readonly Lazy<IReadOnlyList<IConversionPairLogic>> LazyAll = new(DiscoverAll);
    private static readonly Lazy<IReadOnlyDictionary<(string From, string To), IConversionPairLogic>> LazyByPair =
        new(() => LazyAll.Value.ToDictionary(
            l => (l.From.ToLowerInvariant(), l.To.ToLowerInvariant()),
            l => l));

    /// <summary>All registered conversion-pair logic scripts.</summary>
    public static IReadOnlyList<IConversionPairLogic> All => LazyAll.Value;

    /// <summary>Total number of registered conversion-pair logic scripts.</summary>
    public static int Count => LazyAll.Value.Count;

    /// <summary>Finds the dedicated logic script for <paramref name="from"/> → <paramref name="to"/>, or null if none exists.</summary>
    public static IConversionPairLogic? Find(string from, string to) =>
        LazyByPair.Value.GetValueOrDefault((from.ToLowerInvariant(), to.ToLowerInvariant()));

    /// <summary>Returns all conversion-pair logic scripts under the given <paramref name="category"/>.</summary>
    public static IReadOnlyList<IConversionPairLogic> ForCategory(FormatCategory category) =>
        [.. LazyAll.Value.Where(l => l.Category == category)];

    private static IReadOnlyList<IConversionPairLogic> DiscoverAll() =>
        [.. Assembly.GetExecutingAssembly()
            .GetTypes()
            .Where(t => t is { IsClass: true, IsAbstract: false } && typeof(IConversionPairLogic).IsAssignableFrom(t))
            .Select(t => (IConversionPairLogic)Activator.CreateInstance(t)!)
            .OrderBy(l => l.Category.ToString(), StringComparer.Ordinal)
            .ThenBy(l => l.From, StringComparer.Ordinal)
            .ThenBy(l => l.To, StringComparer.Ordinal)];
}
