using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for Sun Raster → PSB.</summary>
public sealed class RasToPsbLogic : ConversionPairLogicBase
{
    public override string From => "ras";
    public override string To => "psb";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "Sun Raster to PSB";
}
