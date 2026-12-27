using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for DPX → AVIF.</summary>
public sealed class DpxToAvifLogic : ConversionPairLogicBase
{
    public override string From => "dpx";
    public override string To => "avif";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "DPX to AVIF";
}
