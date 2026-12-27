using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for BMP → PAM.</summary>
public sealed class BmpToPamLogic : ConversionPairLogicBase
{
    public override string From => "bmp";
    public override string To => "pam";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "BMP to PAM";
}
