using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for DDS → DPX.</summary>
public sealed class DdsToDpxLogic : ConversionPairLogicBase
{
    public override string From => "dds";
    public override string To => "dpx";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "DDS to DPX";
}
