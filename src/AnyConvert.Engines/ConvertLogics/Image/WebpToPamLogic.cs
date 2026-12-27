using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for WEBP → PAM.</summary>
public sealed class WebpToPamLogic : ConversionPairLogicBase
{
    public override string From => "webp";
    public override string To => "pam";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "WEBP to PAM";
}
