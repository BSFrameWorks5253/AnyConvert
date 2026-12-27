using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for OGG → VOC.</summary>
public sealed class OggToVocLogic : ConversionPairLogicBase
{
    public override string From => "ogg";
    public override string To => "voc";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "OGG to VOC";
}
