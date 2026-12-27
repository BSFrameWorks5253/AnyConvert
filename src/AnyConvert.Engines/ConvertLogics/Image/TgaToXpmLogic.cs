using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for TGA → XPM.</summary>
public sealed class TgaToXpmLogic : ConversionPairLogicBase
{
    public override string From => "tga";
    public override string To => "xpm";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "TGA to XPM";
}
