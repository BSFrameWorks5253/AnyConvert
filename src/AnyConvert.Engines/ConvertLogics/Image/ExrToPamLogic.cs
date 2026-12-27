using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for OpenEXR → PAM.</summary>
public sealed class ExrToPamLogic : ConversionPairLogicBase
{
    public override string From => "exr";
    public override string To => "pam";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "OpenEXR to PAM";
}
