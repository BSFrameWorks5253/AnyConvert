using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for OGG → M4B.</summary>
public sealed class OggToM4bLogic : ConversionPairLogicBase
{
    public override string From => "ogg";
    public override string To => "m4b";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "OGG to M4B";
}
