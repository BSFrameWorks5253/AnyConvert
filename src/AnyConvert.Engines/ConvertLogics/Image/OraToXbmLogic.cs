using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for OpenRaster → XBM.</summary>
public sealed class OraToXbmLogic : ConversionPairLogicBase
{
    public override string From => "ora";
    public override string To => "xbm";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "OpenRaster to XBM";
}
