using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for OGG → AAC.</summary>
public sealed class OggToAacLogic : ConversionPairLogicBase
{
    public override string From => "ogg";
    public override string To => "aac";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "OGG to AAC";
}
