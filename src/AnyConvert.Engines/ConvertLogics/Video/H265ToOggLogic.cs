using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for H.265 → OGG.</summary>
public sealed class H265ToOggLogic : ConversionPairLogicBase
{
    public override string From => "h265";
    public override string To => "ogg";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "H.265 to OGG";
}
