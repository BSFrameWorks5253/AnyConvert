using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for CALS raster → PSD.</summary>
public sealed class CalToPsdLogic : ConversionPairLogicBase
{
    public override string From => "cal";
    public override string To => "psd";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "CALS raster to PSD";
}
