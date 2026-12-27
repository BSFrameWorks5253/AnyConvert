using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for Paint.NET (PDN) → PAM.</summary>
public sealed class PdnToPamLogic : ConversionPairLogicBase
{
    public override string From => "pdn";
    public override string To => "pam";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "Paint.NET (PDN) to PAM";
}
