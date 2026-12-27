using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for TGA → PAM.</summary>
public sealed class TgaToPamLogic : ConversionPairLogicBase
{
    public override string From => "tga";
    public override string To => "pam";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "TGA to PAM";
}
