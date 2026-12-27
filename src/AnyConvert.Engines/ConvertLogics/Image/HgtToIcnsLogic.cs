using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for SRTM elevation tile → ICNS.</summary>
public sealed class HgtToIcnsLogic : ConversionPairLogicBase
{
    public override string From => "hgt";
    public override string To => "icns";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "SRTM elevation tile to ICNS";
}
