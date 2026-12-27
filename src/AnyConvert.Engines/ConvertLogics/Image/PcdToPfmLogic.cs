using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for Photo CD → PFM.</summary>
public sealed class PcdToPfmLogic : ConversionPairLogicBase
{
    public override string From => "pcd";
    public override string To => "pfm";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "Photo CD to PFM";
}
