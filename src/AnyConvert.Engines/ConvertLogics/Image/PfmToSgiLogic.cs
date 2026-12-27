using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for PFM → SGI.</summary>
public sealed class PfmToSgiLogic : ConversionPairLogicBase
{
    public override string From => "pfm";
    public override string To => "sgi";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "PFM to SGI";
}
