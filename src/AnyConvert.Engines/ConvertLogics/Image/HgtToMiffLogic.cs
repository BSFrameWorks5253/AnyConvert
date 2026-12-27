using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for SRTM elevation tile → MIFF.</summary>
public sealed class HgtToMiffLogic : ConversionPairLogicBase
{
    public override string From => "hgt";
    public override string To => "miff";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "SRTM elevation tile to MIFF";
}
