using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for OpenRaster → ICNS.</summary>
public sealed class OraToIcnsLogic : ConversionPairLogicBase
{
    public override string From => "ora";
    public override string To => "icns";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "OpenRaster to ICNS";
}
