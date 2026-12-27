using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for OpenRaster → JPEG XL.</summary>
public sealed class OraToJxlLogic : ConversionPairLogicBase
{
    public override string From => "ora";
    public override string To => "jxl";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "OpenRaster to JPEG XL";
}
