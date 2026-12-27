using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for DPX → PPM.</summary>
public sealed class DpxToPpmLogic : ConversionPairLogicBase
{
    public override string From => "dpx";
    public override string To => "ppm";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "DPX to PPM";
}
