using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for ICO → Sun Raster.</summary>
public sealed class IcoToRasLogic : ConversionPairLogicBase
{
    public override string From => "ico";
    public override string To => "ras";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "ICO to Sun Raster";
}
