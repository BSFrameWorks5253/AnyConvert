using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for SRTM elevation tile → WEBP.</summary>
public sealed class HgtToWebpLogic : ConversionPairLogicBase
{
    public override string From => "hgt";
    public override string To => "webp";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "SRTM elevation tile to WEBP";
}
