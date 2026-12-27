using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for DDS → PFM.</summary>
public sealed class DdsToPfmLogic : ConversionPairLogicBase
{
    public override string From => "dds";
    public override string To => "pfm";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "DDS to PFM";
}
