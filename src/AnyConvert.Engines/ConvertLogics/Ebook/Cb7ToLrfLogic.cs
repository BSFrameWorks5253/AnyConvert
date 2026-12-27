using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Ebook;

/// <summary>Conversion logic script for CB7 → LRF.</summary>
public sealed class Cb7ToLrfLogic : ConversionPairLogicBase
{
    public override string From => "cb7";
    public override string To => "lrf";
    public override FormatCategory Category => FormatCategory.Ebook;
    public override string DisplayName => "CB7 to LRF";
}
