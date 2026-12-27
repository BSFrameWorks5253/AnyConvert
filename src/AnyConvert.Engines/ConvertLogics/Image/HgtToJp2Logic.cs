using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for SRTM elevation tile → JPEG 2000.</summary>
public sealed class HgtToJp2Logic : ConversionPairLogicBase
{
    public override string From => "hgt";
    public override string To => "jp2";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "SRTM elevation tile to JPEG 2000";
}
