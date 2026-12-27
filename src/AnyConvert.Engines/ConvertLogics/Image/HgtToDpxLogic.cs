using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for SRTM elevation tile → DPX.</summary>
public sealed class HgtToDpxLogic : ConversionPairLogicBase
{
    public override string From => "hgt";
    public override string To => "dpx";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "SRTM elevation tile to DPX";
}
