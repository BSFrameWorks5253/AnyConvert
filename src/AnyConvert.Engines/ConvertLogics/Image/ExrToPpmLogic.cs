using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for OpenEXR → PPM.</summary>
public sealed class ExrToPpmLogic : ConversionPairLogicBase
{
    public override string From => "exr";
    public override string To => "ppm";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "OpenEXR to PPM";
}
