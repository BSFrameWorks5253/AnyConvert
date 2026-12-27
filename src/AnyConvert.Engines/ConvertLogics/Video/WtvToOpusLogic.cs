using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for WTV → OPUS.</summary>
public sealed class WtvToOpusLogic : ConversionPairLogicBase
{
    public override string From => "wtv";
    public override string To => "opus";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "WTV to OPUS";
}
