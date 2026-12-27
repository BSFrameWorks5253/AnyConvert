using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for PSB → GIF.</summary>
public sealed class PsbToGifLogic : ConversionPairLogicBase
{
    public override string From => "psb";
    public override string To => "gif";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "PSB to GIF";
}
