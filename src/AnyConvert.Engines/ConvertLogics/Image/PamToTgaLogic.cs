using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for PAM → TGA.</summary>
public sealed class PamToTgaLogic : ConversionPairLogicBase
{
    public override string From => "pam";
    public override string To => "tga";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "PAM to TGA";
}
