using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for TTA → OPUS.</summary>
public sealed class TtaToOpusLogic : ConversionPairLogicBase
{
    public override string From => "tta";
    public override string To => "opus";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "TTA to OPUS";
}
