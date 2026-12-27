using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for SRTM elevation tile → SGI.</summary>
public sealed class HgtToSgiLogic : ConversionPairLogicBase
{
    public override string From => "hgt";
    public override string To => "sgi";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "SRTM elevation tile to SGI";
}
