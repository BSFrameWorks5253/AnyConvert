using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for OGG → M4R.</summary>
public sealed class OggToM4rLogic : ConversionPairLogicBase
{
    public override string From => "ogg";
    public override string To => "m4r";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "OGG to M4R";
}
