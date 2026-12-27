using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for Radiance HDR → PNG.</summary>
public sealed class HdrToPngLogic : ConversionPairLogicBase
{
    public override string From => "hdr";
    public override string To => "png";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "Radiance HDR to PNG";
}
