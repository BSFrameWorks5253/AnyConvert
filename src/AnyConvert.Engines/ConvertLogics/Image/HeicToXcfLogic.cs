using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for HEIC → GIMP (XCF).</summary>
public sealed class HeicToXcfLogic : ConversionPairLogicBase
{
    public override string From => "heic";
    public override string To => "xcf";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "HEIC to GIMP (XCF)";
}
