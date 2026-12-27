using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for PCX → WEBP.</summary>
public sealed class PcxToWebpLogic : ConversionPairLogicBase
{
    public override string From => "pcx";
    public override string To => "webp";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "PCX to WEBP";
}
