using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for Speex → OPUS.</summary>
public sealed class SpxToOpusLogic : ConversionPairLogicBase
{
    public override string From => "spx";
    public override string To => "opus";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "Speex to OPUS";
}
