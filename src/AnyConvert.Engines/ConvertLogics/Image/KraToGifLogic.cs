using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for Krita (KRA) → GIF.</summary>
public sealed class KraToGifLogic : ConversionPairLogicBase
{
    public override string From => "kra";
    public override string To => "gif";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "Krita (KRA) to GIF";
}
