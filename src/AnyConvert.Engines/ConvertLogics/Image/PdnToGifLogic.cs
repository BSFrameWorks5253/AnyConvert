using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for Paint.NET (PDN) → GIF.</summary>
public sealed class PdnToGifLogic : ConversionPairLogicBase
{
    public override string From => "pdn";
    public override string To => "gif";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "Paint.NET (PDN) to GIF";
}
