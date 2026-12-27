using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for OpenEXR → XPM.</summary>
public sealed class ExrToXpmLogic : ConversionPairLogicBase
{
    public override string From => "exr";
    public override string To => "xpm";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "OpenEXR to XPM";
}
