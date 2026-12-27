using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for ICO → GIMP (XCF).</summary>
public sealed class IcoToXcfLogic : ConversionPairLogicBase
{
    public override string From => "ico";
    public override string To => "xcf";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "ICO to GIMP (XCF)";
}
