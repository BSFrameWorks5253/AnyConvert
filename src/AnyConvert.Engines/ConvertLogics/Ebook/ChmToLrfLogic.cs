using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Ebook;

/// <summary>Conversion logic script for CHM → LRF.</summary>
public sealed class ChmToLrfLogic : ConversionPairLogicBase
{
    public override string From => "chm";
    public override string To => "lrf";
    public override FormatCategory Category => FormatCategory.Ebook;
    public override string DisplayName => "CHM to LRF";
}
