using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for APNG → PFM.</summary>
public sealed class ApngToPfmLogic : ConversionPairLogicBase
{
    public override string From => "apng";
    public override string To => "pfm";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "APNG to PFM";
}
