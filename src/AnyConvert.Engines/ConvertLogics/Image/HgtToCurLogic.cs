using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for SRTM elevation tile → CUR.</summary>
public sealed class HgtToCurLogic : ConversionPairLogicBase
{
    public override string From => "hgt";
    public override string To => "cur";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "SRTM elevation tile to CUR";
}
