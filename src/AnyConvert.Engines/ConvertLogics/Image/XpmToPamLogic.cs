using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for XPM → PAM.</summary>
public sealed class XpmToPamLogic : ConversionPairLogicBase
{
    public override string From => "xpm";
    public override string To => "pam";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "XPM to PAM";
}
