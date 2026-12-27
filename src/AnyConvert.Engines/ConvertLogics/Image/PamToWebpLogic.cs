using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for PAM → WEBP.</summary>
public sealed class PamToWebpLogic : ConversionPairLogicBase
{
    public override string From => "pam";
    public override string To => "webp";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "PAM to WEBP";
}
