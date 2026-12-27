using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for Sun Raster → MNG.</summary>
public sealed class RasToMngLogic : ConversionPairLogicBase
{
    public override string From => "ras";
    public override string To => "mng";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "Sun Raster to MNG";
}
