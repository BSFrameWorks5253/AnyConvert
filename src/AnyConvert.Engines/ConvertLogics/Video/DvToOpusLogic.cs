using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for DV → OPUS.</summary>
public sealed class DvToOpusLogic : ConversionPairLogicBase
{
    public override string From => "dv";
    public override string To => "opus";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "DV to OPUS";
}
