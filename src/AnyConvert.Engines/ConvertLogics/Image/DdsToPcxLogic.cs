using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for DDS → PCX.</summary>
public sealed class DdsToPcxLogic : ConversionPairLogicBase
{
    public override string From => "dds";
    public override string To => "pcx";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "DDS to PCX";
}
