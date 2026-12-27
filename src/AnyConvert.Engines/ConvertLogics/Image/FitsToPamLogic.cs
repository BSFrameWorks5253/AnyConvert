using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for FITS → PAM.</summary>
public sealed class FitsToPamLogic : ConversionPairLogicBase
{
    public override string From => "fits";
    public override string To => "pam";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "FITS to PAM";
}
