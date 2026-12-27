using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for JPEG XL → ICNS.</summary>
public sealed class JxlToIcnsLogic : ConversionPairLogicBase
{
    public override string From => "jxl";
    public override string To => "icns";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "JPEG XL to ICNS";
}
