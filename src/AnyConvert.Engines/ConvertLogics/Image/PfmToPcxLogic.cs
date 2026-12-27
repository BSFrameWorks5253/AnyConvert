using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for PFM → PCX.</summary>
public sealed class PfmToPcxLogic : ConversionPairLogicBase
{
    public override string From => "pfm";
    public override string To => "pcx";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "PFM to PCX";
}
