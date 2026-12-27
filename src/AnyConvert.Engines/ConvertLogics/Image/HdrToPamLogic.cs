using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for Radiance HDR → PAM.</summary>
public sealed class HdrToPamLogic : ConversionPairLogicBase
{
    public override string From => "hdr";
    public override string To => "pam";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "Radiance HDR to PAM";
}
