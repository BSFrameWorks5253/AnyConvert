using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for CUR → Sun Raster.</summary>
public sealed class CurToRasLogic : ConversionPairLogicBase
{
    public override string From => "cur";
    public override string To => "ras";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "CUR to Sun Raster";
}
