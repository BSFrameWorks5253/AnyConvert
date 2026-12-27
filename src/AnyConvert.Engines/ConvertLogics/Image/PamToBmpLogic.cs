using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for PAM → BMP.</summary>
public sealed class PamToBmpLogic : ConversionPairLogicBase
{
    public override string From => "pam";
    public override string To => "bmp";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "PAM to BMP";
}
