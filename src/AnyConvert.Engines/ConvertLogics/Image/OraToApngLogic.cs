using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for OpenRaster → APNG.</summary>
public sealed class OraToApngLogic : ConversionPairLogicBase
{
    public override string From => "ora";
    public override string To => "apng";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "OpenRaster to APNG";
}
