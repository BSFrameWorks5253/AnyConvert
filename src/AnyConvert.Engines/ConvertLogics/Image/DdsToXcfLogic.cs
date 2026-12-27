using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for DDS → GIMP (XCF).</summary>
public sealed class DdsToXcfLogic : ConversionPairLogicBase
{
    public override string From => "dds";
    public override string To => "xcf";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "DDS to GIMP (XCF)";
}
