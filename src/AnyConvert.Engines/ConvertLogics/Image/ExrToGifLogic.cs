using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for OpenEXR → GIF.</summary>
public sealed class ExrToGifLogic : ConversionPairLogicBase
{
    public override string From => "exr";
    public override string To => "gif";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "OpenEXR to GIF";
}
