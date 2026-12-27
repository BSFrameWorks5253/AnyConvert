using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for Radiance HDR → GIF.</summary>
public sealed class HdrToGifLogic : ConversionPairLogicBase
{
    public override string From => "hdr";
    public override string To => "gif";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "Radiance HDR to GIF";
}
