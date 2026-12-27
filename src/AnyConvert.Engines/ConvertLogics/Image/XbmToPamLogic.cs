using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for XBM → PAM.</summary>
public sealed class XbmToPamLogic : ConversionPairLogicBase
{
    public override string From => "xbm";
    public override string To => "pam";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "XBM to PAM";
}
