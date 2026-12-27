using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for IFF ILBM (Deluxe Paint) → GIF.</summary>
public sealed class IlbmToGifLogic : ConversionPairLogicBase
{
    public override string From => "ilbm";
    public override string To => "gif";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "IFF ILBM (Deluxe Paint) to GIF";
}
