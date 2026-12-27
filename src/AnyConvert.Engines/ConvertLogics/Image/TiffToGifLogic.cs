using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for TIFF → GIF.</summary>
public sealed class TiffToGifLogic : ConversionPairLogicBase
{
    public override string From => "tiff";
    public override string To => "gif";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "TIFF to GIF";
}
