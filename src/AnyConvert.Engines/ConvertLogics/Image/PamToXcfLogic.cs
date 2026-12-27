using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for PAM → GIMP (XCF).</summary>
public sealed class PamToXcfLogic : ConversionPairLogicBase
{
    public override string From => "pam";
    public override string To => "xcf";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "PAM to GIMP (XCF)";
}
