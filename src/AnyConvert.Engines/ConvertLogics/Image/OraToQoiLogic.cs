using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for OpenRaster → QOI.</summary>
public sealed class OraToQoiLogic : ConversionPairLogicBase
{
    public override string From => "ora";
    public override string To => "qoi";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "OpenRaster to QOI";
}
