using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for VOB → OPUS.</summary>
public sealed class VobToOpusLogic : ConversionPairLogicBase
{
    public override string From => "vob";
    public override string To => "opus";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "VOB to OPUS";
}
