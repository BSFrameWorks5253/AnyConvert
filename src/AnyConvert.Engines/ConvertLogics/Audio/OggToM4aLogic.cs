using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for OGG → M4A.</summary>
public sealed class OggToM4aLogic : ConversionPairLogicBase
{
    public override string From => "ogg";
    public override string To => "m4a";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "OGG to M4A";
}
