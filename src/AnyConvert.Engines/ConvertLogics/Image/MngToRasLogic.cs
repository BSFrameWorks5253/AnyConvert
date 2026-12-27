using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for MNG → Sun Raster.</summary>
public sealed class MngToRasLogic : ConversionPairLogicBase
{
    public override string From => "mng";
    public override string To => "ras";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "MNG to Sun Raster";
}
