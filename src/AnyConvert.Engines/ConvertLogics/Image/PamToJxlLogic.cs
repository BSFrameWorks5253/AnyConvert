using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for PAM → JPEG XL.</summary>
public sealed class PamToJxlLogic : ConversionPairLogicBase
{
    public override string From => "pam";
    public override string To => "jxl";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "PAM to JPEG XL";
}
