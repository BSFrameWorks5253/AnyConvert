using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for PSB → PAM.</summary>
public sealed class PsbToPamLogic : ConversionPairLogicBase
{
    public override string From => "psb";
    public override string To => "pam";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "PSB to PAM";
}
