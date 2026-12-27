using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for JPEG XR → GIF.</summary>
public sealed class JxrToGifLogic : ConversionPairLogicBase
{
    public override string From => "jxr";
    public override string To => "gif";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "JPEG XR to GIF";
}
