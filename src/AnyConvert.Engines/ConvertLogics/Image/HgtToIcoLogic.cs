using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for SRTM elevation tile → ICO.</summary>
public sealed class HgtToIcoLogic : ConversionPairLogicBase
{
    public override string From => "hgt";
    public override string To => "ico";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "SRTM elevation tile to ICO";
}
