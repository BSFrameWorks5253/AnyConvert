using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for DPX → WEBP.</summary>
public sealed class DpxToWebpLogic : ConversionPairLogicBase
{
    public override string From => "dpx";
    public override string To => "webp";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "DPX to WEBP";
}
