using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for FLAC → AIFF.</summary>
public sealed class FlacToAiffLogic : ConversionPairLogicBase
{
    public override string From => "flac";
    public override string To => "aiff";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "FLAC to AIFF";
}
