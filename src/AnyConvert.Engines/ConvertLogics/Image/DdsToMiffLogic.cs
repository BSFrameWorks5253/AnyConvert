using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for DDS → MIFF.</summary>
public sealed class DdsToMiffLogic : ConversionPairLogicBase
{
    public override string From => "dds";
    public override string To => "miff";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "DDS to MIFF";
}
