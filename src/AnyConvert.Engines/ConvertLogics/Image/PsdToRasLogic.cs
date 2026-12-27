using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for PSD → Sun Raster.</summary>
public sealed class PsdToRasLogic : ConversionPairLogicBase
{
    public override string From => "psd";
    public override string To => "ras";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "PSD to Sun Raster";
}
