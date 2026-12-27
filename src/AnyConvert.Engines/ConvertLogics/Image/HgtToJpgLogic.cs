using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for SRTM elevation tile → JPG.</summary>
public sealed class HgtToJpgLogic : ConversionPairLogicBase
{
    public override string From => "hgt";
    public override string To => "jpg";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "SRTM elevation tile to JPG";
}
