using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for SGI → PAM.</summary>
public sealed class SgiToPamLogic : ConversionPairLogicBase
{
    public override string From => "sgi";
    public override string To => "pam";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "SGI to PAM";
}
