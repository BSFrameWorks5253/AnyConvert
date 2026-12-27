using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for SRTM elevation tile → QOI.</summary>
public sealed class HgtToQoiLogic : ConversionPairLogicBase
{
    public override string From => "hgt";
    public override string To => "qoi";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "SRTM elevation tile to QOI";
}
