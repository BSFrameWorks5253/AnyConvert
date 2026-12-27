using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for PSB → Sun Raster.</summary>
public sealed class PsbToRasLogic : ConversionPairLogicBase
{
    public override string From => "psb";
    public override string To => "ras";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "PSB to Sun Raster";
}
