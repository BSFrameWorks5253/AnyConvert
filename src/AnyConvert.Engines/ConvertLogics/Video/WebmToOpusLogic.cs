using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for WEBM → OPUS.</summary>
public sealed class WebmToOpusLogic : ConversionPairLogicBase
{
    public override string From => "webm";
    public override string To => "opus";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "WEBM to OPUS";
}
