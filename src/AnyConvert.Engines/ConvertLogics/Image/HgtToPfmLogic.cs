using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for SRTM elevation tile → PFM.</summary>
public sealed class HgtToPfmLogic : ConversionPairLogicBase
{
    public override string From => "hgt";
    public override string To => "pfm";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "SRTM elevation tile to PFM";
}
