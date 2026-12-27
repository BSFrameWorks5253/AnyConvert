using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for JPG → PPM.</summary>
public sealed class JpgToPpmLogic : ConversionPairLogicBase
{
    public override string From => "jpg";
    public override string To => "ppm";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "JPG to PPM";
}
