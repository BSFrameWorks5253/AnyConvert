using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for WEBP → WBMP.</summary>
public sealed class WebpToWbmpLogic : ConversionPairLogicBase
{
    public override string From => "webp";
    public override string To => "wbmp";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "WEBP to WBMP";
}
