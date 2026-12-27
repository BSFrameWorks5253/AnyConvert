using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for OGG → AC3.</summary>
public sealed class OggToAc3Logic : ConversionPairLogicBase
{
    public override string From => "ogg";
    public override string To => "ac3";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "OGG to AC3";
}
