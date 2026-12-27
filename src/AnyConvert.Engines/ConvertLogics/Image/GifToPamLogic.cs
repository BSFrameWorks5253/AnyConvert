using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for GIF → PAM.</summary>
public sealed class GifToPamLogic : ConversionPairLogicBase
{
    public override string From => "gif";
    public override string To => "pam";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "GIF to PAM";
}
