using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for OpenRaster → MIFF.</summary>
public sealed class OraToMiffLogic : ConversionPairLogicBase
{
    public override string From => "ora";
    public override string To => "miff";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "OpenRaster to MIFF";
}
