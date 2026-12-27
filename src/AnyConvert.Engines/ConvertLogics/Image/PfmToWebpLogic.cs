using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for PFM → WEBP.</summary>
public sealed class PfmToWebpLogic : ConversionPairLogicBase
{
    public override string From => "pfm";
    public override string To => "webp";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "PFM to WEBP";
}
