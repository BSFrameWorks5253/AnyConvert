using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for BMP → WBMP.</summary>
public sealed class BmpToWbmpLogic : ConversionPairLogicBase
{
    public override string From => "bmp";
    public override string To => "wbmp";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "BMP to WBMP";
}
