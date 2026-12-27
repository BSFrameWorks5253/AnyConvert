using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for ICO → GIF.</summary>
public sealed class IcoToGifLogic : ConversionPairLogicBase
{
    public override string From => "ico";
    public override string To => "gif";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "ICO to GIF";
}
