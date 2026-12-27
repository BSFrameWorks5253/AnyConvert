using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for PFM → PAM.</summary>
public sealed class PfmToPamLogic : ConversionPairLogicBase
{
    public override string From => "pfm";
    public override string To => "pam";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "PFM to PAM";
}
