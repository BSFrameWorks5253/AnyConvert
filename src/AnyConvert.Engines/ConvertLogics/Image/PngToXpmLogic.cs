using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for PNG → XPM.</summary>
public sealed class PngToXpmLogic : ConversionPairLogicBase
{
    public override string From => "png";
    public override string To => "xpm";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "PNG to XPM";
}
