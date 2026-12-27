using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for IFF ILBM (Deluxe Paint) → GIMP (XCF).</summary>
public sealed class IlbmToXcfLogic : ConversionPairLogicBase
{
    public override string From => "ilbm";
    public override string To => "xcf";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "IFF ILBM (Deluxe Paint) to GIMP (XCF)";
}
