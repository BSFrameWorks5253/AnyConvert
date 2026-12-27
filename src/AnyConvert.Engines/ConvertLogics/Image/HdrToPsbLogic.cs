using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for Radiance HDR → PSB.</summary>
public sealed class HdrToPsbLogic : ConversionPairLogicBase
{
    public override string From => "hdr";
    public override string To => "psb";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "Radiance HDR to PSB";
}
