using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for WBMP → JPEG XL.</summary>
public sealed class WbmpToJxlLogic : ConversionPairLogicBase
{
    public override string From => "wbmp";
    public override string To => "jxl";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "WBMP to JPEG XL";
}
