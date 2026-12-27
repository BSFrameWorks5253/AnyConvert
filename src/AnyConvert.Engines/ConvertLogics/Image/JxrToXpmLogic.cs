using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for JPEG XR → XPM.</summary>
public sealed class JxrToXpmLogic : ConversionPairLogicBase
{
    public override string From => "jxr";
    public override string To => "xpm";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "JPEG XR to XPM";
}
