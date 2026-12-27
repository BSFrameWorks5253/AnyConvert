using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for OGG → WMA.</summary>
public sealed class OggToWmaLogic : ConversionPairLogicBase
{
    public override string From => "ogg";
    public override string To => "wma";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "OGG to WMA";
}
