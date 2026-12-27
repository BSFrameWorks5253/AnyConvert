using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for PAM → WBMP.</summary>
public sealed class PamToWbmpLogic : ConversionPairLogicBase
{
    public override string From => "pam";
    public override string To => "wbmp";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "PAM to WBMP";
}
