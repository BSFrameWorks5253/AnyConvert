using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for OpenRaster → DPX.</summary>
public sealed class OraToDpxLogic : ConversionPairLogicBase
{
    public override string From => "ora";
    public override string To => "dpx";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "OpenRaster to DPX";
}
