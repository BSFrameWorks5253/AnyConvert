using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for JPG → PAM.</summary>
public sealed class JpgToPamLogic : ConversionPairLogicBase
{
    public override string From => "jpg";
    public override string To => "pam";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "JPG to PAM";
}
