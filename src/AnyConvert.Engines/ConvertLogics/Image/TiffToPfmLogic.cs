using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for TIFF → PFM.</summary>
public sealed class TiffToPfmLogic : ConversionPairLogicBase
{
    public override string From => "tiff";
    public override string To => "pfm";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "TIFF to PFM";
}
