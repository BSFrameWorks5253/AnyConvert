using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for AVIF → PAM.</summary>
public sealed class AvifToPamLogic : ConversionPairLogicBase
{
    public override string From => "avif";
    public override string To => "pam";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "AVIF to PAM";
}
