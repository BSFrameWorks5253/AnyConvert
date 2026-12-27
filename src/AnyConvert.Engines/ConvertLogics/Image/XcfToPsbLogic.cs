using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for GIMP (XCF) → PSB.</summary>
public sealed class XcfToPsbLogic : ConversionPairLogicBase
{
    public override string From => "xcf";
    public override string To => "psb";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "GIMP (XCF) to PSB";
}
