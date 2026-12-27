using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for OpenRaster → MNG.</summary>
public sealed class OraToMngLogic : ConversionPairLogicBase
{
    public override string From => "ora";
    public override string To => "mng";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "OpenRaster to MNG";
}
