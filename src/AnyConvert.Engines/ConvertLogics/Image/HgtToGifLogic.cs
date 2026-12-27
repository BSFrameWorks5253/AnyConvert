using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for SRTM elevation tile → GIF.</summary>
public sealed class HgtToGifLogic : ConversionPairLogicBase
{
    public override string From => "hgt";
    public override string To => "gif";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "SRTM elevation tile to GIF";
}
