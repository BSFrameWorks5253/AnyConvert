using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for GIMP (XCF) → DDS.</summary>
public sealed class XcfToDdsLogic : ConversionPairLogicBase
{
    public override string From => "xcf";
    public override string To => "dds";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "GIMP (XCF) to DDS";
}
