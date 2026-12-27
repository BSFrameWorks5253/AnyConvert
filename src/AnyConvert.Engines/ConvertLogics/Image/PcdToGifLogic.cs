using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for Photo CD → GIF.</summary>
public sealed class PcdToGifLogic : ConversionPairLogicBase
{
    public override string From => "pcd";
    public override string To => "gif";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "Photo CD to GIF";
}
