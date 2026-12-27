using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for SGI → GIF.</summary>
public sealed class SgiToGifLogic : ConversionPairLogicBase
{
    public override string From => "sgi";
    public override string To => "gif";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "SGI to GIF";
}
