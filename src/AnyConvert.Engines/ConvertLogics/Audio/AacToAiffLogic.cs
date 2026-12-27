using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for AAC → AIFF.</summary>
public sealed class AacToAiffLogic : ConversionPairLogicBase
{
    public override string From => "aac";
    public override string To => "aiff";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "AAC to AIFF";
}
