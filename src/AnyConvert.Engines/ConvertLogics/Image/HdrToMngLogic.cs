using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for Radiance HDR → MNG.</summary>
public sealed class HdrToMngLogic : ConversionPairLogicBase
{
    public override string From => "hdr";
    public override string To => "mng";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "Radiance HDR to MNG";
}
