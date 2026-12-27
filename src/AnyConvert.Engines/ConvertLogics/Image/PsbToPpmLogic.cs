using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for PSB → PPM.</summary>
public sealed class PsbToPpmLogic : ConversionPairLogicBase
{
    public override string From => "psb";
    public override string To => "ppm";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "PSB to PPM";
}
