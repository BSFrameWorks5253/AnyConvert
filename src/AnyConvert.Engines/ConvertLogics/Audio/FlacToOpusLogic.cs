using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for FLAC → OPUS.</summary>
public sealed class FlacToOpusLogic : ConversionPairLogicBase
{
    public override string From => "flac";
    public override string To => "opus";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "FLAC to OPUS";
}
