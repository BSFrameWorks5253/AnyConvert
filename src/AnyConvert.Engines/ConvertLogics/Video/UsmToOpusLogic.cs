using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for USM → OPUS.</summary>
public sealed class UsmToOpusLogic : ConversionPairLogicBase
{
    public override string From => "usm";
    public override string To => "opus";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "USM to OPUS";
}
