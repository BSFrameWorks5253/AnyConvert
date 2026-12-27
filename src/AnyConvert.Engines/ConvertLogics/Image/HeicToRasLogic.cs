using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for HEIC → Sun Raster.</summary>
public sealed class HeicToRasLogic : ConversionPairLogicBase
{
    public override string From => "heic";
    public override string To => "ras";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "HEIC to Sun Raster";
}
