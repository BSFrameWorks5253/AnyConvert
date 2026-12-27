using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for SRTM elevation tile → XBM.</summary>
public sealed class HgtToXbmLogic : ConversionPairLogicBase
{
    public override string From => "hgt";
    public override string To => "xbm";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "SRTM elevation tile to XBM";
}
