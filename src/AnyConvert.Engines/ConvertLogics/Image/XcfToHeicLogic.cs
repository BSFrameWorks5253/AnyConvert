using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for GIMP (XCF) → HEIC.</summary>
public sealed class XcfToHeicLogic : ConversionPairLogicBase
{
    public override string From => "xcf";
    public override string To => "heic";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "GIMP (XCF) to HEIC";
}
