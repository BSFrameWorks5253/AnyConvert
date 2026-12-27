using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for GIF → XPM.</summary>
public sealed class GifToXpmLogic : ConversionPairLogicBase
{
    public override string From => "gif";
    public override string To => "xpm";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "GIF to XPM";
}
