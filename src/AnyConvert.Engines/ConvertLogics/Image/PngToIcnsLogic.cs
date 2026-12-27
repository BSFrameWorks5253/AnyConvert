using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for PNG → ICNS.</summary>
public sealed class PngToIcnsLogic : ConversionPairLogicBase
{
    public override string From => "png";
    public override string To => "icns";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "PNG to ICNS";
}
