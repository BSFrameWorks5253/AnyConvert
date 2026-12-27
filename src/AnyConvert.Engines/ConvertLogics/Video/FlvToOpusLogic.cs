using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for FLV → OPUS.</summary>
public sealed class FlvToOpusLogic : ConversionPairLogicBase
{
    public override string From => "flv";
    public override string To => "opus";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "FLV to OPUS";
}
