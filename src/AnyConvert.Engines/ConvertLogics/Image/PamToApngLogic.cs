using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for PAM → APNG.</summary>
public sealed class PamToApngLogic : ConversionPairLogicBase
{
    public override string From => "pam";
    public override string To => "apng";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "PAM to APNG";
}
