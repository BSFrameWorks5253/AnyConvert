using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for OGG → AIFF.</summary>
public sealed class OggToAiffLogic : ConversionPairLogicBase
{
    public override string From => "ogg";
    public override string To => "aiff";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "OGG to AIFF";
}
