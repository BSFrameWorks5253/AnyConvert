using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for OpenRaster → DDS.</summary>
public sealed class OraToDdsLogic : ConversionPairLogicBase
{
    public override string From => "ora";
    public override string To => "dds";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "OpenRaster to DDS";
}
