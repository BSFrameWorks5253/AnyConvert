using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for MIFF → PPM.</summary>
public sealed class MiffToPpmLogic : ConversionPairLogicBase
{
    public override string From => "miff";
    public override string To => "ppm";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "MIFF to PPM";
}
