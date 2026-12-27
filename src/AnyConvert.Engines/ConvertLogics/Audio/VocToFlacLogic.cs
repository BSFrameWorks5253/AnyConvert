using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for VOC → FLAC.</summary>
public sealed class VocToFlacLogic : ConversionPairLogicBase
{
    public override string From => "voc";
    public override string To => "flac";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "VOC to FLAC";
}
