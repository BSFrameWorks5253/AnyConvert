using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for OGG → WEBA.</summary>
public sealed class OggToWebaLogic : ConversionPairLogicBase
{
    public override string From => "ogg";
    public override string To => "weba";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "OGG to WEBA";
}
