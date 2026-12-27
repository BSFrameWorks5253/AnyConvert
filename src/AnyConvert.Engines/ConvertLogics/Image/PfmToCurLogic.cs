using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for PFM → CUR.</summary>
public sealed class PfmToCurLogic : ConversionPairLogicBase
{
    public override string From => "pfm";
    public override string To => "cur";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "PFM to CUR";
}
