using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for PFM → TIFF.</summary>
public sealed class PfmToTiffLogic : ConversionPairLogicBase
{
    public override string From => "pfm";
    public override string To => "tiff";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "PFM to TIFF";
}
