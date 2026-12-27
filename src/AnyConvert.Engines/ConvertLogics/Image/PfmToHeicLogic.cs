using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for PFM → HEIC.</summary>
public sealed class PfmToHeicLogic : ConversionPairLogicBase
{
    public override string From => "pfm";
    public override string To => "heic";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "PFM to HEIC";
}
