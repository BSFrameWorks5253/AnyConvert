using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for JPG → GIF.</summary>
public sealed class JpgToGifLogic : ConversionPairLogicBase
{
    public override string From => "jpg";
    public override string To => "gif";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "JPG to GIF";
}
