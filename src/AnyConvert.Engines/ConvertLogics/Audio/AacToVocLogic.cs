using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for AAC → VOC.</summary>
public sealed class AacToVocLogic : ConversionPairLogicBase
{
    public override string From => "aac";
    public override string To => "voc";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "AAC to VOC";
}
