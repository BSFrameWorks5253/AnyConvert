using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for Paint.NET (PDN) → Sun Raster.</summary>
public sealed class PdnToRasLogic : ConversionPairLogicBase
{
    public override string From => "pdn";
    public override string To => "ras";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "Paint.NET (PDN) to Sun Raster";
}
