using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for JPEG XR → WBMP.</summary>
public sealed class JxrToWbmpLogic : ConversionPairLogicBase
{
    public override string From => "jxr";
    public override string To => "wbmp";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "JPEG XR to WBMP";
}
