using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for SRTM elevation tile → HEIC.</summary>
public sealed class HgtToHeicLogic : ConversionPairLogicBase
{
    public override string From => "hgt";
    public override string To => "heic";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "SRTM elevation tile to HEIC";
}
