using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for JPEG XR → PAM.</summary>
public sealed class JxrToPamLogic : ConversionPairLogicBase
{
    public override string From => "jxr";
    public override string To => "pam";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "JPEG XR to PAM";
}
