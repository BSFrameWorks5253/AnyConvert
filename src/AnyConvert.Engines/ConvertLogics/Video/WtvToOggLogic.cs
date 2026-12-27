using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for WTV → OGG.</summary>
public sealed class WtvToOggLogic : ConversionPairLogicBase
{
    public override string From => "wtv";
    public override string To => "ogg";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "WTV to OGG";
}
