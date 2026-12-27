using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for OpenRaster → SGI.</summary>
public sealed class OraToSgiLogic : ConversionPairLogicBase
{
    public override string From => "ora";
    public override string To => "sgi";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "OpenRaster to SGI";
}
