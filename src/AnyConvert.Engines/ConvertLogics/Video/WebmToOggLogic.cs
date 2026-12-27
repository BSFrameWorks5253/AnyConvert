using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for WEBM → OGG.</summary>
public sealed class WebmToOggLogic : ConversionPairLogicBase
{
    public override string From => "webm";
    public override string To => "ogg";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "WEBM to OGG";
}
