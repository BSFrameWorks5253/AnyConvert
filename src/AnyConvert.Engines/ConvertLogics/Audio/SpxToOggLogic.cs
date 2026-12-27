using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for Speex → OGG.</summary>
public sealed class SpxToOggLogic : ConversionPairLogicBase
{
    public override string From => "spx";
    public override string To => "ogg";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "Speex to OGG";
}
