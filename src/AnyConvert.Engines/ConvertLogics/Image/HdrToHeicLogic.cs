using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for Radiance HDR → HEIC.</summary>
public sealed class HdrToHeicLogic : ConversionPairLogicBase
{
    public override string From => "hdr";
    public override string To => "heic";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "Radiance HDR to HEIC";
}
