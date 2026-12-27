using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for AIFF → OGG.</summary>
public sealed class AiffToOggLogic : ConversionPairLogicBase
{
    public override string From => "aiff";
    public override string To => "ogg";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "AIFF to OGG";
}
