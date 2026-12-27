using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for PFM → GIF.</summary>
public sealed class PfmToGifLogic : ConversionPairLogicBase
{
    public override string From => "pfm";
    public override string To => "gif";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "PFM to GIF";
}
