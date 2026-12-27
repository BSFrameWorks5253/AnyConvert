using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for HEIC → GIF.</summary>
public sealed class HeicToGifLogic : ConversionPairLogicBase
{
    public override string From => "heic";
    public override string To => "gif";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "HEIC to GIF";
}
