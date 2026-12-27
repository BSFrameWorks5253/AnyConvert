using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for WEBP → ICNS.</summary>
public sealed class WebpToIcnsLogic : ConversionPairLogicBase
{
    public override string From => "webp";
    public override string To => "icns";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "WEBP to ICNS";
}
