using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for Photo CD → PPM.</summary>
public sealed class PcdToPpmLogic : ConversionPairLogicBase
{
    public override string From => "pcd";
    public override string To => "ppm";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "Photo CD to PPM";
}
