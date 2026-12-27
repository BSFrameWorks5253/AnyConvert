using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Ebook;

/// <summary>Conversion logic script for OEB → LRF.</summary>
public sealed class OebToLrfLogic : ConversionPairLogicBase
{
    public override string From => "oeb";
    public override string To => "lrf";
    public override FormatCategory Category => FormatCategory.Ebook;
    public override string DisplayName => "OEB to LRF";
}
