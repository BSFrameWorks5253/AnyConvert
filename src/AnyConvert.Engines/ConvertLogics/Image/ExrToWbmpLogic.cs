using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for OpenEXR → WBMP.</summary>
public sealed class ExrToWbmpLogic : ConversionPairLogicBase
{
    public override string From => "exr";
    public override string To => "wbmp";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "OpenEXR to WBMP";
}
