using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for OpenRaster → WEBP.</summary>
public sealed class OraToWebpLogic : ConversionPairLogicBase
{
    public override string From => "ora";
    public override string To => "webp";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "OpenRaster to WEBP";
}
