using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for DPX → APNG.</summary>
public sealed class DpxToApngLogic : ConversionPairLogicBase
{
    public override string From => "dpx";
    public override string To => "apng";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "DPX to APNG";
}
