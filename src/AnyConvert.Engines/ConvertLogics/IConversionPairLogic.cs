using AnyConvert.Core.Conversion;
using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics;

/// <summary>
/// Contract for a single format-pair conversion logic script (e.g. PNG → JPG, DOCX → PDF).
/// Delegates the actual conversion work to the underlying <see cref="IConverter"/> engine.
/// </summary>
public interface IConversionPairLogic
{
    /// <summary>Source format id (from <see cref="FormatRegistry"/>).</summary>
    string From { get; }

    /// <summary>Target format id (from <see cref="FormatRegistry"/>).</summary>
    string To { get; }

    /// <summary>Category folder this conversion logic belongs to.</summary>
    FormatCategory Category { get; }

    /// <summary>Human-readable display name, e.g. <c>"PNG to JPG"</c>.</summary>
    string DisplayName { get; }

    /// <summary>Executes this conversion pair using the selected <paramref name="engine"/>.</summary>
    Task<IReadOnlyList<string>> ConvertAsync(
        IConverter engine,
        ConversionStep step,
        IProgress<double>? progress,
        CancellationToken cancellationToken);
}

/// <summary>
/// Base class for generated per-pair conversion logic scripts.
/// Override <see cref="ConvertAsync"/> to add custom pre- or post-processing for a specific format pair.
/// </summary>
public abstract class ConversionPairLogicBase : IConversionPairLogic
{
    public abstract string From { get; }
    public abstract string To { get; }
    public abstract FormatCategory Category { get; }
    public abstract string DisplayName { get; }

    public virtual Task<IReadOnlyList<string>> ConvertAsync(
        IConverter engine,
        ConversionStep step,
        IProgress<double>? progress,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(engine);
        ArgumentNullException.ThrowIfNull(step);

        var normalized = step with { From = From, To = To };
        return engine.ConvertAsync(normalized, progress, cancellationToken);
    }
}
