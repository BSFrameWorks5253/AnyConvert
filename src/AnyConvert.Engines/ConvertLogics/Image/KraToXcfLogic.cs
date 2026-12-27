using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for Krita (KRA) → GIMP (XCF).</summary>
public sealed class KraToXcfLogic : ConversionPairLogicBase
{
    public override string From => "kra";
    public override string To => "xcf";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "Krita (KRA) to GIMP (XCF)";
}
