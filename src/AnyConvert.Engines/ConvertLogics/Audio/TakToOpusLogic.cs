using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for TAK → OPUS.</summary>
public sealed class TakToOpusLogic : ConversionPairLogicBase
{
    public override string From => "tak";
    public override string To => "opus";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "TAK to OPUS";
}
