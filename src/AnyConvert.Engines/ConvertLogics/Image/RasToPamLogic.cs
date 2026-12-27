using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for Sun Raster → PAM.</summary>
public sealed class RasToPamLogic : ConversionPairLogicBase
{
    public override string From => "ras";
    public override string To => "pam";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "Sun Raster to PAM";
}
