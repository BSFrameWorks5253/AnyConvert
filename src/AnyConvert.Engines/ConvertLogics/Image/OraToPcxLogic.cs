using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for OpenRaster → PCX.</summary>
public sealed class OraToPcxLogic : ConversionPairLogicBase
{
    public override string From => "ora";
    public override string To => "pcx";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "OpenRaster to PCX";
}
