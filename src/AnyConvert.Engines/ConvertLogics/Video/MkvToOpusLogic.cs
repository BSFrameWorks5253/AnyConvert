using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for MKV → OPUS.</summary>
public sealed class MkvToOpusLogic : ConversionPairLogicBase
{
    public override string From => "mkv";
    public override string To => "opus";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "MKV to OPUS";
}
