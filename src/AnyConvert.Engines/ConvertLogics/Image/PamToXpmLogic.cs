using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for PAM → XPM.</summary>
public sealed class PamToXpmLogic : ConversionPairLogicBase
{
    public override string From => "pam";
    public override string To => "xpm";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "PAM to XPM";
}
