using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for PFM → ICO.</summary>
public sealed class PfmToIcoLogic : ConversionPairLogicBase
{
    public override string From => "pfm";
    public override string To => "ico";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "PFM to ICO";
}
