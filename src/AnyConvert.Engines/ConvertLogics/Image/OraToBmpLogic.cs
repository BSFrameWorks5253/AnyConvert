using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for OpenRaster → BMP.</summary>
public sealed class OraToBmpLogic : ConversionPairLogicBase
{
    public override string From => "ora";
    public override string To => "bmp";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "OpenRaster to BMP";
}
