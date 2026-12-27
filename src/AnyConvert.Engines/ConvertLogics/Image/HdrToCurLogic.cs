using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for Radiance HDR → CUR.</summary>
public sealed class HdrToCurLogic : ConversionPairLogicBase
{
    public override string From => "hdr";
    public override string To => "cur";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "Radiance HDR to CUR";
}
