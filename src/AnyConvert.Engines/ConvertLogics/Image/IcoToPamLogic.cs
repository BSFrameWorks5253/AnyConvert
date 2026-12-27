using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for ICO → PAM.</summary>
public sealed class IcoToPamLogic : ConversionPairLogicBase
{
    public override string From => "ico";
    public override string To => "pam";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "ICO to PAM";
}
