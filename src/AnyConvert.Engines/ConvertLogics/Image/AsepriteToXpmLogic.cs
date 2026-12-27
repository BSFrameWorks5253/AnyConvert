using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for Aseprite → XPM.</summary>
public sealed class AsepriteToXpmLogic : ConversionPairLogicBase
{
    public override string From => "aseprite";
    public override string To => "xpm";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "Aseprite to XPM";
}
