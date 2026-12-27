using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for PAM → ICNS.</summary>
public sealed class PamToIcnsLogic : ConversionPairLogicBase
{
    public override string From => "pam";
    public override string To => "icns";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "PAM to ICNS";
}
