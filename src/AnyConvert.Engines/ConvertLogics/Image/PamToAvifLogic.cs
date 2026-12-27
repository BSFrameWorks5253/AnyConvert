using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for PAM → AVIF.</summary>
public sealed class PamToAvifLogic : ConversionPairLogicBase
{
    public override string From => "pam";
    public override string To => "avif";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "PAM to AVIF";
}
