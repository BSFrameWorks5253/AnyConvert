using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for Radiance HDR → JPEG 2000.</summary>
public sealed class HdrToJp2Logic : ConversionPairLogicBase
{
    public override string From => "hdr";
    public override string To => "jp2";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "Radiance HDR to JPEG 2000";
}
