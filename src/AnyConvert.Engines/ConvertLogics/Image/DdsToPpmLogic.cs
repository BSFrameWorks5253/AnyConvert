using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for DDS → PPM.</summary>
public sealed class DdsToPpmLogic : ConversionPairLogicBase
{
    public override string From => "dds";
    public override string To => "ppm";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "DDS to PPM";
}
