using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for VOB → OGG.</summary>
public sealed class VobToOggLogic : ConversionPairLogicBase
{
    public override string From => "vob";
    public override string To => "ogg";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "VOB to OGG";
}
