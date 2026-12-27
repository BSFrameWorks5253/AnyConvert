using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for OpenRaster → AVIF.</summary>
public sealed class OraToAvifLogic : ConversionPairLogicBase
{
    public override string From => "ora";
    public override string To => "avif";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "OpenRaster to AVIF";
}
