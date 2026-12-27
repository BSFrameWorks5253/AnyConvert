using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for OGG → E-AC3.</summary>
public sealed class OggToEac3Logic : ConversionPairLogicBase
{
    public override string From => "ogg";
    public override string To => "eac3";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "OGG to E-AC3";
}
