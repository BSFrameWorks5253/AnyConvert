using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for FLAC → OGG.</summary>
public sealed class FlacToOggLogic : ConversionPairLogicBase
{
    public override string From => "flac";
    public override string To => "ogg";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "FLAC to OGG";
}
