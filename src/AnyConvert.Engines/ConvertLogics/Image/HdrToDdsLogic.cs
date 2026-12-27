using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for Radiance HDR → DDS.</summary>
public sealed class HdrToDdsLogic : ConversionPairLogicBase
{
    public override string From => "hdr";
    public override string To => "dds";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "Radiance HDR to DDS";
}
