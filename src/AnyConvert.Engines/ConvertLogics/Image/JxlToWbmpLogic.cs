using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for JPEG XL → WBMP.</summary>
public sealed class JxlToWbmpLogic : ConversionPairLogicBase
{
    public override string From => "jxl";
    public override string To => "wbmp";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "JPEG XL to WBMP";
}
