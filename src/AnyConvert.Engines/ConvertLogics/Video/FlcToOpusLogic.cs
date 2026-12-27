using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for FLIC → OPUS.</summary>
public sealed class FlcToOpusLogic : ConversionPairLogicBase
{
    public override string From => "flc";
    public override string To => "opus";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "FLIC to OPUS";
}
