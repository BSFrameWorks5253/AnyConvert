using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for AAC → OGG.</summary>
public sealed class AacToOggLogic : ConversionPairLogicBase
{
    public override string From => "aac";
    public override string To => "ogg";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "AAC to OGG";
}
