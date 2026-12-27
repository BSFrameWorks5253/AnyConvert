using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for PAM → Sun Raster.</summary>
public sealed class PamToRasLogic : ConversionPairLogicBase
{
    public override string From => "pam";
    public override string To => "ras";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "PAM to Sun Raster";
}
