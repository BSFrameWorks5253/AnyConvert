using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for DDS → ICO.</summary>
public sealed class DdsToIcoLogic : ConversionPairLogicBase
{
    public override string From => "dds";
    public override string To => "ico";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "DDS to ICO";
}
