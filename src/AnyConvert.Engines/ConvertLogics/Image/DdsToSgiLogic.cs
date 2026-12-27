using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for DDS → SGI.</summary>
public sealed class DdsToSgiLogic : ConversionPairLogicBase
{
    public override string From => "dds";
    public override string To => "sgi";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "DDS to SGI";
}
