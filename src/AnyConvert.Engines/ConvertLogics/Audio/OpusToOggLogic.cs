using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for OPUS → OGG.</summary>
public sealed class OpusToOggLogic : ConversionPairLogicBase
{
    public override string From => "opus";
    public override string To => "ogg";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "OPUS to OGG";
}
