using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for XPM → TGA.</summary>
public sealed class XpmToTgaLogic : ConversionPairLogicBase
{
    public override string From => "xpm";
    public override string To => "tga";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "XPM to TGA";
}
