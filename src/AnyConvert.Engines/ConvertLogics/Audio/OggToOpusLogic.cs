using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for OGG → OPUS.</summary>
public sealed class OggToOpusLogic : ConversionPairLogicBase
{
    public override string From => "ogg";
    public override string To => "opus";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "OGG to OPUS";
}
