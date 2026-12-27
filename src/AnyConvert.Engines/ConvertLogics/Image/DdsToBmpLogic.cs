using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for DDS → BMP.</summary>
public sealed class DdsToBmpLogic : ConversionPairLogicBase
{
    public override string From => "dds";
    public override string To => "bmp";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "DDS to BMP";
}
