using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for FLV → OGG.</summary>
public sealed class FlvToOggLogic : ConversionPairLogicBase
{
    public override string From => "flv";
    public override string To => "ogg";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "FLV to OGG";
}
