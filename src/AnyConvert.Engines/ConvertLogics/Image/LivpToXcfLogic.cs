using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for Live Photo (LIVP) → GIMP (XCF).</summary>
public sealed class LivpToXcfLogic : ConversionPairLogicBase
{
    public override string From => "livp";
    public override string To => "xcf";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "Live Photo (LIVP) to GIMP (XCF)";
}
