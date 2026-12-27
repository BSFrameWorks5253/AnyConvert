using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for Sun Raster → PSD.</summary>
public sealed class RasToPsdLogic : ConversionPairLogicBase
{
    public override string From => "ras";
    public override string To => "psd";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "Sun Raster to PSD";
}
