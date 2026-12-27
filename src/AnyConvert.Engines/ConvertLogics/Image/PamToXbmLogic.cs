using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for PAM → XBM.</summary>
public sealed class PamToXbmLogic : ConversionPairLogicBase
{
    public override string From => "pam";
    public override string To => "xbm";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "PAM to XBM";
}
