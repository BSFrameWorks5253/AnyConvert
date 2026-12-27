using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for NOV → OPUS.</summary>
public sealed class NovToOpusLogic : ConversionPairLogicBase
{
    public override string From => "nov";
    public override string To => "opus";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "NOV to OPUS";
}
