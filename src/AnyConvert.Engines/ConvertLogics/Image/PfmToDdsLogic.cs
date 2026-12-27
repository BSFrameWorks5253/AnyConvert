using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for PFM → DDS.</summary>
public sealed class PfmToDdsLogic : ConversionPairLogicBase
{
    public override string From => "pfm";
    public override string To => "dds";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "PFM to DDS";
}
