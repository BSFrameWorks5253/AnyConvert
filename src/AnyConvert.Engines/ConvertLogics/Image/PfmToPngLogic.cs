using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for PFM → PNG.</summary>
public sealed class PfmToPngLogic : ConversionPairLogicBase
{
    public override string From => "pfm";
    public override string To => "png";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "PFM to PNG";
}
