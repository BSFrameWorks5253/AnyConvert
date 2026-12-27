using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for SRTM elevation tile → APNG.</summary>
public sealed class HgtToApngLogic : ConversionPairLogicBase
{
    public override string From => "hgt";
    public override string To => "apng";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "SRTM elevation tile to APNG";
}
