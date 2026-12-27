using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for DDS → GIF.</summary>
public sealed class DdsToGifLogic : ConversionPairLogicBase
{
    public override string From => "dds";
    public override string To => "gif";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "DDS to GIF";
}
