using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for RM → OPUS.</summary>
public sealed class RmToOpusLogic : ConversionPairLogicBase
{
    public override string From => "rm";
    public override string To => "opus";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "RM to OPUS";
}
