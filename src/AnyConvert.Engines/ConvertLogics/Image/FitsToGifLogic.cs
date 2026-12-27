using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for FITS → GIF.</summary>
public sealed class FitsToGifLogic : ConversionPairLogicBase
{
    public override string From => "fits";
    public override string To => "gif";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "FITS to GIF";
}
