using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for JPEG XL → PAM.</summary>
public sealed class JxlToPamLogic : ConversionPairLogicBase
{
    public override string From => "jxl";
    public override string To => "pam";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "JPEG XL to PAM";
}
