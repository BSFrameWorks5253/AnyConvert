using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Ebook;

/// <summary>Conversion logic script for SNB → LRF.</summary>
public sealed class SnbToLrfLogic : ConversionPairLogicBase
{
    public override string From => "snb";
    public override string To => "lrf";
    public override FormatCategory Category => FormatCategory.Ebook;
    public override string DisplayName => "SNB to LRF";
}
