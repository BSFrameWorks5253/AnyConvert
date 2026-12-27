using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for SRTM elevation tile → AVIF.</summary>
public sealed class HgtToAvifLogic : ConversionPairLogicBase
{
    public override string From => "hgt";
    public override string To => "avif";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "SRTM elevation tile to AVIF";
}
