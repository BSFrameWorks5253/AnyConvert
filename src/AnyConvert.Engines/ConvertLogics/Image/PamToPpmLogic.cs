using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for PAM → PPM.</summary>
public sealed class PamToPpmLogic : ConversionPairLogicBase
{
    public override string From => "pam";
    public override string To => "ppm";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "PAM to PPM";
}
