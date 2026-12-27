using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for Radiance HDR → JPG.</summary>
public sealed class HdrToJpgLogic : ConversionPairLogicBase
{
    public override string From => "hdr";
    public override string To => "jpg";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "Radiance HDR to JPG";
}
