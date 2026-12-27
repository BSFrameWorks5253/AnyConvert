using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for OGG → MKA.</summary>
public sealed class OggToMkaLogic : ConversionPairLogicBase
{
    public override string From => "ogg";
    public override string To => "mka";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "OGG to MKA";
}
