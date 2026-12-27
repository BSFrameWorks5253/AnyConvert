using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for Sun Raster → CUR.</summary>
public sealed class RasToCurLogic : ConversionPairLogicBase
{
    public override string From => "ras";
    public override string To => "cur";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "Sun Raster to CUR";
}
