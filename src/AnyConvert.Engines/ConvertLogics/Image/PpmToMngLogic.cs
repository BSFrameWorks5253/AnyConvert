using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for PPM → MNG.</summary>
public sealed class PpmToMngLogic : ConversionPairLogicBase
{
    public override string From => "ppm";
    public override string To => "mng";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "PPM to MNG";
}
