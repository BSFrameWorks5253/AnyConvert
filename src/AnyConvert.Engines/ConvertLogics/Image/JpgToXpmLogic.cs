using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for JPG → XPM.</summary>
public sealed class JpgToXpmLogic : ConversionPairLogicBase
{
    public override string From => "jpg";
    public override string To => "xpm";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "JPG to XPM";
}
