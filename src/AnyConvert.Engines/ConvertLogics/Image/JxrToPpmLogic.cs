using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for JPEG XR → PPM.</summary>
public sealed class JxrToPpmLogic : ConversionPairLogicBase
{
    public override string From => "jxr";
    public override string To => "ppm";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "JPEG XR to PPM";
}
