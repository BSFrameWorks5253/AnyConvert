using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for OGG → AU.</summary>
public sealed class OggToAuLogic : ConversionPairLogicBase
{
    public override string From => "ogg";
    public override string To => "au";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "OGG to AU";
}
