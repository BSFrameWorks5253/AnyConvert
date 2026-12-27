using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for GIMP (XCF) → MNG.</summary>
public sealed class XcfToMngLogic : ConversionPairLogicBase
{
    public override string From => "xcf";
    public override string To => "mng";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "GIMP (XCF) to MNG";
}
